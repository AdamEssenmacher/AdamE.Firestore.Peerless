using System.Threading.Channels;
using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

// Changes-only frames (an internal prototype, see docs/wire-format.md, version 1.1) against the binding on a device:
// the existing compatibility cases over them, and the cases only they need.
internal sealed partial class MetadataTests
{
    // These two never listen to a query, so they have no changes-only frames to show.
    private static readonly string[] WithoutQueryListener = ["metadata-mismatch-diagnostics", "batch-rejection-filter"];

    private static readonly FirestoreSnapshotMetadata Server = new(false, false);
    private static readonly FirestoreSnapshotMetadata Cache = new(true, false);

    // The pass launched with the "frames" extra: the public query overloads ask for changes-only frames, so the same
    // cases run over them. A case that passed without decoding one would have proved nothing about them, so each
    // that listens to a query must have, and the count is logged. The count is the whole process's, so what it shows
    // depends on who listened. In metadata-reconnect, snapshot-semantics and offline-restart every query listener
    // that gets such frames is checked against the binding beside it (metadata-reconnect's warm listener, which is
    // checked against nothing, asks for full frames). terminal-recovery has no binding listener: there the count
    // shows only that denial, recovery and replacement work over changes-only frames, each snapshot checked against
    // what the case wrote.
    private static IReadOnlyList<TestCase> OverChangesFrames(TestCase[] cases, Lazy<MetadataTests> tests, bool restart)
    {
        long before = QueryFrameState.TotalChangesFrames;
        List<TestCase> all = [.. cases.Select(test => WithoutQueryListener.Contains(test.Name) ? test : test with
        {
            Run = async () =>
            {
                long start = QueryFrameState.TotalChangesFrames;
                await test.Run();
                long frames = QueryFrameState.TotalChangesFrames - start;
                TestRunner.Write($"CHANGES_FRAMES {test.Name}={frames}");
                Check.That(frames > 0, "No changes-only frame was decoded, so this case did not test them.");
            },
        })];
        all.Add(new("changes-frames-used", () =>
        {
            long frames = QueryFrameState.TotalChangesFrames - before;
            TestRunner.Write($"CHANGES_FRAMES total={frames}");
            Check.That(frames > 0, "The compatibility cases decoded no changes-only frame.");
            return Task.CompletedTask;
        }));
        if (!restart)
        {
            all.Add(new("changes-exclude-retention", () => tests.Value.Retention(), TimeoutSeconds: 90));
            all.Add(new("changes-ordered-limit", () => tests.Value.OrderedLimit(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-ordered-limit-metadata", () => tests.Value.OrderedLimit(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-write-then-outside", () => tests.Value.WriteThenOutside(), TimeoutSeconds: 90));
        }

        return all;
    }

    // A listener that leaves metadata changes out is not told when a document's pending state or the result's source
    // is all that changed, so documents it keeps from one changes-only frame to the next can go stale in ways the
    // frames never mention. The binding listens beside it and every snapshot must be equal, each document's metadata
    // included. A third listener, which does include metadata changes, shows when each step has reached the device,
    // including the steps that must reach neither of the other two.
    private async Task Retention()
    {
        const string root = "changes/retention";
        string[] paths = [$"{Collection}/{root}/a", $"{Collection}/{root}/b", $"{Collection}/{root}/c"];
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");

        // 1. The result is cached, then the device goes offline. The watcher stays for the whole case, which also
        // keeps the query's documents in the cache.
        var watcher = new Watcher("retention");
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        var state = new QueryFrameState();
        SnapshotPair? started = null;
        FirestoreDocument[] offline;
        await DisableNetwork();
        try
        {
            await watcher.Until("offline", Cache, 10, 20, 30);

            // 2. Both listeners start from the cache: Peerless's base is a full frame whose documents are all from
            // cache.
            started = Compare(ordered, include: false, state);
            offline = await started.Expect("offline start", Cache, paths);
            CheckFrames("offline start", state, full: 1, changes: 0, replaced: 0, rewrapped: 0);
        }
        catch
        {
            started?.Dispose();
            throw;
        }
        finally
        {
            // 3. Back online, whether or not the offline steps passed: left offline, the cases after this one would
            // fail waiting for the server and bury the failure that mattered.
            await EnableNetwork();
        }

        // The result now comes from the server, which neither listener is told.
        using SnapshotPair pair = started;
        await watcher.Until("online", Server, 10, 20, 30);
        await Settle();
        pair.AssertQuiet("online");
        CheckFrames("online", state, full: 1, changes: 0, replaced: 0, rewrapped: 0);

        // 4. The first changes-only frame carries b alone, now with a field of every kind, so a carried document
        // of more than one small value is compared with the binding's. a and c are the base's documents, now from
        // the server: new documents around the fields the base already had.
        await PublishOutside($"{root}/b", 21, rich: true);
        await watcher.Until("outside b", Server, 10, 21, 30);
        FirestoreDocument[] first = await pair.Expect("outside b", Server, paths);
        CheckFrames("outside b", state, full: 1, changes: 1, replaced: 1, rewrapped: 2);
        Check.That(first[1].Fields.Count == 10 && first[1].Fields["vector"].Kind == FirestoreValueKind.Unsupported,
            $"outside b: b should have arrived with every kind of field: {first[1]}");
        foreach (int kept in (int[])[0, 2])
        {
            Check.That(!ReferenceEquals(first[kept], offline[kept]) && ReferenceEquals(first[kept].Fields, offline[kept].Fields),
                $"outside b: document {kept} should be a new document around the base's fields");
        }

        // 5. Nothing is left to rewrap: c is the very object the last snapshot had, and so is b.
        await PublishOutside($"{root}/a", 11);
        await watcher.Until("outside a", Server, 11, 21, 30);
        FirestoreDocument[] second = await pair.Expect("outside a", Server, paths);
        CheckFrames("outside a", state, full: 1, changes: 2, replaced: 2, rewrapped: 2);
        Check.That(ReferenceEquals(second[1], first[1]) && ReferenceEquals(second[2], first[2]),
            "outside a: b and c should be the previous snapshot's documents");

        // 6. A write from this device shows at once with pending writes, which a changes-only frame can't say: full.
        Task write = db.Document(paths[2]).Update("rank", Java.Lang.Long.ValueOf(31)).AsTask();
        await watcher.Until("local write", new(false, true), 11, 21, 31);
        FirestoreDocument[] local = await pair.Expect("local write", new(false, true), paths);
        CheckFrames("local write", state, full: 2, changes: 2, replaced: 2, rewrapped: 2);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Server && local[2].Metadata == new FirestoreSnapshotMetadata(false, true),
            $"local write: only c should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");

        // 7. The server accepting the write changes only c's pending state, which neither listener is told.
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("acknowledged", Server, 11, 21, 31);
        await Settle();
        pair.AssertQuiet("acknowledged");
        CheckFrames("acknowledged", state, full: 2, changes: 2, replaced: 2, rewrapped: 2);

        // 8. The base still says c has pending writes and nothing told Peerless otherwise, so the next snapshot is
        // sent in full and c arrives settled.
        await PublishOutside($"{root}/a", 12);
        await watcher.Until("outside a again", Server, 12, 21, 31);
        FirestoreDocument[] settled = await pair.Expect("outside a again", Server, paths);
        CheckFrames("outside a again", state, full: 3, changes: 2, replaced: 2, rewrapped: 2);
        Check.That(settled[2].Metadata == Server && settled[2].Fields["rank"].AsInteger() == 31,
            $"outside a again: c should be settled at 31: {settled[2]}");

        // 9. With a settled base, changes-only frames resume, and keep what did not change. b is back to its rank
        // alone, so the document carried replaces one with more fields.
        await PublishOutside($"{root}/b", 22);
        await watcher.Until("outside b again", Server, 12, 22, 31);
        FirestoreDocument[] last = await pair.Expect("outside b again", Server, paths);
        CheckFrames("outside b again", state, full: 3, changes: 3, replaced: 3, rewrapped: 2);
        Check.That(ReferenceEquals(last[0], settled[0]) && ReferenceEquals(last[2], settled[2]),
            "outside b again: a and c should be the previous snapshot's documents");
        Check.That(settled[1].Fields.Count == 10 && last[1].Fields.Count == 1,
            $"outside b again: b should have gone from every kind of field to its rank alone: {last[1]}");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(state.Applied == 6, $"Peerless decoded {state.Applied} frames, expected 6");
        TestRunner.Write($"CHANGES_FRAMES changes-exclude-retention={state.ChangesFrames} full={state.FullFrames}");
    }

