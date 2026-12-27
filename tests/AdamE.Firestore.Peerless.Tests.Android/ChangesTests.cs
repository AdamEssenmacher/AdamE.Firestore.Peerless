using System.Threading.Channels;
using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

// Changes-only frames (docs/wire-format.md, version 1.1), which a query listener gets unless the app switches them
// off, against the binding on a device: the shared compatibility cases over them, and the cases only they need.
internal sealed partial class MetadataTests
{
    // These two never listen to a query, so they have no changes-only frames to show.
    private static readonly string[] WithoutQueryListener = ["metadata-mismatch-diagnostics", "batch-rejection-filter"];

    private static readonly FirestoreSnapshotMetadata Server = new(false, false);
    private static readonly FirestoreSnapshotMetadata Cache = new(true, false);
    private static readonly FirestoreSnapshotMetadata Pending = new(false, true);
    private static readonly FirestoreSnapshotMetadata CachePending = new(true, true);

    // What the cases here ask the shim for: what the public overloads would in this pass, so in the default pass they
    // test the frames an app gets (with the back-off) and in the changes-always pass the frames with no back-off.
    // They ask through the internal overload only to have the listener's frame state to read.
    private static QueryFrames Mode => PeerlessListener.ResolveQueryFrames();

    // Whether a large change list makes the shim send the next snapshots in full without asking what changed.
    private static bool BacksOff => Mode == QueryFrames.Changes;