    // The changes a result of fixed size goes through: a document coming in as another drops out, one changing
    // place, one changing where it is, and one deleted with the next in line taking its place. Every one of them is
    // a changes-only frame, and a document no step touched is never decoded again.
    private async Task OrderedLimit(bool include)
    {
        string root = $"changes/{(include ? "limit-metadata" : "limit")}";
        string[] ids = ["a", "b", "c", "d", "e", "f"];
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (index + 1) * 10);
        string[] Paths(params string[] expected) => [.. expected.Select(id => $"{Collection}/{root}/{id}")];
        Query top = db.Collection($"{Collection}/{root}").OrderBy("rank", Query.Direction.Descending!).Limit(3);

        // The watcher has the server's result before the two listeners register, so both start from that one view
        // whichever registers first.
        var watcher = new Watcher(root);
        using IDisposable watching = Watch(top, watcher);
        await watcher.Until("seeded", Server, 60, 50, 40);
        var state = new QueryFrameState();
        using SnapshotPair pair = Compare(top, include, state);
        FirestoreDocument[] previous = await pair.Expect("start", Server, Paths("f", "e", "d"));
        var frames = new Frames(Full: 1, Changes: 0, Added: 0, Removed: 0, Moved: 0, Replaced: 0, Rewrapped: 0);
        CheckFrames("start", state, frames);