    // One launch's cases, as its pass needs them (scripts/test-android-managed.sh requires each by name).
    //
    // In the full pass the public query overloads must send full frames only, because the app's switch says so. The
    // cases run as they are, and so does the seeded run of mixed writes, which is what compares a listener without
    // metadata changes with the binding there: over the device's own writes and their acknowledgements, batches, a
    // limit and the network going off. The last case fails if a changes-only frame was decoded anywhere in the
    // process.
    //
    // In the other two passes the same cases run over changes-only frames. A case that passed without decoding one
    // would have proved nothing about them, so each that listens to a query must have, and the count is logged. The
    // count is the whole process's, so what it shows depends on who listened. In metadata-reconnect,
    // snapshot-semantics and offline-restart every query listener that gets such frames is checked against the
    // binding beside it (metadata-reconnect's warm listener, which is checked against nothing, asks for full
    // frames). terminal-recovery has no binding listener: there the count shows only that denial, recovery and
    // replacement work over changes-only frames, each snapshot checked against what the case wrote. Then come the
    // cases only changes-only frames need, and a last one that fails unless some frame was applied without being
    // raised: the cases with a write of the device's own each check their own count, and this one shows the pass
    // as a whole did not go by without one.
    private static IReadOnlyList<TestCase> OverFrames(TestCase[] cases, Lazy<MetadataTests> tests, bool restart, FramesPass pass)
    {
        // First, and named after the pass, so a launch that was not given the pass the script asked for fails here.
        List<TestCase> all = [new($"pass-{pass.Name()}", () =>
        {
            bool full = AppContext.TryGetSwitch(FramesPasses.FullQueryFramesSwitch, out bool enabled) && enabled;
            Check.That(full == (pass == FramesPass.Full), $"The switch for full frames is {(full ? "set" : "not set")}.");
            Check.That(PeerlessListener.QueryFramesOverride == (pass == FramesPass.ChangesAlways ? QueryFrames.ChangesAlways : null),
                $"The test override is {PeerlessListener.QueryFramesOverride?.ToString() ?? "not set"}.");
            Check.That(PeerlessListener.ResolveQueryFrames() == pass.Frames(),
                $"The public query overloads would ask for {PeerlessListener.ResolveQueryFrames()}, expected {pass.Frames()}.");
            return Task.CompletedTask;
        })];
        if (pass == FramesPass.Full)
        {
            all.AddRange(cases);
            if (!restart)
                all.Add(MixedWritesCase(tests));
            all.Add(new("full-frames-only", () =>
            {
                long frames = QueryFrameState.TotalChangesFrames;
                TestRunner.Write($"CHANGES_FRAMES total={frames}");
                Check.That(frames == 0 && QueryFrameState.TotalNotRaisedFrames == 0,
                    $"{frames} changes-only frames were decoded with the switch for full frames set.");
                return Task.CompletedTask;
            }));
            return all;
        }

        long before = QueryFrameState.TotalChangesFrames;
        long notRaisedBefore = QueryFrameState.TotalNotRaisedFrames;
        all.AddRange(cases.Select(test => WithoutQueryListener.Contains(test.Name) ? test : test with
        {
            Run = async () =>
            {
                long start = QueryFrameState.TotalChangesFrames;
                long startNotRaised = QueryFrameState.TotalNotRaisedFrames;
                await test.Run();
                long frames = QueryFrameState.TotalChangesFrames - start;
                long notRaised = QueryFrameState.TotalNotRaisedFrames - startNotRaised;
                TestRunner.Write($"CHANGES_FRAMES {test.Name}={frames} not-raised={notRaised}");
                Check.That(frames > 0, "No changes-only frame was decoded, so this case did not test them.");
            },
        }));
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
            all.Add(new("changes-local-write", () => tests.Value.LocalWrite(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-local-write-metadata", () => tests.Value.LocalWrite(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-equal-data-write", () => tests.Value.EqualDataWrite(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-equal-data-write-metadata", () => tests.Value.EqualDataWrite(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-server-timestamp", () => tests.Value.ServerTimestamp(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-server-timestamp-metadata", () => tests.Value.ServerTimestamp(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-batch-write", () => tests.Value.BatchWrite(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-batch-write-metadata", () => tests.Value.BatchWrite(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-offline-pending", () => tests.Value.OfflinePending(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-offline-pending-metadata", () => tests.Value.OfflinePending(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-limit-deletes", () => tests.Value.LimitDeletes(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-limit-deletes-metadata", () => tests.Value.LimitDeletes(include: true), TimeoutSeconds: 90));
            all.Add(MixedWritesCase(tests));
            all.Add(new("not-raised-frames-used", () =>
            {
                long frames = QueryFrameState.TotalNotRaisedFrames - notRaisedBefore;
                TestRunner.Write($"NOT_RAISED_FRAMES total={frames}");
                Check.That(frames > 0, "No frame was applied without being raised, so nothing showed a snapshot being kept from the app.");
                return Task.CompletedTask;
            }));
        }

        return all;
    }

    // The one case here that every pass runs.
    private static TestCase MixedWritesCase(Lazy<MetadataTests> tests) =>
        new("changes-mixed-writes", () => tests.Value.SeededMixedWrites(), TimeoutSeconds: 180);

    // A listener that leaves metadata changes out is not shown a snapshot in which a document's pending state or the
    // result's source is all that changed, but the documents Peerless keeps from one changes-only frame to the next
    // must not go stale for it. The binding listens beside it and every snapshot must be equal, each document's
    // metadata included. A third listener, which does include metadata changes, shows when each step has reached the
    // device, including the steps that must reach neither of the other two.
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

        // The result now comes from the server, which neither listener is shown. Nothing was replaced, so the shim
        // sends nothing either: the next frame's metadata says where the result comes from.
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

        // 6. A write from this device shows at once with pending writes: a changes-only frame that carries c with its
        // own pending writes, and leaves a and b as they were.
        Task write = db.Document(paths[2]).Update("rank", Java.Lang.Long.ValueOf(31)).AsTask();
        await watcher.Until("local write", Pending, 11, 21, 31);
        FirestoreDocument[] local = await pair.Expect("local write", Pending, paths);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Server && local[2].Metadata == Pending,
            $"local write: only c should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");
        Check.That(ReferenceEquals(local[0], second[0]) && ReferenceEquals(local[1], second[1]),
            "local write: a and b should be the previous snapshot's documents");

        // 7. The server accepting the write changes only c's pending state, which neither listener is shown. Peerless
        // is sent the settled c all the same, in a frame that isn't raised, and keeps it. (The write's frame is counted
        // only now, here and in every case: nothing says how soon after a write its acknowledgement arrives.)
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("acknowledged", Server, 11, 21, 31);
        await Settle();
        pair.AssertQuiet("acknowledged");
        CheckFrames("acknowledged", state, full: 1, changes: 4, replaced: 4, rewrapped: 2, notRaised: 1);
        FirestoreDocument acknowledged = state.Documents![2];
        Check.That(acknowledged.Metadata == Server && !ReferenceEquals(acknowledged, local[2]),
            $"acknowledged: the result Peerless keeps should have c settled: {acknowledged.Metadata}");

        // 8. So the next snapshot is a changes-only frame too, and its c is the settled one nobody was shown.
        await PublishOutside($"{root}/a", 12);
        await watcher.Until("outside a again", Server, 12, 21, 31);
        FirestoreDocument[] settled = await pair.Expect("outside a again", Server, paths);
        CheckFrames("outside a again", state, full: 1, changes: 5, replaced: 5, rewrapped: 2, notRaised: 1);
        Check.That(ReferenceEquals(settled[2], acknowledged) && settled[2].Fields["rank"].AsInteger() == 31,
            $"outside a again: c should be the settled document at 31: {settled[2]}");

        // 9. b is back to its rank alone, so the document carried replaces one with more fields.
        await PublishOutside($"{root}/b", 22);
        await watcher.Until("outside b again", Server, 12, 22, 31);
        FirestoreDocument[] last = await pair.Expect("outside b again", Server, paths);
        CheckFrames("outside b again", state, full: 1, changes: 6, replaced: 6, rewrapped: 2, notRaised: 1);
        Check.That(ReferenceEquals(last[0], settled[0]) && ReferenceEquals(last[2], settled[2]),
            "outside b again: a and c should be the previous snapshot's documents");
        Check.That(settled[1].Fields.Count == 10 && last[1].Fields.Count == 1,
            $"outside b again: b should have gone from every kind of field to its rank alone: {last[1]}");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(state.Applied == 7, $"Peerless decoded {state.Applied} frames, expected 7");
        TestRunner.Write($"CHANGES_FRAMES changes-exclude-retention={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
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
        Query top = db.Collection($"{Collection}/{root}").OrderBy("rank", Query.Direction.Descending!).Limit(3);

        using Listeners all = await Start(top, root, include, Paths(root, "f", "e", "d"), 60, 50, 40);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        FirestoreDocument[] previous = all.First;
        var frames = new Frames(Full: 1);

        // `step` is what the step's one changes-only frame should add to the counters, and `kept` the documents it
        // leaves alone. `throughCache` is for a step where the SDK first reports the unchanged result as from cache.
        // A listener that includes metadata changes is shown that: one more frame, with no changes, that turns all
        // three documents into from-cache ones, before the frame that turns the kept ones back. One that doesn't is
        // shown nothing, and since no document was replaced the shim sends nothing, so its kept documents stay the
        // objects they were.
        async Task Step(string phase, string id, int? rank, string[] expected, string[] kept, Frames step,
            bool throughCache = false, bool rich = false)
        {
            bool rewrapped = throughCache && include;
            await PublishOutside($"{root}/{id}", rank, rich);
            FirestoreDocument[] next = await pair.Expect(phase, Server, Paths(root, expected));
            watcher.Read(phase);
            frames += step + new Frames(Changes: rewrapped ? 2 : 1, Rewrapped: rewrapped ? 3 + kept.Length : 0);
            CheckFrames(phase, state, frames);
            foreach (string path in Paths(root, kept))
            {
                FirestoreDocument before = previous.Single(d => d.Path == path);
                FirestoreDocument after = next.Single(d => d.Path == path);
                Check.That(ReferenceEquals(after.Fields, before.Fields) && ReferenceEquals(after, before) != rewrapped,
                    $"{phase}: {path} did not change and should be {(rewrapped ? "a new document around the previous snapshot's fields" : "the previous snapshot's document")}");
            }

            previous = next;
        }

        // The document that comes in has a field of every kind, so an added document of more than one small value
        // is compared with the binding's too.
        await Step("enter and leave", "a", 55, ["f", "a", "e"], kept: ["f", "e"], new Frames(Added: 1, Removed: 1), rich: true);
        Check.That(previous[1].Fields.Count == 10, $"enter and leave: a should have arrived with every kind of field: {previous[1]}");
        await Step("move", "e", 65, ["e", "f", "a"], kept: ["f", "a"], new Frames(Moved: 1));
        await Step("in place", "f", 61, ["e", "f", "a"], kept: ["e", "a"], new Frames(Replaced: 1));
        // The server answers a delete with the query's new result, which does not mention a. The SDK still has a,
        // ranked inside the limit, so it keeps the result it had and calls it from cache until it has asked about a
        // alone and been told it is gone (SnapshotPair allows for the same in every case).
        await Step("delete", "a", null, ["e", "f", "d"], kept: ["e", "f"], new Frames(Added: 1, Removed: 1), throughCache: true);

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_FRAMES changes-ordered-limit{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames}");
    }

    // After the server accepts a write from this device, the SDK keeps showing the document as pending until the
    // write also comes back through the listen stream. The retention case waits for that before its next outside
    // update; an app's next update waits for nothing. Here an outside update is committed as soon as the write is
    // accepted, several times over, so the SDK may deliver it after the write comes back, with it, or before it.
    // Whichever happens is logged, the binding must agree with every snapshot, and the frames must be what the rule
    // gives for that order: the write coming back alone is a frame that isn't raised, and nothing is sent in full
    // but what the back-off asks for.
    private async Task WriteThenOutside()
    {
        const string root = "changes/echo";
        const int rounds = 5;
        string[] paths = Paths(root, "a", "b");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 100);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");

        using Listeners all = await Start(ordered, "echo", include: false, paths, 10, 100);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);

        int echoFirst = 0, together = 0, updateFirst = 0;
        long a = 10;
        for (int round = 1; round <= rounds; round++)
        {
            long before = a;
            long b = 100 + round;

            // The write shows at once, pending: a changes-only frame that carries b.
            Task write = db.Document(paths[1]).Update("rank", Java.Lang.Long.ValueOf(b)).AsTask();
            await watcher.Until($"round {round} local write", Pending, a, b);
            await pair.Expect($"round {round} local write", Pending, paths);
            frames += new Frames(Changes: 1, Replaced: 1);

            // The outside update follows the write's acceptance with no wait for the watcher in between.
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await PublishOutside($"{root}/a", (int)++a);
            var raced = (FirestoreQuerySnapshot)await pair.Next($"round {round} outside");
            List<FirestoreQuerySnapshot> seen = await watcher.Until($"round {round} outside", Server, a, b);

            // What the SDK raised first says which order it was. The two listeners leave metadata changes out, so
            // they got one snapshot either way: the first that shows the outside update.
            FirestoreQuerySnapshot first = seen[0];
            bool updated = Watcher.Ranks(first).SequenceEqual([a, b]);
            bool late = updated && first.Metadata == Pending;
            bool both = updated && first.Metadata == Server && seen.Count == 1;
            if (late)
                updateFirst++;
            else if (both)
                together++;
            else if (first.Metadata == Server && Watcher.Ranks(first).SequenceEqual([before, b]) && seen.Count == 2)
                echoFirst++;
            else
                throw new TestFailure($"round {round}: the SDK went through {seen.Count} snapshots in an order this case does not know (see the watcher lines above)");
            Check.That(raced.Metadata == (late ? Pending : Server) && Watcher.Ranks(raced).SequenceEqual([a, b]),
                $"round {round} outside: the listeners got {raced.Metadata} [{string.Join(", ", Watcher.Ranks(raced))}]");
            // The write coming back alone, before or after the update, is a frame of its own that isn't raised.
            // Coming back with the update it is one frame that carries both documents.
            await Settle();
            pair.AssertQuiet($"round {round} outside");
            frames += both ? new Frames(Changes: 1, Replaced: 2) : new Frames(Changes: 2, Replaced: 2, NotRaised: 1);
            CheckFrames($"round {round} outside", state, frames);

            // With everything settled, one more outside update: a changes-only frame that keeps b, the settled b
            // of the frame that brought the write back. That is the last snapshot's own b unless the write came back
            // after it. One exception, with the back-off: a frame that carried both documents of this result of two
            // was a large one, so the shim sends this snapshot in full without asking what changed.
            bool inFull = both && BacksOff;
            await PublishOutside($"{root}/a", (int)++a);
            await watcher.Until($"round {round} settled", Server, a, b);
            FirestoreDocument[] settled = await pair.Expect($"round {round} settled", Server, paths);
            frames += inFull ? new Frames(Full: 1) : new Frames(Changes: 1, Replaced: 1);
            CheckFrames($"round {round} settled", state, frames);
            Check.That(settled[1].Metadata == Server && ReferenceEquals(settled[1], raced.Documents[1]) == !(late || inFull),
                $"round {round} settled: b should be {(late ? "the settled document of the frame that wasn't raised" : inFull ? "a new document from the full frame" : "the previous snapshot's document")}: {settled[1]}");
        }

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_ORDER changes-write-then-outside: of {rounds} outside updates committed right after an accepted "
            + $"write, {echoFirst} arrived after the write came back, {together} with it, {updateFirst} before it");
        TestRunner.Write($"CHANGES_FRAMES changes-write-then-outside={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // The device's own writes, which are what changes-only frames were rebuilt for. A write that changes a document
    // is shown at once with pending writes, and its acknowledgement changes that document's pending state alone: a
    // snapshot Firestore raises only to a listener that asked for metadata changes. The shim listens with them
    // either way, so it hears of the acknowledgement, and for a listener that didn't ask it sends the settled
    // document in a frame that isn't raised. The binding listens beside Peerless, registered as the app asked: every
    // snapshot it is shown must be equal, and it must be shown no more and no fewer.
    private async Task LocalWrite(bool include)
    {
        string root = $"changes/{(include ? "local-metadata" : "local")}";
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");

        using Listeners all = await Start(ordered, root, include, paths, 10, 20, 30);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);

        // The server has accepted a write and the write has come back through the listen stream: the documents it
        // wrote are no longer pending and nothing else changed. Returns the result as the app now has it, or, for a
        // listener that isn't shown this, as Peerless keeps it.
        async Task<FirestoreDocument[]> Acknowledged(string phase, Task write, string[] expected, params long[] ranks)
        {
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until(phase, Server, ranks);
            if (include)
            {
                FirestoreDocument[] shown = await pair.Expect(phase, Server, expected);
                frames += new Frames(Changes: 1, Replaced: 1);
                CheckFrames(phase, state, frames);
                return shown;
            }

            await Barrier();
            pair.AssertQuiet(phase);
            frames += new Frames(Changes: 1, Replaced: 1, NotRaised: 1);
            CheckFrames(phase, state, frames);
            return state.Documents!;
        }

        // 1. A write that changes b: both are shown it, pending, in a frame that carries b alone.
        Task write = UpdateRank(At(root, "b"), 21);
        await watcher.Until("local write", Pending, 10, 21, 30);
        FirestoreDocument[] local = await pair.Expect("local write", Pending, paths);
        frames += new Frames(Changes: 1, Replaced: 1);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Pending && local[2].Metadata == Server,
            $"local write: only b should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");
        Check.That(ReferenceEquals(local[0], all.First[0]) && ReferenceEquals(local[2], all.First[2]),
            "local write: a and c should be the previous snapshot's documents");

        // 2. Its acknowledgement.
        FirestoreDocument[] acknowledged = await Acknowledged("acknowledged", write, paths, 10, 21, 30);
        Check.That(acknowledged[1].Metadata == Server && acknowledged[1].Fields["rank"].AsInteger() == 21
            && !ReferenceEquals(acknowledged[1], local[1]), $"acknowledged: b should be settled at 21: {acknowledged[1]}");
        Check.That(ReferenceEquals(acknowledged[0], local[0]) && ReferenceEquals(acknowledged[2], local[2]),
            "acknowledged: a and c should be the documents they were");

        // 3. A change from outside: b is the settled document the acknowledgement brought, shown or not.
        await PublishOutside($"{root}/a", 11);
        await watcher.Until("outside a", Server, 11, 21, 30);
        FirestoreDocument[] outside = await pair.Expect("outside a", Server, paths);
        frames += new Frames(Changes: 1, Replaced: 1);
        CheckFrames("outside a", state, frames);
        Check.That(ReferenceEquals(outside[1], acknowledged[1]) && ReferenceEquals(outside[2], acknowledged[2]),
            "outside a: b and c should be the documents the acknowledgement left");

        // 4. A document the device creates, and its acknowledgement.
        string[] four = Paths(root, "a", "b", "c", "d");
        Task create = SetRank(At(root, "d"), 40);
        await watcher.Until("local create", Pending, 11, 21, 30, 40);
        FirestoreDocument[] created = await pair.Expect("local create", Pending, four);
        frames += new Frames(Changes: 1, Added: 1);
        Check.That(created[3].Metadata == Pending && ReferenceEquals(created[1], outside[1]),
            $"local create: d should be pending beside the documents that were there: {created[3].Metadata}");
        await Acknowledged("create acknowledged", create, four, 11, 21, 30, 40);

        // 5. A document the device deletes is gone at once, and takes its pending writes with it. Nothing in the
        // result changes when the server accepts that, so nobody is told.
        Task delete = At(root, "d").Delete().AsTask();
        await watcher.Until("local delete", Server, 11, 21, 30);
        await pair.Expect("local delete", Server, paths);
        frames += new Frames(Changes: 1, Removed: 1);
        CheckFrames("local delete", state, frames);
        await delete.WaitAsync(TimeSpan.FromSeconds(15));
        await Settle();
        pair.AssertQuiet("delete acknowledged");
        CheckFrames("delete acknowledged", state, frames);

        // 6. A write that changes nothing: b gets the rank it has. To Firestore only b's pending state changes, so
        // even the write itself is shown only to a listener that asked for metadata changes.
        Task same = UpdateRank(At(root, "b"), 21);
        await watcher.Until("equal write", Pending, 11, 21, 30);
        if (include)
        {
            FirestoreDocument[] equal = await pair.Expect("equal write", Pending, paths);
            frames += new Frames(Changes: 1, Replaced: 1);
            Check.That(equal[1].Metadata == Pending, $"equal write: b should be pending: {equal[1].Metadata}");
        }
        else
        {
            await Barrier();
            pair.AssertQuiet("equal write");
            frames += new Frames(Changes: 1, Replaced: 1, NotRaised: 1);
            if (await KeptUnseen("equal write", state, 1, frames) is { } unseen)
                Check.That(unseen.Metadata == Pending, $"equal write: the result Peerless keeps should have b pending: {unseen.Metadata}");
        }

        FirestoreDocument[] settled = await Acknowledged("equal write acknowledged", same, paths, 11, 21, 30);

        // 7. And after all of it a change from outside finds b settled.
        await PublishOutside($"{root}/c", 31);
        await watcher.Until("outside c", Server, 11, 21, 31);
        FirestoreDocument[] last = await pair.Expect("outside c", Server, paths);
        frames += new Frames(Changes: 1, Replaced: 1);
        CheckFrames("outside c", state, frames);
        Check.That(ReferenceEquals(last[1], settled[1]) && last[1].Metadata == Server,
            $"outside c: b should be the settled document the last acknowledgement left: {last[1].Metadata}");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(state.NotRaisedFrames == (include ? 0 : 4), $"{state.NotRaisedFrames} frames were not raised");
        TestRunner.Write($"CHANGES_FRAMES changes-local-write{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // The write that the shim listens with metadata changes for. Firestore on Android calls every NaN equal to every
    // other, so writing a NaN with another payload over one changes, to Firestore, the document's pending state and
    // nothing else: a listener without metadata changes is shown neither the write nor its acknowledgement, and an
    // encoder registered that way would never be handed the new document, so .NET would go on showing the old value.
    // The value an app sees in the next snapshot it is shown must be the one Firestore has by then: the server's
    // once the write is acknowledged (the emulator stores one NaN for all of them), the written one before that. A
    // listener with metadata changes is shown each step, and each must have the value of that step.
    private async Task EqualDataWrite(bool include)
    {
        string root = $"changes/{(include ? "equal-metadata" : "equal")}";
        const long written = 0x7FF8_0000_0000_0A11;
        const long writtenOffline = 0x7FF8_0000_0000_0B22;
        // Four documents, so that the two writes the server accepts at the end are not more than half of the result,
        // which would start a back-off if they arrived together.
        string[] paths = Paths(root, "a", "b", "c", "d");
        await PublishFieldsOutside($"{root}/a", """{"rank":{"integerValue":"10"},"n":{"doubleValue":"NaN"}}""");
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        await PublishOutside($"{root}/d", 40);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");
        static long Bits(FirestoreDocument document) => BitConverter.DoubleToInt64Bits(document.Fields["n"].AsDouble());
        Task Write(long bits) => At(root, "a").Update("n", Java.Lang.Double.ValueOf(BitConverter.Int64BitsToDouble(bits))).AsTask();

        using Listeners all = await Start(ordered, root, include, paths, 10, 20, 30, 40);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);
        long shown = Bits(all.First[0]);
        Check.That(double.IsNaN(all.First[0].Fields["n"].AsDouble()) && shown != written && shown != writtenOffline,
            $"start: a's n should be a NaN other than the ones to be written: 0x{shown:X16}");

        // A step in which nothing changed to Firestore but pending states or where the result is from, which the
        // watcher has seen. A listener with metadata changes is shown it, in the frame `step` counts. One without is
        // shown nothing, and `unseen` is what Peerless is sent. Returns a as the app was shown it, or else as Peerless
        // keeps it.
        async Task<FirestoreDocument> MetadataOnly(string phase, FirestoreSnapshotMetadata metadata, Frames step, Frames unseen)
        {
            if (include)
            {
                FirestoreDocument[] seen = await pair.Expect(phase, metadata, paths);
                frames += step;
                CheckFrames(phase, state, frames);
                return seen[0];
            }

            await Barrier();
            pair.AssertQuiet(phase);
            frames += unseen;
            CheckFrames(phase, state, frames);
            return state.Documents![0];
        }

        // 1. The write. The watcher, whose frames are the SDK's documents in full, shows the SDK has the NaN that
        // was written, and so must what Peerless keeps, shown or not.
        Task write = Write(written);
        List<FirestoreQuerySnapshot> pending = await watcher.Until("equal write", Pending, 10, 20, 30, 40);
        Check.That(Bits(pending[^1].Documents[0]) == written,
            $"equal write: the SDK's document has the NaN 0x{Bits(pending[^1].Documents[0]):X16}, not the one written, so this case shows nothing");
        FirestoreDocument? equal;
        if (include)
        {
            equal = (await pair.Expect("equal write", Pending, paths))[0];
            frames += new Frames(Changes: 1, Replaced: 1);
        }
        else
        {
            await Barrier();
            pair.AssertQuiet("equal write");
            frames += new Frames(Changes: 1, Replaced: 1, NotRaised: 1);
            equal = await KeptUnseen("equal write", state, 0, frames);
        }

        Check.That(equal is null || (Bits(equal) == written && equal.Metadata == Pending),
            $"equal write: Peerless has the NaN 0x{(equal is null ? 0 : Bits(equal)):X16} with {equal?.Metadata}");

        // 2. Its acknowledgement, which is the server's document.
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        List<FirestoreQuerySnapshot> accepted = await watcher.Until("acknowledged", Server, 10, 20, 30, 40);
        long acknowledged = Bits(accepted[^1].Documents[0]);
        TestRunner.Write($"acknowledged: the server's document has the NaN 0x{acknowledged:X16}");
        FirestoreDocument kept = await MetadataOnly("acknowledged", Server,
            new Frames(Changes: 1, Replaced: 1), unseen: new Frames(Changes: 1, Replaced: 1, NotRaised: 1));
        Check.That(Bits(kept) == acknowledged && kept.Metadata == Server,
            $"acknowledged: Peerless has the NaN 0x{Bits(kept):X16} with {kept.Metadata}");

        // 3. A change from outside, which both kinds of listener are shown: a's value must be the acknowledged one,
        // as the binding's is (the two snapshots are compared whole), in the document the acknowledgement brought.
        // Peerless had the written one before that, so a document it failed to replace would show here.
        await PublishOutside($"{root}/b", 21);
        await watcher.Until("outside b", Server, 10, 21, 30, 40);
        FirestoreDocument[] after = await pair.Expect("outside b", Server, paths);
        frames += new Frames(Changes: 1, Replaced: 1);
        CheckFrames("outside b", state, frames);
        Check.That(Bits(after[0]) == acknowledged && ReferenceEquals(after[0], kept),
            $"outside b: a's n is the NaN 0x{Bits(after[0]):X16}, and the acknowledged one is 0x{acknowledged:X16}");

        // 4. The same with the network off, where the write stays pending: the next snapshot both are shown comes
        // before any acknowledgement, and a's value in it must be the one that was written. Going offline is a frame
        // with no changes for the listener that is shown it, which turns all four documents into from-cache ones.
        // For the other it is nothing, and the write, a frame that isn't raised, is the first since the result came
        // from the cache, so it turns the other three into from-cache documents as well.
        Task offline, other;
        await DisableNetwork();
        try
        {
            await watcher.Until("offline", Cache, 10, 21, 30, 40);
            await MetadataOnly("offline", Cache, new Frames(Changes: 1, Rewrapped: 4), unseen: default);
            offline = Write(writtenOffline);
            pending = await watcher.Until("offline equal write", CachePending, 10, 21, 30, 40);
            Check.That(Bits(pending[^1].Documents[0]) == writtenOffline,
                $"offline equal write: the SDK's document has the NaN 0x{Bits(pending[^1].Documents[0]):X16}");
            kept = await MetadataOnly("offline equal write", CachePending,
                new Frames(Changes: 1, Replaced: 1), unseen: new Frames(Changes: 1, Replaced: 1, Rewrapped: 3, NotRaised: 1));
            Check.That(Bits(kept) == writtenOffline && kept.Metadata == CachePending,
                $"offline equal write: Peerless has the NaN 0x{Bits(kept):X16} with {kept.Metadata}");

            other = UpdateRank(At(root, "c"), 31);
            await watcher.Until("offline write", CachePending, 10, 21, 31, 40);
            FirestoreDocument[] unsettled = await pair.Expect("offline write", CachePending, paths);
            frames += new Frames(Changes: 1, Replaced: 1);
            CheckFrames("offline write", state, frames);
            Check.That(Bits(unsettled[0]) == writtenOffline && unsettled[0].Metadata == CachePending && ReferenceEquals(unsettled[0], kept),
                $"offline write: a's n is the NaN 0x{Bits(unsettled[0]):X16} with {unsettled[0].Metadata}, and the written one is 0x{writtenOffline:X16}");
        }
        finally
        {
            // Back online whether or not the offline steps passed, so a failure here doesn't fail every later case.
            await EnableNetwork();
        }

        // 5. Both writes are accepted. How the SDK gets there is its own affair, and the listeners must agree on
        // whatever they were shown of it. Then the result Peerless keeps has the server's value again.
        await Task.WhenAll(offline, other).WaitAsync(TimeSpan.FromSeconds(15));
        accepted = await watcher.Until("online", Server, 10, 21, 31, 40);
        acknowledged = Bits(accepted[^1].Documents[0]);
        await pair.Drain("online", Barrier);
        kept = state.Documents![0];
        Check.That(Bits(kept) == acknowledged && kept.Metadata == Server && state is { FullFrames: 1, PendingDocuments: 0 },
            $"online: the result Peerless keeps has the NaN 0x{Bits(kept):X16} with {kept.Metadata}, after {state.FullFrames} full frames");

        await PublishOutside($"{root}/b", 22);
        await watcher.Until("outside b again", Server, 10, 22, 31, 40);
        after = await pair.Expect("outside b again", Server, paths);
        Check.That(Bits(after[0]) == acknowledged && after[0].Metadata == Server,
            $"outside b again: a's n is the NaN 0x{Bits(after[0]):X16}, and the acknowledged one is 0x{acknowledged:X16}");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(include ? state.NotRaisedFrames == 0 : state.NotRaisedFrames >= 3, $"{state.NotRaisedFrames} frames were not raised");
        TestRunner.Write($"CHANGES_FRAMES changes-equal-data-write{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // A server timestamp that has not been set yet reaches an app as a null, so writing one over a null changes
    // nothing .NET can see in the document's fields. Firestore does call it a change, and raises the snapshot to
    // every listener: which snapshots an app is shown can only be decided where Firestore's own answer is to hand,
    // in the shim. The first write here is accepted once the network is back, and the time arrives. The second is
    // one the rules reject, so the document goes back to what it was. The SDK reconnects in its own order, so across
    // each reconnect the two listeners are compared snapshot for snapshot, however many there are.
    private async Task ServerTimestamp(bool include)
    {
        string root = $"changes/{(include ? "stamp-metadata" : "stamp")}";
        string[] paths = Paths(root, "a", "locked", "c");
        const string unset = """{"rank":{"integerValue":"RANK"},"stamp":{"nullValue":null}}""";
        await PublishFieldsOutside($"{root}/a", unset.Replace("RANK", "10"));
        await PublishFieldsOutside($"{root}/locked", unset.Replace("RANK", "20"));
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");
        static FirestoreDocument[] Documents(FirestoreSnapshot snapshot) => [.. ((FirestoreQuerySnapshot)snapshot).Documents];

        using Listeners all = await Start(ordered, root, include, paths, 10, 20, 30);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);

        // The network going off changes where the result comes from and nothing else: a listener with metadata
        // changes is shown that, in a frame with no changes that turns every document into a from-cache one. One
        // without is shown nothing, and Peerless is sent nothing.
        async Task Offline(string phase, params long[] ranks)
        {
            await watcher.Until(phase, Cache, ranks);
            if (include)
            {
                await pair.Expect(phase, Cache, paths);
                frames += new Frames(Changes: 1, Rewrapped: 3);
            }
            else
            {
                await Barrier();
                pair.AssertQuiet(phase);
            }

            CheckFrames(phase, state, frames);
        }

        // 1. Offline, a server timestamp is written over a's null. Both listeners are shown a snapshot in which a
        // has pending writes and, to .NET, the fields it had.
        Task first, second;
        await DisableNetwork();
        try
        {
            await Offline("offline", 10, 20, 30);
            first = At(root, "a").Update("stamp", FieldValue.ServerTimestamp()).AsTask();
            FirestoreDocument[] tentative = await pair.Expect("pending stamp", CachePending, paths);
            frames += new Frames(Changes: 1, Replaced: 1, Rewrapped: include ? 0 : 2);
            CheckFrames("pending stamp", state, frames);
            Check.That(tentative[0].Metadata == CachePending && tentative[0].Fields["stamp"].Kind == FirestoreValueKind.Null
                && tentative[0].Fields.Equals(all.First[0].Fields),
                $"pending stamp: a should be pending with the fields it had, a null where the time will be: {tentative[0]}");

            // 2. And again while the first is waiting. Whether Firestore calls that a change is its own affair:
            // Peerless must be shown what the binding is.
            second = At(root, "a").Update("stamp", FieldValue.ServerTimestamp()).AsTask();
            List<FirestoreSnapshot> again = await pair.Drain("second stamp", Barrier);
            frames += new Frames(Changes: again.Count, Replaced: again.Count);
            CheckFrames("second stamp", state, frames);
            TestRunner.Write($"CHANGES_ORDER {root}: a second pending server timestamp over the first was shown {again.Count} times");
        }
        finally
        {
            // Back online whether or not the offline steps passed, so a failure here doesn't fail every later case.
            await EnableNetwork();
        }

        // 3. Both writes are accepted, and a's time is the server's.
        await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("resolved", Server, 10, 20, 30);
        List<FirestoreSnapshot> resolved = await pair.Drain("resolved", Barrier);
        Check.That(resolved.Count > 0 && Documents(resolved[^1])[0].Fields["stamp"].Kind == FirestoreValueKind.Timestamp,
            $"resolved: after {resolved.Count} snapshots the listeners have not been shown the server's time");
        Check.That(state is { FullFrames: 1, PendingDocuments: 0 },
            $"resolved: {state.FullFrames} full frames, and the result Peerless keeps has {state.PendingDocuments} pending documents");

        // Whatever the listeners were last shown, the next snapshot has a settled, with its time.
        await PublishOutside($"{root}/c", 31);
        await watcher.Until("outside c", Server, 10, 20, 31);
        FirestoreDocument[] settled = await pair.Expect("outside c", Server, paths);
        Check.That(settled[0].Metadata == Server && settled[0].Fields["stamp"].Kind == FirestoreValueKind.Timestamp,
            $"outside c: a should be settled with its time: {settled[0]}");
        frames = Count(state);

        // 4. Offline again, a server timestamp over the null of a document the rules let nobody update.
        Task rejected;
        await DisableNetwork();
        try
        {
            await Offline("offline again", 10, 20, 31);
            rejected = At(root, "locked").Update("stamp", FieldValue.ServerTimestamp()).AsTask();
            FirestoreDocument[] tentative = await pair.Expect("rejected stamp", CachePending, paths);
            Check.That(tentative[1].Metadata == CachePending && tentative[1].Fields["stamp"].Kind == FirestoreValueKind.Null,
                $"rejected stamp: locked should be pending with a null where the time would be: {tentative[1]}");
        }
        finally
        {
            await EnableNetwork();
        }

        // 5. The server refuses it, and the document is what it was: a null that was never anything else to .NET,
        // on a document that no longer has pending writes.
        try
        {
            await rejected.WaitAsync(TimeSpan.FromSeconds(15));
            throw new TestFailure("The rules accepted an update of a locked document.");
        }
        catch (InvalidOperationException error) when (error.InnerException is FirebaseFirestoreException native
            && native.GetCode() == FirebaseFirestoreException.Code.PermissionDenied)
        {
            TestRunner.Write($"Write rejected: {error.Message}");
        }

        await watcher.Until("rolled back", Server, 10, 20, 31);
        List<FirestoreSnapshot> rolled = await pair.Drain("rolled back", Barrier);
        Check.That(rolled.Count > 0, "rolled back: the listeners were not shown the write being undone");
        FirestoreDocument locked = Documents(rolled[^1])[1];
        Check.That(!locked.Metadata.HasPendingWrites && locked.Fields["stamp"].Kind == FirestoreValueKind.Null,
            $"rolled back: locked should have no pending writes and its null: {locked} with {locked.Metadata}");
        Check.That(state is { FullFrames: 1, PendingDocuments: 0 },
            $"rolled back: {state.FullFrames} full frames, and the result Peerless keeps has {state.PendingDocuments} pending documents");

        await PublishOutside($"{root}/c", 32);
        await watcher.Until("outside c again", Server, 10, 20, 32);
        FirestoreDocument[] last = await pair.Expect("outside c again", Server, paths);
        Check.That(last[1].Metadata == Server && last[1].Fields["stamp"].Kind == FirestoreValueKind.Null,
            $"outside c again: locked should be settled with its null: {last[1]}");

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_FRAMES changes-server-timestamp{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // Batches of the device's own, and commits from outside, that change many documents at once. A long change list
    // is where the shim's rules are. The acknowledgement of more than 32 documents, and of more than a quarter of the
    // result, is too much to send to an app that isn't shown it, so nothing is sent and the next snapshot goes in
    // full. And with the back-off, a list that changed more than half of the result makes the next snapshot a full
    // frame, whatever it holds. Every frame count here follows from those rules (PeerlessListeners.Encoder), and every
    // snapshot must equal the binding's.
    private async Task BatchWrite(bool include)
    {
        string root = $"changes/{(include ? "batch-metadata" : "batch")}";
        const int size = 140;
        const int quarter = 35;
        const int most = 100;
        string[] ids = [.. Enumerable.Range(0, size).Select(index => $"d{index:000}")];
        string[] added = [.. Enumerable.Range(0, 50).Select(index => $"e{index:000}")];
        int[] ranks = [.. Enumerable.Range(0, size).Select(index => 100 * (index + 1))];
        await CommitOutside(ids.Select((id, index) => ($"{root}/{id}", (int?)ranks[index])));
        string[] paths = Paths(root, ids);
        string[] grown = Paths(root, [.. ids, .. added]);
        long[] Ranks(bool withAdded = false) =>
            [.. ranks.Select(rank => (long)rank), .. withAdded ? added.Select((_, index) => 20_000L + index) : []];
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");

        using Listeners all = await Start(ordered, root, include, paths, Ranks());
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);

        // The first `count` documents each get one more, which keeps the order, through one batch on the device.
        Task Update(int count)
        {
            using WriteBatch batch = db.Batch();
            for (int index = 0; index < count; index++)
                batch.Update(At(root, ids[index]), "rank", Java.Lang.Long.ValueOf(++ranks[index]));
            return batch.Commit().AsTask();
        }

        async Task<FirestoreDocument[]> Shown(string phase, FirestoreSnapshotMetadata metadata, Frames step, bool withAdded = false)
        {
            await watcher.Until(phase, metadata, Ranks(withAdded));
            FirestoreDocument[] shown = await pair.Expect(phase, metadata, withAdded ? grown : paths);
            frames += step;
            if (metadata != Pending) // or its acknowledgement's frame may be counted already
                CheckFrames(phase, state, frames);
            return shown;
        }

        // The acknowledgement of a batch. A listener with metadata changes is shown it, and `step` is the frame it
        // arrives in. One without is shown nothing, and `unseen` is what Peerless is sent: nothing at all when the
        // list is too long to be worth sending.
        async Task Acknowledged(string phase, Task write, Frames step, Frames unseen, bool withAdded = false)
        {
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            if (include)
            {
                await Shown(phase, Server, step, withAdded);
                return;
            }

            await watcher.Until(phase, Server, Ranks(withAdded));
            await Barrier();
            pair.AssertQuiet(phase);
            frames += unseen;
            CheckFrames(phase, state, frames);
        }

        async Task<FirestoreDocument[]> Outside(string phase, Frames step, params int[] changed)
        {
            foreach (int index in changed)
                ranks[index] += 3;
            await CommitOutside(changed.Select(index => ($"{root}/{ids[index]}", (int?)ranks[index])));
            return await Shown(phase, Server, step);
        }

        // What the listener that was sent nothing for an acknowledgement gets next is a full frame, because it no
        // longer has what a changes-only frame would build on. The other listener gets the changes.
        Frames AfterUnsent(Frames changes) => include ? changes : new Frames(Full: 1);

        // 1. A quarter of the result, twice: a changes-only frame of 35 each time, and acknowledgements short enough
        // to send unseen.
        for (int round = 1; round <= 2; round++)
        {
            Task write = Update(quarter);
            await Shown($"quarter {round}", Pending, new Frames(Changes: 1, Replaced: quarter));
            await Acknowledged($"quarter {round} acknowledged", write,
                new Frames(Changes: 1, Replaced: quarter), unseen: new Frames(Changes: 1, Replaced: quarter, NotRaised: 1));
        }

        // 2. One document more, three times: the listener that isn't shown the acknowledgements is sent nothing for
        // them, so each batch after the first is a full frame for it.
        for (int round = 1; round <= 3; round++)
        {
            var changes = new Frames(Changes: 1, Replaced: quarter + 1);
            Task write = Update(quarter + 1);
            await Shown($"over a quarter {round}", Pending, round == 1 ? changes : AfterUnsent(changes));
            await Acknowledged($"over a quarter {round} acknowledged", write, changes, unseen: default);
        }

        // 3. One document from outside: every document in it is settled, those of the unsent acknowledgement too.
        var single = new Frames(Changes: 1, Replaced: 1);
        FirestoreDocument[] one = await Outside("outside one", AfterUnsent(single), 0);
        Check.That(one.All(document => document.Metadata == Server), "outside one: every document should be settled");

        // 4. And one more: changes-only frames are back, and what didn't change is the last snapshot's document.
        FirestoreDocument[] next = await Outside("outside another", single, 1);
        Check.That(ReferenceEquals(next[0], one[0]) && ReferenceEquals(next[^1], one[^1]) && !ReferenceEquals(next[1], one[1]),
            "outside another: only d001 should be a new document");

        // 5. 100 of 140: still one changes-only frame, but a large list, which starts the back-off. Its acknowledgement
        // is a full frame for a listener that is shown it while the shim backs off, and nothing for one that isn't.
        // After it, one document from outside, and another.
        Task large = Update(most);
        await Shown("batch of 100", Pending, new Frames(Changes: 1, Replaced: most));
        await Acknowledged("batch of 100 acknowledged", large,
            BacksOff ? new Frames(Full: 1) : new Frames(Changes: 1, Replaced: most), unseen: default);
        await Outside("outside after the batch", AfterUnsent(single), 0);
        await Outside("outside once more", single, 1);

        // 6. A batch that creates 50 documents: one changes-only frame that adds them. Their acknowledgement is over a
        // quarter of the 190 there are now, and again is too long to send unseen.
        Task create;
        using (WriteBatch batch = db.Batch())
        {
            for (int index = 0; index < added.Length; index++)
            {
                using var fields = new Java.Util.HashMap();
                fields.Put(new Java.Lang.String("rank"), Java.Lang.Long.ValueOf(20_000 + index));
                batch.Set(At(root, added[index]), fields);
            }

            create = batch.Commit().AsTask();
        }

        await Shown("batch creates 50", Pending, new Frames(Changes: 1, Added: added.Length), withAdded: true);
        await Acknowledged("creation acknowledged", create, new Frames(Changes: 1, Replaced: added.Length), unseen: default, withAdded: true);

        // 7. One commit from outside deletes the 50 again. The emulator's answer to a delete is the query's new
        // result, which says nothing of what is gone, so the SDK finds out about each missing document for itself,
        // one snapshot after another, from the cache: how many is its own affair, and the two listeners must have
        // been shown the same ones. The listener that was left without a base gets the first of them in full.
        await CommitOutside(added.Select(id => ($"{root}/{id}", (int?)null)));
        await watcher.Until("outside deletes 50", Server, Ranks());
        List<FirestoreSnapshot> removed = await pair.Drain("outside deletes 50", Barrier);
        Check.That(removed.Count > 0 && ((FirestoreQuerySnapshot)removed[^1]).Documents.Select(document => document.Path).SequenceEqual(paths),
            $"outside deletes 50: after {removed.Count} snapshots the listeners have not been shown the 140 documents that are left");
        frames += new Frames(Full: include ? 0 : 1);
        Check.That(state.FullFrames == frames.Full && state.Removed + (include ? 0 : 1) >= added.Length,
            $"outside deletes 50: the frame state counted {Count(state)}");
        frames = Count(state);

        // A listener without metadata changes may have been left with the result as it came from the cache, and is
        // not told when the server confirms it. One document from outside brings both to the server's result.
        ranks[^1] += 3;
        await PublishOutside($"{root}/{ids[^1]}", ranks[^1]);
        await watcher.Until("after the deletes", Server, Ranks());
        FirestoreDocument[] confirmed = await pair.Expect("after the deletes", Server, paths);
        Check.That(confirmed.All(document => document.Metadata == Server) && state.FullFrames == frames.Full,
            $"after the deletes: every document should be settled and from the server, with no full frame: {Count(state)}");
        frames = Count(state);

        // 8. One commit from outside changes 100 of 140: a large list again.
        await Outside("outside changes 100", new Frames(Changes: 1, Replaced: most), [.. Enumerable.Range(0, most)]);

        // 9. So with the back-off the next snapshot goes in full without the shim asking what changed, one document
        // though it is, and the one after is a changes-only frame again.
        await Outside("after the large list", BacksOff ? new Frames(Full: 1) : single, size - 1);
        await Outside("after the back-off", single, size - 2);

        // 10. The back-off grows while large lists keep coming, to four snapshots and no further: of sixteen commits
        // that each change 100 documents, the shim asks about the first, third, sixth, eleventh and sixteenth.
        for (int commit = 1; commit <= 16; commit++)
        {
            bool inFull = BacksOff && commit is not (1 or 3 or 6 or 11 or 16);
            await Outside($"large commit {commit}", inFull ? new Frames(Full: 1) : new Frames(Changes: 1, Replaced: most),
                [.. Enumerable.Range(0, most)]);
        }

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_FRAMES changes-batch-write{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // The network going off and coming back changes where a result comes from (isFromCache) and nothing else, which
    // only a listener with metadata changes is shown. The documents Peerless keeps must take the new isFromCache and
    // keep their own pending writes, whether a frame said so at the time (to a listener that is shown the change) or
    // only the next frame that carries something does (to one that isn't). Each round takes the network away right
    // behind a write, so that the write is still pending when the result turns into a from-cache one; the SDK may
    // get the write through first, so the round says which it was and one of them must have gone as meant.
    private async Task OfflinePending(bool include)
    {
        string root = $"changes/{(include ? "offline-metadata" : "offline")}";
        const int rounds = 3;
        string[] ids = ["a", "b", "c", "d", "e", "f"];
        long[] ranks = [10, 20, 30, 40, 50, 60];
        string[] paths = Paths(root, ids);
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (int)ranks[index]);
        Query ordered = db.Collection($"{Collection}/{root}").OrderBy("rank");
        static FirestoreDocument[] Documents(FirestoreSnapshot snapshot) => [.. ((FirestoreQuerySnapshot)snapshot).Documents];

        using Listeners all = await Start(ordered, root, include, paths, ranks);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);
        var frames = new Frames(Full: 1);

        int kept = 0;
        for (int round = 1; round <= rounds; round++)
        {
            // 1. b is written and the network taken away at once.
            Task write, other;
            ranks[1]++;
            write = UpdateRank(At(root, "b"), ranks[1]);
            await DisableNetwork();
            try
            {
                await Barrier();
                List<FirestoreQuerySnapshot> seen = watcher.Read($"round {round} offline");
                Check.That(seen.Count >= 2 && seen[0].Metadata == Pending && seen[^1].Metadata.IsFromCache,
                    $"round {round} offline: the watcher was shown {seen.Count} snapshots, ending in {(seen.Count == 0 ? "none" : seen[^1].Metadata)}");
                bool pending = seen.Count == 2 && seen[1].Metadata == CachePending;
                List<FirestoreSnapshot> offline = await pair.Drain($"round {round} offline", Barrier);
                if (pending)
                {
                    // The write, and then its result from the cache with b still pending. A listener with metadata
                    // changes is shown both, the second in a frame with no changes that gives every document the new
                    // isFromCache. One without is shown the write alone, and Peerless is sent nothing for the rest.
                    kept++;
                    Check.That(offline.Count == (include ? 2 : 1) && offline[0].Metadata == Pending,
                        $"round {round} offline: the listeners were shown {offline.Count} snapshots, the first {offline[0].Metadata}");
                    frames += new Frames(Changes: 1, Replaced: 1) + (include ? new Frames(Changes: 1, Rewrapped: 6) : default);
                    CheckFrames($"round {round} offline", state, frames);
                    if (include)
                    {
                        FirestoreDocument[] before = Documents(offline[0]);
                        FirestoreDocument[] after = Documents(offline[1]);
                        for (int index = 0; index < after.Length; index++)
                        {
                            Check.That(after[index].Metadata == (index == 1 ? CachePending : Cache) && ReferenceEquals(after[index].Fields, before[index].Fields),
                                $"round {round} offline: {ids[index]} should be the same fields from the cache, b alone pending: {after[index].Metadata}");
                        }
                    }
                }
                else
                {
                    TestRunner.Write($"round {round} offline: the write was accepted before the network went, so nothing was pending when it did");
                }

                // 2. Offline, a is written too. The frame carries a alone. b was written before the network went and
                // is not in it, and must come out from the cache, still pending when it was.
                FirestoreDocument written = Documents(offline[0])[1];
                ranks[0]++;
                other = UpdateRank(At(root, "a"), ranks[0]);
                FirestoreDocument[] both = await pair.Expect($"round {round} offline write", CachePending, paths);
                if (pending)
                {
                    frames += new Frames(Changes: 1, Replaced: 1, Rewrapped: include ? 0 : 5);
                    CheckFrames($"round {round} offline write", state, frames);
                    Check.That(both[1].Metadata == CachePending && ReferenceEquals(both[1].Fields, written.Fields) && !ReferenceEquals(both[1], written),
                        $"round {round} offline write: b should be the document that was written, now from the cache and still pending: {both[1].Metadata}");
                }

                Check.That(both[0].Metadata == CachePending && both.Skip(2).All(document => document.Metadata == Cache),
                    $"round {round} offline write: a should be pending and c to f from the cache: {string.Join(", ", both.Select(d => d.Metadata))}");
            }
            finally
            {
                // Back online whether or not the offline steps passed, so a failure here doesn't fail every later case.
                await EnableNetwork();
            }

            // 3. Back online, both writes are accepted. How many snapshots that takes is the SDK's affair, and the two
            // listeners must have been shown the same ones. Whatever they were, the result Peerless keeps has nothing
            // pending left in it, and no step here needed a full frame.
            await Task.WhenAll(write, other).WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until($"round {round} online", Server, ranks);
            List<FirestoreSnapshot> online = await pair.Drain($"round {round} online", Barrier);
            Check.That(include ? online.Count > 0 && online[^1].Metadata == Server : online.Count == 0,
                $"round {round} online: the listeners were shown {online.Count} snapshots");
            Check.That(state is { FullFrames: 1, PendingDocuments: 0 },
                $"round {round} online: {state.FullFrames} full frames, and the result Peerless keeps has {state.PendingDocuments} pending documents");

            // 4. A change from outside: every document is from the server again and settled, in the listener that
            // was shown none of that as well.
            ranks[2]++;
            await PublishOutside($"{root}/c", (int)ranks[2]);
            await watcher.Until($"round {round} outside", Server, ranks);
            FirestoreDocument[] settled = await pair.Expect($"round {round} outside", Server, paths);
            Check.That(settled.All(document => document.Metadata == Server),
                $"round {round} outside: every document should be settled and from the server: {string.Join(", ", settled.Select(d => d.Metadata))}");
            frames = Count(state);
        }

        await Settle();
        pair.AssertQuiet("end");
        Check.That(kept > 0, $"In none of {rounds} rounds was the write still pending when the network went.");
        Check.That(state.FullFrames == 1, $"{state.FullFrames} full frames");
        // The acknowledgements are what a listener without metadata changes isn't shown and Peerless still has to
        // be sent.
        Check.That(include ? state.NotRaisedFrames == 0 : state.NotRaisedFrames > 0, $"{state.NotRaisedFrames} frames were not raised");
        TestRunner.Write($"CHANGES_ORDER {root}: in {kept} of {rounds} rounds the write was still pending when the network went");
        TestRunner.Write($"CHANGES_FRAMES changes-offline-pending{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // Deletes under a limit: each takes a document out of the result and lets the next in line in, which the SDK
    // does in steps of its own (the device's own delete shows at once, and what takes its place only when the server
    // has said so; a delete from outside goes by way of the cache). Deletes one at a time and several at once, by
    // the device and from outside, down to an empty result and back. How many snapshots each takes is the SDK's
    // affair: the two listeners must have been shown the same ones, and end at what the server has.
    private async Task LimitDeletes(bool include)
    {
        string root = $"changes/{(include ? "deletes-metadata" : "deletes")}";
        string[] ids = ["a", "b", "c", "d", "e", "f", "g", "h"];
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (index + 1) * 10);
        long Rank(string id) => id == "z" ? 5 : (Array.IndexOf(ids, id) + 1) * 10;
        Query top = db.Collection($"{Collection}/{root}").OrderBy("rank", Query.Direction.Descending!).Limit(3);

        using Listeners all = await Start(top, root, include, Paths(root, "h", "g", "f"), 80, 70, 60);
        (Watcher watcher, QueryFrameState state, SnapshotPair pair) = (all.Watcher, all.State, all.Pair);

        async Task Step(string phase, Func<Task> change, params string[] expected)
        {
            await change().WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until(phase, Server, [.. expected.Select(Rank)]);
            List<FirestoreSnapshot> shown = await pair.Drain(phase, Barrier);
            Check.That(shown.Count > 0, $"{phase}: the listeners were shown nothing");
            var last = (FirestoreQuerySnapshot)shown[^1];
            // A listener without metadata changes may have been shown the result while it still came from the cache,
            // and is not told when that changes.
            Check.That(last.Documents.Select(document => document.Path).SequenceEqual(Paths(root, expected))
                && !last.Metadata.HasPendingWrites && (!include || last.Metadata == Server),
                $"{phase}: the listeners were last shown [{string.Join(", ", last.Documents.Select(d => d.Path))}] with {last.Metadata}");
            TestRunner.Write($"{phase}: {shown.Count} snapshots; frames {Count(state)}");
        }

        Task DeleteBoth(string first, string second)
        {
            using WriteBatch batch = db.Batch();
            batch.Delete(At(root, first));
            batch.Delete(At(root, second));
            return batch.Commit().AsTask();
        }

        await Step("device deletes the first", () => At(root, "h").Delete().AsTask(), "g", "f", "e");
        await Step("device deletes the middle", () => At(root, "f").Delete().AsTask(), "g", "e", "d");
        await Step("outside deletes two", () => CommitOutside([($"{root}/g", null), ($"{root}/e", null)]), "d", "c", "b");
        await Step("device deletes two", () => DeleteBoth("d", "c"), "b", "a");
        await Step("outside deletes one of two", () => PublishOutside($"{root}/b", null), "a");
        await Step("device deletes the last", () => At(root, "a").Delete().AsTask());
        await Step("outside creates one", () => PublishOutside($"{root}/z", 5), "z");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(state.ChangesFrames > 0, "No changes-only frame was decoded.");
        TestRunner.Write($"CHANGES_FRAMES changes-limit-deletes{(include ? "-metadata" : "")}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames}");
    }

    // One seeded run of everything at once (see MixedWrites, which plans it): writes by the device and from outside,
    // one document or several, creations, deletes and writes that change nothing, with the network going off and on,
    // against a limited query, so documents enter and leave the result as well. Two pairs of listeners are on the
    // query, one registered with metadata changes and one without, and after every step each pair must have been
    // shown the same snapshots, callback for callback. In the full pass too, where there are no frame states to count
    // anything: a full-frames listener keeps nothing.
    private async Task SeededMixedWrites()
    {
        const string root = "changes/mixed";
        const int seed = 20_261_225;
        const int steps = 60;
        const int limit = 8;
        var plan = new MixedWrites(seed, documents: 16, existing: 12);
        await CommitOutside(plan.Documents.Select(document => ($"{root}/{document.Id}", (int?)document.Rank)));
        long[] Expected() => [.. plan.Documents.Take(limit).Select(document => (long)document.Rank)];
        string[] ExpectedPaths() => Paths(root, [.. plan.Documents.Take(limit).Select(document => document.Id)]);
        Query lowest = db.Collection($"{Collection}/{root}").OrderBy("rank").Limit(limit);
        TestRunner.Write($"MIXED seed={seed} steps={steps} frames={Mode}");

        var watcher = new Watcher("mixed");
        using IDisposable watching = Watch(lowest, watcher);
        await watcher.Until("seeded", Server, Expected());
        QueryFrameState? plain = Mode == QueryFrames.Full ? null : new();
        QueryFrameState? informed = Mode == QueryFrames.Full ? null : new();
        using SnapshotPair without = Compare(lowest, include: false, plain);
        using SnapshotPair with = Compare(lowest, include: true, informed);
        await without.Expect("start", Server, ExpectedPaths());
        await with.Expect("start", Server, ExpectedPaths());

        Task Local(MixedStep step)
        {
            if (step.Writes.Count == 1)
            {
                (string id, int? rank) = step.Writes[0];
                return rank is int value ? SetRank(At(root, id), value) : At(root, id).Delete().AsTask();
            }

            using WriteBatch batch = db.Batch();
            foreach ((string id, int? rank) in step.Writes)
            {
                if (rank is int value)
                {
                    using var fields = new Java.Util.HashMap();
                    fields.Put(new Java.Lang.String("rank"), Java.Lang.Long.ValueOf(value));
                    batch.Set(At(root, id), fields);
                }
                else
                {
                    batch.Delete(At(root, id));
                }
            }

            return batch.Commit().AsTask();
        }

        int shownWithout = 0, shownWith = 0;
        FirestoreSnapshot? lastWithout = null, lastWith = null;
        List<Task> writes = [];
        // Carries a step out. `expected` is what the query shows once the server has everything written so far.
        async Task Carry(string phase, MixedStep step, long[] expected)
        {
            TestRunner.Write($"MIXED {phase}: {step}");
            switch (step.Kind)
            {
                case MixedKind.Outside:
                    await CommitOutside(step.Writes.Select(write => ($"{root}/{write.Id}", write.Rank)));
                    break;
                case MixedKind.Local or MixedKind.LocalEqual:
                    writes.Add(Local(step));
                    break;
                case MixedKind.Offline:
                    await DisableNetwork();
                    break;
                case MixedKind.Online:
                    await EnableNetwork();
                    break;
            }

            // Online, the step is over when the server has accepted every write and the watcher has the server's
            // result (it may have it already: plenty of steps change nothing the query shows). Offline, it is over
            // when the device has made of it what it can.
            if (plan.Online)
            {
                await Task.WhenAll(writes).WaitAsync(TimeSpan.FromSeconds(30));
                writes.Clear();
                await watcher.Reach(phase, Server, expected);
            }

            List<FirestoreSnapshot> first = await without.Drain(phase, Barrier);
            List<FirestoreSnapshot> second = await with.Drain(phase, Barrier);
            shownWithout += first.Count;
            shownWith += second.Count;
            lastWithout = first.LastOrDefault() ?? lastWithout;
            lastWith = second.LastOrDefault() ?? lastWith;
        }

        try
        {
            for (int index = 1; index <= steps; index++)
            {
                MixedStep step = plan.Next();
                await Carry($"step {index}", step, Expected());
            }
        }
        finally
        {
            // Back online whether or not the run passed, so a failure here doesn't fail every later case.
            if (!plan.Online)
                await EnableNetwork();
        }

        if (plan.Finish() is { } finish)
            await Carry("last step", finish, Expected());

        // A last write from outside that both listeners are certainly shown: the lowest document goes lower still.
        (string lowestId, _) = plan.Documents[0];
        long[] ranks = [0, .. Expected().Skip(1)];
        await Carry("closing write", new MixedStep(MixedKind.Outside, [(lowestId, 0)]), ranks);
        string[] paths = [.. ExpectedPaths().Skip(1).Prepend($"{Collection}/{root}/{lowestId}")];
        foreach ((string name, FirestoreSnapshot? last) in new[] { ("without", lastWithout), ("with", lastWith) })
        {
            var result = (FirestoreQuerySnapshot)(last ?? throw new TestFailure($"The listeners {name} metadata changes were shown nothing."));
            Check.That(result.Documents.Select(document => document.Path).SequenceEqual(paths) && Watcher.Ranks(result).SequenceEqual(ranks)
                && !result.Metadata.HasPendingWrites,
                $"The listeners {name} metadata changes were last shown [{string.Join(", ", result.Documents.Select(d => $"{d.Path}={d.Fields["rank"]}"))}] with {result.Metadata}");
        }

        without.AssertQuiet("end");
        with.AssertQuiet("end");
        TestRunner.Write($"MIXED shown: {shownWithout} snapshots without metadata changes, {shownWith} with");
        // The run must have had in it what it is for: snapshots that only a listener with metadata changes is shown,
        // of which Peerless applied some without raising them, and changes-only frames for both.
        Check.That(shownWith > shownWithout, $"The listeners with metadata changes were shown {shownWith} snapshots and those without {shownWithout}.");
        if (plain is null || informed is null)
            return;

        TestRunner.Write($"MIXED frames without metadata changes: {Count(plain)}");
        TestRunner.Write($"MIXED frames with metadata changes: {Count(informed)}");
        Check.That(plain.NotRaisedFrames > 0 && informed.NotRaisedFrames == 0,
            $"{plain.NotRaisedFrames} frames were not raised without metadata changes, and {informed.NotRaisedFrames} with");
        Check.That(plain.ChangesFrames > 0 && informed.ChangesFrames > 0,
            $"{plain.ChangesFrames} changes-only frames without metadata changes, and {informed.ChangesFrames} with");
        // With the back-off, full frames after the first, or the run never reached it. This seed's plan has steps that
        // change more than half of the result at once; another seed's may have none, so change this with the seed.
        Check.That(!BacksOff || (plain.FullFrames > 1 && informed.FullFrames > 1),
            $"The run never backed off: {plain.FullFrames} full frames without metadata changes, and {informed.FullFrames} with");
        TestRunner.Write($"CHANGES_FRAMES changes-mixed-writes={plain.ChangesFrames + informed.ChangesFrames} full={plain.FullFrames + informed.FullFrames} not-raised={plain.NotRaisedFrames}");
    }

    // What every case here has on its one query: a watcher, which shows when each step has reached the device, and
    // the binding and Peerless side by side with Peerless's frame state. The watcher has the server's result before
    // the other two register, so both start from that one view whichever registers first.
    private sealed record Listeners(Watcher Watcher, IDisposable Watching, QueryFrameState State, SnapshotPair Pair, FirestoreDocument[] First)
        : IDisposable
    {
        public void Dispose()
        {
            try { Pair.Dispose(); }
            finally { Watching.Dispose(); }
        }
    }

    private async Task<Listeners> Start(Query target, string name, bool include, string[] paths, params long[] ranks)
    {
        var watcher = new Watcher(name);
        IDisposable watching = Watch(target, watcher);
        SnapshotPair? pair = null;
        try
        {
            await watcher.Until("seeded", Server, ranks);
            var state = new QueryFrameState();
            pair = Compare(target, include, state);
            FirestoreDocument[] first = await pair.Expect("start", Server, paths);
            CheckFrames("start", state, new Frames(Full: 1));
            return new(watcher, watching, state, pair, first);
        }
        catch
        {
            try { pair?.Dispose(); }
            finally { watching.Dispose(); }
            throw;
        }
    }

    // The binding first, then Peerless with the pass's frames and the caller's state (none over full frames, which
    // refuse one), back to back on one query.
    private static SnapshotPair Compare(Query target, bool include, QueryFrameState? state)
    {
        var pair = new SnapshotPair(View.Ordered, TestRunner.Write);
        try
        {
            var listener = new Observer(pair);
            var native = include ? target.AddSnapshotListener(MetadataChanges.Include!, listener) : target.AddSnapshotListener(listener);
            pair.Remove = native.Remove;
            pair.Peerless = PeerlessListener.Listen(target, pair.Receive, pair.Fail, FrameDelivery.DirectBuffer, observer: null,
                includeMetadataChanges: include, frames: Mode, state: state);
            return pair;
        }
        catch
        {
            pair.Dispose();
            throw;
        }
    }

    // Always full frames, whatever the pass: the watcher only says what state the device has reached.
    private static IDisposable Watch(Query target, Watcher watcher) =>
        PeerlessListener.Listen(target, watcher.Receive, watcher.Fail, FrameDelivery.DirectBuffer, observer: null,
            includeMetadataChanges: true, frames: QueryFrames.Full);

    private string[] Paths(string root, params string[] ids) => [.. ids.Select(id => $"{Collection}/{root}/{id}")];

    private DocumentReference At(string root, string id) => db.Document($"{Collection}/{root}/{id}");

    private static Task UpdateRank(DocumentReference document, long rank) =>
        document.Update("rank", Java.Lang.Long.ValueOf(rank)).AsTask();

    private static Task SetRank(DocumentReference document, long rank)
    {
        using var fields = new Java.Util.HashMap();
        fields.Put(new Java.Lang.String("rank"), Java.Lang.Long.ValueOf(rank));
        return document.Set(fields).AsTask();
    }

    // Lets every snapshot Firestore has already raised reach its listener. The call goes through Firestore's own
    // queue, behind whatever is raising snapshots there, and completes on the main thread, behind the callbacks that
    // were posted to it. Only for when nothing is waiting to be written.
    private Task Settle() => db.WaitForPendingWrites().AsTask().WaitAsync(TimeSpan.FromSeconds(15));

    // The same, for when writes are waiting or the network is off, which Settle would wait out: a read from the
    // cache takes the same way through Firestore's queue and the main thread, and waits for nothing else.
    private Task Barrier() =>
        db.Collection($"{Collection}/changes/barrier").Limit(1).Get(Source.Cache!).AsTask().WaitAsync(TimeSpan.FromSeconds(15));

    // What a listener's frame state has counted so far.
    private readonly record struct Frames(
        long Full = 0, long Changes = 0, long Added = 0, long Removed = 0, long Moved = 0, long Replaced = 0, long Rewrapped = 0,
        long NotRaised = 0)
    {
        public static Frames operator +(Frames left, Frames right) => new(
            left.Full + right.Full, left.Changes + right.Changes, left.Added + right.Added, left.Removed + right.Removed,
            left.Moved + right.Moved, left.Replaced + right.Replaced, left.Rewrapped + right.Rewrapped,
            left.NotRaised + right.NotRaised);
    }

    private static Frames Count(QueryFrameState state) => new(
        state.FullFrames, state.ChangesFrames, state.Added, state.Removed, state.Moved, state.Replaced, state.Rewrapped,
        state.NotRaisedFrames);

    /// <summary>
    /// The document Peerless keeps after a write whose frame, the last in <paramref name="frames"/>, was not raised, or
    /// null when the frame of the write's acknowledgement has replaced it already: nothing says how soon that comes.
    /// </summary>
    private async Task<FirestoreDocument?> KeptUnseen(string phase, QueryFrameState state, int index, Frames frames)
    {
        FirestoreDocument kept = state.Documents![index];
        await Barrier();
        if (state.NotRaisedFrames == frames.NotRaised)
            return kept;
        TestRunner.Write($"{phase}: the write was acknowledged before what Peerless keeps of it could be read");
        return null;
    }

    private static void CheckFrames(string phase, QueryFrameState state, long full, long changes, long replaced, long rewrapped, long notRaised = 0) =>
        CheckFrames(phase, state, new Frames(full, changes, Replaced: replaced, Rewrapped: rewrapped, NotRaised: notRaised));

    private static void CheckFrames(string phase, QueryFrameState state, Frames expected)
    {
        Frames actual = Count(state);
        Check.That(actual == expected, $"{phase}: the frame state counted {actual}, expected {expected}");
    }

    /// <summary>A listener's snapshots in order, for waiting until the device has reached a state.</summary>
    private sealed class Watcher(string name)
    {
        private readonly Channel<FirestoreQuerySnapshot> events = Channel.CreateUnbounded<FirestoreQuerySnapshot>();
        private FirestoreQuerySnapshot? last;

        public void Receive(FirestoreQuerySnapshot snapshot) => events.Writer.TryWrite(snapshot);
        public void Fail(Exception error) => events.Writer.TryComplete(error);

        /// <summary>
        /// Reads and logs the snapshots delivered so far that nobody waited for, which say how the SDK got through
        /// a step.
        /// </summary>
        public List<FirestoreQuerySnapshot> Read(string phase)
        {
            List<FirestoreQuerySnapshot> read = [];
            while (events.Reader.TryRead(out FirestoreQuerySnapshot? snapshot))
            {
                TestRunner.Write($"{phase} watcher {name}: {Describe(snapshot)}");
                read.Add(last = snapshot);
            }

            if (events.Reader.Completion.IsFaulted)
                throw new InvalidOperationException($"{phase}: watcher {name} failed", events.Reader.Completion.Exception);
            return read;
        }

        /// <summary>
        /// As <see cref="Until"/>, but the last snapshot delivered will do: for a step that may have changed nothing
        /// the query shows, after which no snapshot comes.
        /// </summary>
        public async Task Reach(string phase, FirestoreSnapshotMetadata metadata, params long[] ranks)
        {
            Read(phase);
            if (last is null || last.Metadata != metadata || !Ranks(last).SequenceEqual(ranks))
                await Until(phase, metadata, ranks);
        }

        /// <summary>
        /// Reads on until a snapshot has exactly this metadata and these ranks, in order. Returns every snapshot it
        /// read, that one last: how the SDK got there.
        /// </summary>
        public async Task<List<FirestoreQuerySnapshot>> Until(string phase, FirestoreSnapshotMetadata metadata, params long[] ranks)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            List<FirestoreQuerySnapshot> read = [];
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
                        $"{phase}: watcher {name} waiting for {metadata} [{string.Join(", ", ranks)}], last saw {(last is null ? "nothing" : Describe(last))}", error);
                }

                read.Add(last = snapshot);
                TestRunner.Write($"{phase} watcher {name}: {Describe(snapshot)}");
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