        // `step` is what the step's one changes-only frame should add to the counters, and `kept` the documents it
        // leaves alone. `throughCache` is for a step where the SDK first reports the unchanged result as from cache,
        // which only a listener that includes metadata changes is told: one more frame, with no changes, that turns
        // all three documents into from-cache ones, before the frame that turns the kept ones back.
        async Task Step(string phase, string id, int? rank, string[] expected, string[] kept, Frames step,
            bool throughCache = false, bool rich = false)
        {
            bool rewrapped = throughCache && include;
            await PublishOutside($"{root}/{id}", rank, rich);
            FirestoreDocument[] next = await pair.Expect(phase, Server, Paths(expected));
            watcher.Log(phase);
            frames = new Frames(1, frames.Changes + (rewrapped ? 2 : 1), frames.Added + step.Added, frames.Removed + step.Removed,
                frames.Moved + step.Moved, frames.Replaced + step.Replaced, frames.Rewrapped + (rewrapped ? 3 + kept.Length : 0));
            CheckFrames(phase, state, frames);
            foreach (string path in Paths(kept))
            {
                FirestoreDocument before = previous.Single(d => d.Path == path);
                FirestoreDocument after = next.Single(d => d.Path == path);
                Check.That(ReferenceEquals(after.Fields, before.Fields) && ReferenceEquals(after, before) != rewrapped,
                    $"{phase}: {path} did not change and should be {(rewrapped ? "a new document around the previous snapshot's fields" : "the previous snapshot's document")}");
            }

            previous = next;
        }

        var none = new Frames(0, 0, 0, 0, 0, 0, 0);
        // The document that comes in has a field of every kind, so an added document of more than one small value
        // is compared with the binding's too.
        await Step("enter and leave", "a", 55, ["f", "a", "e"], kept: ["f", "e"], none with { Added = 1, Removed = 1 }, rich: true);
        Check.That(previous[1].Fields.Count == 10, $"enter and leave: a should have arrived with every kind of field: {previous[1]}");
        await Step("move", "e", 65, ["e", "f", "a"], kept: ["f", "a"], none with { Moved = 1 });
        await Step("in place", "f", 61, ["e", "f", "a"], kept: ["e", "a"], none with { Replaced = 1 });
        // The server answers a delete with the query's new result, which does not mention a. The SDK still has a,
        // ranked inside the limit, so it keeps the result it had and calls it from cache until it has asked about a
        // alone and been told it is gone (SnapshotPair allows for the same in every case).
        await Step("delete", "a", null, ["e", "f", "d"], kept: ["e", "f"], none with { Added = 1, Removed = 1 }, throughCache: true);

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_FRAMES changes-ordered-limit{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames}");
    }

    // After the server accepts a write from this device, the SDK keeps showing the document as pending until the
    // write also comes back through the listen stream. The retention case waits for that before its next outside
    // update; an app's next update waits for nothing. Here an outside update is committed as soon as the write is
    // accepted, several times over, so the SDK may deliver it after the write comes back, with it, or before it.
    // Whichever happens is logged, the binding must agree with every snapshot, and the frames must be what the rule
    // gives for that order: no changes-only frame until a frame has gone by with nothing pending.
    private async Task WriteThenOutside()
    {
        const string root = "changes/echo";
        const int rounds = 5;
        string[] paths = [$"{Collection}/{root}/a", $"{Collection}/{root}/b"];
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 100);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");
        FirestoreSnapshotMetadata pending = new(false, true);

        var watcher = new Watcher("echo");
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 100);
        var state = new QueryFrameState();
        using SnapshotPair pair = Compare(ordered, include: false, state);
        await pair.Expect("start", Server, paths);
        var frames = new Frames(Full: 1, Changes: 0, Added: 0, Removed: 0, Moved: 0, Replaced: 0, Rewrapped: 0);
        CheckFrames("start", state, frames);

        int echoFirst = 0, together = 0, updateFirst = 0;
        long a = 10;
        for (int round = 1; round <= rounds; round++)
        {
            long before = a;
            long b = 100 + round;

            // The write shows at once, pending: a full frame.
            Task write = db.Document(paths[1]).Update("rank", Java.Lang.Long.ValueOf(b)).AsTask();
            await watcher.Until($"round {round} local write", pending, a, b);
            await pair.Expect($"round {round} local write", pending, paths);
            frames = frames with { Full = frames.Full + 1 };
            CheckFrames($"round {round} local write", state, frames);

            // The outside update follows the write's acceptance with no wait for the watcher in between.
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await PublishOutside($"{root}/a", (int)++a);
            var raced = (FirestoreQuerySnapshot)await pair.Next($"round {round} outside");
            List<FirestoreQuerySnapshot> seen = await watcher.Until($"round {round} outside", Server, a, b);

            // What the SDK raised first says which order it was. The two listeners leave metadata changes out, so
            // they got one snapshot either way: the first that shows the outside update.
            FirestoreQuerySnapshot first = seen[0];
            bool updated = Watcher.Ranks(first).SequenceEqual([a, b]);
            bool late = updated && first.Metadata == pending;
            if (late)
                updateFirst++;
            else if (updated && first.Metadata == Server && seen.Count == 1)
                together++;
            else if (first.Metadata == Server && Watcher.Ranks(first).SequenceEqual([before, b]) && seen.Count == 2)
                echoFirst++;
            else
                throw new TestFailure($"round {round}: the SDK went through {seen.Count} snapshots in an order this case does not know (see the watcher lines above)");
            Check.That(raced.Metadata == (late ? pending : Server) && Watcher.Ranks(raced).SequenceEqual([a, b]),
                $"round {round} outside: the listeners got {raced.Metadata} [{string.Join(", ", Watcher.Ranks(raced))}]");
            // Sent in full either way: the frame before it had the pending write.
            frames = frames with { Full = frames.Full + 1 };
            CheckFrames($"round {round} outside", state, frames);
            await Settle();
            pair.AssertQuiet($"round {round} outside");

            // With everything settled, one more outside update. If the last frame still showed the write pending
            // (the outside update overtook it), nothing has told Peerless otherwise and this one is sent in full
            // too, b arriving settled. If not, this is a changes-only frame that keeps b.
            await PublishOutside($"{root}/a", (int)++a);
            await watcher.Until($"round {round} settled", Server, a, b);
            FirestoreDocument[] settled = await pair.Expect($"round {round} settled", Server, paths);
            frames = late
                ? frames with { Full = frames.Full + 1 }
                : frames with { Changes = frames.Changes + 1, Replaced = frames.Replaced + 1 };
            CheckFrames($"round {round} settled", state, frames);
            Check.That(settled[1].Metadata == Server && ReferenceEquals(settled[1], raced.Documents[1]) != late,
                $"round {round} settled: b should be {(late ? "a settled document from the full frame" : "the previous snapshot's document")}: {settled[1]}");
        }

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_ORDER changes-write-then-outside: of {rounds} outside updates committed right after an accepted "
            + $"write, {echoFirst} arrived after the write came back, {together} with it, {updateFirst} before it");
        TestRunner.Write($"CHANGES_FRAMES changes-write-then-outside={state.ChangesFrames} full={state.FullFrames}");
    }

    // The binding first, then Peerless in changes mode with the caller's state, back to back on one query.
    private static SnapshotPair Compare(Query target, bool include, QueryFrameState state)
    {
        var pair = new SnapshotPair(View.Ordered, TestRunner.Write);
        try
        {
            var listener = new Observer(pair);
            var native = include ? target.AddSnapshotListener(MetadataChanges.Include!, listener) : target.AddSnapshotListener(listener);
            pair.Remove = native.Remove;
            pair.Peerless = PeerlessListener.Listen(target, pair.Receive, pair.Fail, FrameDelivery.DirectBuffer, observer: null,
                includeMetadataChanges: include, frames: QueryFrames.ChangesAlways, state: state);
            return pair;
        }
        catch
        {
            pair.Dispose();
            throw;
        }
    }

    // Always full frames, whatever the pass's default: the watcher only says what state the device has reached.
    private static IDisposable Watch(Query target, Watcher watcher) =>
        PeerlessListener.Listen(target, watcher.Receive, watcher.Fail, FrameDelivery.DirectBuffer, observer: null,
            includeMetadataChanges: true, frames: QueryFrames.Full);

    // Lets every snapshot Firestore has already raised reach its listener. The call goes through Firestore's own
    // queue, behind whatever is raising snapshots there, and completes on the main thread, behind the callbacks that
    // were posted to it. Only for when nothing is waiting to be written.
    private Task Settle() => db.WaitForPendingWrites().AsTask().WaitAsync(TimeSpan.FromSeconds(15));

    // What a listener's frame state has counted so far.
    private readonly record struct Frames(long Full, long Changes, long Added, long Removed, long Moved, long Replaced, long Rewrapped);

    private static void CheckFrames(string phase, QueryFrameState state, long full, long changes, long replaced, long rewrapped) =>
        CheckFrames(phase, state, new Frames(full, changes, Added: 0, Removed: 0, Moved: 0, replaced, rewrapped));

    private static void CheckFrames(string phase, QueryFrameState state, Frames expected)
    {
        var actual = new Frames(state.FullFrames, state.ChangesFrames, state.Added, state.Removed, state.Moved, state.Replaced, state.Rewrapped);
        Check.That(actual == expected, $"{phase}: the frame state counted {actual}, expected {expected}");
    }

    /// <summary>A listener's snapshots in order, for waiting until the device has reached a state.</summary>
    private sealed class Watcher(string name)
    {
        private readonly Channel<FirestoreQuerySnapshot> events = Channel.CreateUnbounded<FirestoreQuerySnapshot>();

        public void Receive(FirestoreQuerySnapshot snapshot) => events.Writer.TryWrite(snapshot);
        public void Fail(Exception error) => events.Writer.TryComplete(error);

        /// <summary>Logs the snapshots nobody waited for, which say how the SDK got through a step.</summary>
        public void Log(string phase)
        {
            while (events.Reader.TryRead(out FirestoreQuerySnapshot? snapshot))
                TestRunner.Write($"{phase} watcher {name}: {Describe(snapshot)}");
        }

        /// <summary>
        /// Reads on until a snapshot has exactly this metadata and these ranks, in order. Returns every snapshot it
        /// read, that one last: how the SDK got there.
        /// </summary>
        public async Task<List<FirestoreQuerySnapshot>> Until(string phase, FirestoreSnapshotMetadata metadata, params long[] ranks)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            List<FirestoreQuerySnapshot> read = [];
            string last = "nothing";
            while (true)
            {
                FirestoreQuerySnapshot snapshot;
                try
                {
                    snapshot = await events.Reader.ReadAsync(timeout.Token);
                }
                catch (Exception error)
                {
                    throw new InvalidOperationException(
                        $"{phase}: watcher {name} waiting for {metadata} [{string.Join(", ", ranks)}], last saw {last}", error);
                }

                read.Add(snapshot);
                last = Describe(snapshot);
                TestRunner.Write($"{phase} watcher {name}: {last}");
                if (snapshot.Metadata == metadata && Ranks(snapshot).SequenceEqual(ranks))
                    return read;
            }
        }

        public static IEnumerable<long> Ranks(FirestoreQuerySnapshot snapshot) =>
            snapshot.Documents.Select(d => d.Fields["rank"].AsInteger());

        private static string Describe(FirestoreQuerySnapshot snapshot) =>
            $"{snapshot.Metadata} [{string.Join(", ", snapshot.Documents.Select(d => $"{d.Path[(d.Path.LastIndexOf('/') + 1)..]}={d.Fields["rank"].AsInteger()}"))}]";
    }
}
