using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Channels;
using AdamE.Firestore.Peerless.iOS;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using CoreFoundation;
using Firebase.CloudFirestore;
using Firebase.Core;
using FirebaseFirestore = Firebase.CloudFirestore.Firestore;

namespace AdamE.Firestore.Peerless.Tests.iOS;

// Changes-only frames (see docs/wire-format.md, version 1.1) against the binding on a simulator. The compatibility
// cases run in three passes (FramesPass), and after them the cases below, which are about what changes-only frames
// have to get right: every one of them listens beside an ordinary binding listener registered the same way, and the
// two must be called the same number of times, with the same documents and the same metadata each time. They ask
// PeerlessListener.ResolveQueryFrames what an app would get in this pass, so the same steps run over changes-only
// frames with the back-off, over full frames, and over changes-only frames without it. Where a listener is in a
// changes mode the cases also say which frames each step is made of.
internal sealed partial class MetadataTests
{
    // These two never listen to a query, so they have no changes-only frames to show.
    private static readonly string[] WithoutQueryListener = ["metadata-mismatch-diagnostics", "batch-rejection-filter"];

    private static readonly FirestoreSnapshotMetadata Server = new(false, false);
    private static readonly FirestoreSnapshotMetadata Cache = new(true, false);
    private static readonly FirestoreSnapshotMetadata Pending = new(false, true);
    private static readonly FirestoreSnapshotMetadata CachePending = new(true, true);

    // The cases of one launch. The first is named after the pass and checks that it was applied, in both launches. A
    // pass that went green without the frames it is about would have proved nothing about them, so the frames are
    // counted: in the default pass and the changes-always pass each of the shared cases that listens to a query must
    // have decoded a changes-only frame, and the launch as a whole must have decoded one the app wasn't shown; in the
    // full pass none may be decoded. The cases added below check their own frame counts; the callback-queue cases among
    // them require that no changes-only frame is sent where the queue rules it out.
    //
    // The counts are the whole process's, so what they show depends on who listened. In metadata-reconnect,
    // snapshot-semantics and offline-restart every query listener that gets such frames is checked against the binding
    // beside it (metadata-reconnect's warm listener, which is checked against nothing, asks for full frames, as every
    // watcher below does). terminal-recovery has no binding listener: there the count shows only that denial, recovery
    // and replacement work over changes-only frames, each snapshot checked against what the case wrote.
    private static IReadOnlyList<TestCase> InPass(TestCase[] cases, Lazy<MetadataTests> tests, bool restart, FramesPass pass)
    {
        bool full = pass == FramesPass.Full;
        long before = QueryFrameState.TotalChangesFrames;
        long notRaisedBefore = QueryFrameState.TotalNotRaisedFrames;
        TestCase applied = new($"pass-{pass switch
        {
            FramesPass.Full => "full",
            FramesPass.ChangesAlways => "changes-always",
            _ => "default",
        }}", () =>
        {
            bool switched = AppContext.TryGetSwitch(PeerlessSwitches.FullQueryFramesName, out bool enabled) && enabled;
            Check.That(switched == full, $"The full frames switch is {(switched ? "set" : "not set")} in the {pass} pass.");
            Check.That(PeerlessListener.QueryFramesOverride == (pass == FramesPass.ChangesAlways ? QueryFrames.ChangesAlways : null),
                $"The test override is {PeerlessListener.QueryFramesOverride?.ToString() ?? "not set"} in the {pass} pass.");
            QueryFrames frames = PeerlessListener.ResolveQueryFrames(tests.Value.query), expected = tests.Value.Expected(mainQueue: true);
            Check.That(frames == expected, $"A public query listener would get {frames} in the {pass} pass, not {expected}.");
            return Task.CompletedTask;
        });
        List<TestCase> all = [applied, .. cases.Select(test => WithoutQueryListener.Contains(test.Name) ? test : test with
        {
            Run = async () =>
            {
                long start = QueryFrameState.TotalChangesFrames;
                long notRaisedAtStart = QueryFrameState.TotalNotRaisedFrames;
                await test.Run();
                long frames = QueryFrameState.TotalChangesFrames - start;
                TestRunner.Write($"CHANGES_FRAMES {test.Name}={frames} not-raised={QueryFrameState.TotalNotRaisedFrames - notRaisedAtStart}");
                if (full)
                    Check.That(frames == 0, $"{frames} changes-only frames were decoded with the full frames switch set.");
                else
                    Check.That(frames > 0, "No changes-only frame was decoded, so this case did not test them.");
            },
        })];
        if (!restart)
        {
            MetadataTests Tests() => tests.Value;
            all.Add(new("changes-exclude-retention", () => Tests().Retention(), TimeoutSeconds: 90));
            all.Add(new("changes-ordered-limit", () => Tests().OrderedLimit(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-ordered-limit-metadata", () => Tests().OrderedLimit(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-write-then-outside", () => Tests().WriteThenOutside(), TimeoutSeconds: 90));
            all.Add(new("changes-local-write", () => Tests().LocalWrite(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-local-write-metadata", () => Tests().LocalWrite(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-equal-writes", () => Tests().EqualWrites(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-equal-writes-metadata", () => Tests().EqualWrites(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-server-timestamp", () => Tests().ServerTimestamps(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-server-timestamp-metadata", () => Tests().ServerTimestamps(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-batch-write", () => Tests().BatchWrite(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-batch-write-metadata", () => Tests().BatchWrite(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-network-pending", () => Tests().NetworkPending(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-network-pending-metadata", () => Tests().NetworkPending(include: true), TimeoutSeconds: 90));
            all.Add(new("changes-limit-deletes", () => Tests().LimitDeletes(include: false), TimeoutSeconds: 90));
            all.Add(new("changes-limit-deletes-metadata", () => Tests().LimitDeletes(include: true), TimeoutSeconds: 90));
            // iOS only: Firestore's callback queue is the app's to choose. An app's listener on a queue of its own
            // gets full frames, and the shim sends a changes-only frame only from the main thread whatever it was
            // asked for (the Android shim always delivers on the main looper).
            all.Add(new("changes-queue-main-target", () => Tests().MainTargetQueue(), TimeoutSeconds: 90));
            all.Add(new("changes-queue-serial", () => Tests().OffMainQueue(concurrent: false), TimeoutSeconds: 90));
            all.Add(new("changes-queue-concurrent", () => Tests().OffMainQueue(concurrent: true), TimeoutSeconds: 90));
            all.Add(new("changes-queue-public", () => Tests().PublicOnQueue(), TimeoutSeconds: 90));
            all.Add(new("changes-mixed-writes", () => Tests().SeededMixedWrites(), TimeoutSeconds: 240));
            all.Add(new("changes-random", () => Tests().RandomWrites(), TimeoutSeconds: 240));
        }

        all.Add(full
            ? new("full-frames-only", () =>
            {
                long frames = QueryFrameState.TotalChangesFrames - before;
                TestRunner.Write($"CHANGES_FRAMES total={frames}");
                Check.That(frames == 0, $"{frames} changes-only frames were decoded with the full frames switch set.");
                return Task.CompletedTask;
            })
            : new("changes-frames-used", () =>
            {
                long frames = QueryFrameState.TotalChangesFrames - before;
                long notRaised = QueryFrameState.TotalNotRaisedFrames - notRaisedBefore;
                TestRunner.Write($"CHANGES_FRAMES total={frames} not-raised={notRaised}");
                Check.That(frames > 0, "The compatibility cases decoded no changes-only frame.");
                // The restart launch has one case, whose listeners all include metadata changes: they are shown
                // every snapshot.
                Check.That(restart || notRaised > 0,
                    "No changes-only frame was applied without being raised, so no case saw a snapshot the app isn't shown.");
                return Task.CompletedTask;
            }));
        return all;
    }

    // A listener that leaves metadata changes out isn't called when a document's pending state or the result's source
    // is all that changed, and the documents it keeps from one changes-only frame to the next must not go stale for
    // it. The binding listens beside it and every snapshot must be equal, each document's metadata included. A third
    // listener, which does include metadata changes, shows when each step has reached the device, including the steps
    // that must reach neither of the other two.
    private async Task Retention()
    {
        const string root = "changes/retention";
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        // 1. The result is cached, then the device goes offline. The watcher stays for the whole case, which also
        // keeps the query's documents in the cache.
        var watcher = new Watcher("retention");
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        Compared? started = null;
        FirestoreDocument[] offline;
        await DisableNetwork();
        try
        {
            await watcher.Until("offline", Cache, 10, 20, 30);

            // 2. Both listeners start from the cache: Peerless's base is a full frame whose documents are all from
            // cache.
            started = Compare(ordered, include: false, watcher);
            offline = await started.Pair.Expect("offline start", Cache, paths);
            started.Count("offline start", new Frames(Full: 1));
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

        // The result now comes from the server, which neither listener is called for. The shim sends nothing for it:
        // no document was replaced, and the next frame's metadata brings the new source.
        using Compared compared = started;
        SnapshotPair pair = compared.Pair;
        await watcher.Until("online", Server, 10, 20, 30);
        await Settle();
        pair.AssertQuiet("online");
        compared.Count("online", new Frames(Silent: 1));

        // 4. The first changes-only frame carries b alone, now with a field of every kind, so a carried document
        // of more than one small value is compared with the binding's. a and c are the base's documents, now from
        // the server: new documents around the fields the base already had.
        await PublishOutside($"{root}/b", 21, rich: true);
        await watcher.Until("outside b", Server, 10, 21, 30);
        FirestoreDocument[] first = await pair.Expect("outside b", Server, paths);
        compared.Count("outside b", new Frames(Changes: 1, Replaced: 1, Rewrapped: 2));
        Check.That(first[1].Fields.Count == 10 && first[1].Fields["vector"].Kind == FirestoreValueKind.Unsupported,
            $"outside b: b should have arrived with every kind of field: {first[1]}");
        if (compared.Tracks)
        {
            foreach (int kept in (int[])[0, 2])
            {
                Check.That(!ReferenceEquals(first[kept], offline[kept]) && ReferenceEquals(first[kept].Fields, offline[kept].Fields),
                    $"outside b: document {kept} should be a new document around the base's fields");
            }
        }

        // 5. Nothing is left to rewrap: c is the very object the last snapshot had, and so is b.
        await PublishOutside($"{root}/a", 11);
        await watcher.Until("outside a", Server, 11, 21, 30);
        FirestoreDocument[] second = await pair.Expect("outside a", Server, paths);
        compared.Count("outside a", new Frames(Changes: 1, Replaced: 1));
        Check.That(!compared.Tracks || (ReferenceEquals(second[1], first[1]) && ReferenceEquals(second[2], first[2])),
            "outside a: b and c should be the previous snapshot's documents");

        // 6. A write from this device shows at once with pending writes: a changes-only frame that carries c, pending,
        // in a snapshot that has pending writes. a and b are still the documents they were.
        Task write = Update(db, paths[2], 31);
        await watcher.Until("local write", Pending, 11, 21, 31);
        FirestoreDocument[] local = await pair.Expect("local write", Pending, paths);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Server && local[2].Metadata == Pending,
            $"local write: only c should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");
        Check.That(!compared.Tracks || (ReferenceEquals(local[0], second[0]) && ReferenceEquals(local[1], second[1])),
            "local write: a and b should be the previous snapshot's documents");

        // 7. The server accepting the write changes only c's pending state, which neither listener is called for.
        // Peerless is sent it all the same, as a frame that is applied and not raised. (Counted only now: nothing
        // says how soon after the write its acknowledgement arrives.)
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("acknowledged", Server, 11, 21, 31);
        await Settle();
        pair.AssertQuiet("acknowledged");
        compared.Count("acknowledged", new Frames(Changes: 2, Replaced: 2, NotRaised: 1));

        // 8. So the next snapshot is a changes-only frame too, and in it c is settled: the document the frame that
        // wasn't raised brought, not the pending one the app was shown.
        await PublishOutside($"{root}/a", 12);
        await watcher.Until("outside a again", Server, 12, 21, 31);
        FirestoreDocument[] settled = await pair.Expect("outside a again", Server, paths);
        compared.Count("outside a again", new Frames(Changes: 1, Replaced: 1));
        Check.That(settled[2].Metadata == Server && settled[2].Fields["rank"].AsInteger() == 31,
            $"outside a again: c should be settled at 31: {settled[2]}");
        Check.That(!compared.Tracks || (!ReferenceEquals(settled[2], local[2]) && ReferenceEquals(settled[1], local[1])),
            "outside a again: c should be a new document and b the previous snapshot's");

        // 9. b is back to its rank alone, so the document carried replaces one with more fields.
        await PublishOutside($"{root}/b", 22);
        await watcher.Until("outside b again", Server, 12, 22, 31);
        FirestoreDocument[] last = await pair.Expect("outside b again", Server, paths);
        compared.Count("outside b again", new Frames(Changes: 1, Replaced: 1));
        Check.That(!compared.Tracks || (ReferenceEquals(last[0], settled[0]) && ReferenceEquals(last[2], settled[2])),
            "outside b again: a and c should be the previous snapshot's documents");
        Check.That(settled[1].Fields.Count == 10 && last[1].Fields.Count == 1,
            $"outside b again: b should have gone from every kind of field to its rank alone: {last[1]}");

        await Settle();
        pair.AssertQuiet("end");
        Check.That(compared.State is null or { Applied: 7 }, $"Peerless decoded {compared.State?.Applied} frames, expected 7");
        compared.Log("changes-exclude-retention");
    }

    private Task OrderedLimit(bool include) =>
        OrderedLimit($"changes-ordered-limit{(include ? "-metadata" : "")}", db, $"changes/{(include ? "limit-metadata" : "limit")}", include);

    // The changes a result of fixed size goes through: a document coming in as another drops out, one changing
    // place, one changing where it is, and one deleted with the next in line taking its place. Every one of them is
    // a changes-only frame, and a document no step touched is never decoded again. `store` is the instance the three
    // listeners are on, `root` the case's own collection, and `calls` records the two compared listeners' callbacks
    // for a case that has something to say about them.
    private async Task OrderedLimit(string name, FirebaseFirestore store, string root, bool include, Calls? calls = null,
        bool mainQueue = true)
    {
        string[] ids = ["a", "b", "c", "d", "e", "f"];
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (index + 1) * 10);
        Query top = store.GetCollection($"{Collection}/{root}").OrderedBy("rank", descending: true).LimitedTo(3);

        // The watcher has the server's result before the two listeners register, so both start from that one view
        // whichever registers first.
        var watcher = new Watcher(root);
        using IDisposable watching = Watch(top, watcher);
        await watcher.Until("seeded", Server, 60, 50, 40);
        using Compared compared = Compare(top, include, watcher, calls, mainQueue);
        SnapshotPair pair = compared.Pair;
        FirestoreDocument[] previous = await pair.Expect("start", Server, Paths(root, "f", "e", "d"));
        compared.Count("start", new Frames(Full: 1));

        // `step` is what the step's one changes-only frame should add to the counters, and `kept` the documents it
        // leaves alone. `throughCache` is for a step where the SDK first reports the unchanged result as from cache.
        // A listener that includes metadata changes is called for that: one more frame, with no changes, that turns
        // all three documents into from-cache ones, before the frame that turns the kept ones back. One that doesn't
        // is sent nothing for it, and its kept documents stay the objects they were.
        async Task Step(string phase, string id, int? rank, string[] expected, string[] kept, Frames step,
            bool throughCache = false, bool rich = false)
        {
            bool rewrapped = throughCache && include;
            await PublishOutside($"{root}/{id}", rank, rich);
            FirestoreDocument[] next = await pair.Expect(phase, Server, Paths(root, expected));
            watcher.Log(phase);
            compared.Count(phase, step + new Frames(Changes: rewrapped ? 2 : 1, Rewrapped: rewrapped ? 3 + kept.Length : 0,
                Silent: throughCache && !include ? 1 : 0));
            foreach (string path in compared.Tracks ? Paths(root, kept) : [])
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

        await Settle(store);
        pair.AssertQuiet("end");
        compared.Log(name);
    }

    // After the server accepts a write from this device, the SDK keeps showing the document as pending until the
    // write also comes back through the listen stream. The retention case waits for that before its next outside
    // update; an app's next update waits for nothing. Here an outside update is committed as soon as the write is
    // accepted, several times over, so the SDK may deliver it after the write comes back, with it, or before it.
    // Whichever happens is logged, the binding must agree with every snapshot, and the frames must be what the rule
    // gives for that order: the write coming back is a frame of its own that isn't raised, unless the outside update
    // arrives in the same snapshot. c and d never change; with them a snapshot that replaces both a and b is still
    // less than what makes the shim back off, so the frames are the same with the back-off as without.
    private async Task WriteThenOutside()
    {
        const string root = "changes/echo";
        const int rounds = 5;
        string[] paths = Paths(root, "a", "b", "c", "d");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 100);
        await PublishOutside($"{root}/c", 200);
        await PublishOutside($"{root}/d", 300);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        var watcher = new Watcher("echo");
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 100, 200, 300);
        using Compared compared = Compare(ordered, include: false, watcher);
        SnapshotPair pair = compared.Pair;
        await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));

        int echoFirst = 0, together = 0, updateFirst = 0;
        long a = 10;
        for (int round = 1; round <= rounds; round++)
        {
            long before = a;
            long b = 100 + round;

            // The write shows at once, pending: a changes-only frame.
            Task write = Update(db, paths[1], b);
            await watcher.Until($"round {round} local write", Pending, a, b, 200, 300);
            await pair.Expect($"round {round} local write", Pending, paths);

            // The outside update follows the write's acceptance with no wait for the watcher in between.
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await PublishOutside($"{root}/a", (int)++a);
            var raced = (FirestoreQuerySnapshot)await pair.Next($"round {round} outside");
            List<FirestoreQuerySnapshot> seen = await watcher.Until($"round {round} outside", Server, a, b, 200, 300);

            // What the SDK raised first says which order it was. The two listeners leave metadata changes out, so
            // they got one snapshot either way: the first that shows the outside update.
            FirestoreQuerySnapshot first = seen[0];
            bool updated = Watcher.Ranks(first).SequenceEqual([a, b, 200, 300]);
            bool late = updated && first.Metadata == Pending;
            bool both = updated && first.Metadata == Server && seen.Count == 1;
            if (late)
                updateFirst++;
            else if (both)
                together++;
            else if (first.Metadata == Server && Watcher.Ranks(first).SequenceEqual([before, b, 200, 300]) && seen.Count == 2)
                echoFirst++;
            else
                throw new TestFailure($"round {round}: the SDK went through {seen.Count} snapshots in an order this case does not know (see the watcher lines above)");
            Check.That(raced.Metadata == (late ? Pending : Server) && Watcher.Ranks(raced).SequenceEqual([a, b, 200, 300]),
                $"round {round} outside: the listeners got {raced.Metadata} [{string.Join(", ", Watcher.Ranks(raced))}]");
            await Settle();
            pair.AssertQuiet($"round {round} outside");
            // The write, then either one frame that replaces both documents, or two that replace one each, of which
            // the write coming back is the one that isn't raised.
            compared.Count($"round {round} outside", new Frames(Changes: 1, Replaced: 1)
                + (both ? new Frames(Changes: 1, Replaced: 2) : new Frames(Changes: 2, Replaced: 2, NotRaised: 1)));

            // With everything settled, one more outside update, as a changes-only frame that keeps b. If the last
            // snapshot the listeners were shown still had the write pending (the outside update overtook it), b is
            // now the settled document the frame that wasn't raised brought; if not, it is the one they were shown.
            await PublishOutside($"{root}/a", (int)++a);
            await watcher.Until($"round {round} settled", Server, a, b, 200, 300);
            FirestoreDocument[] settled = await pair.Expect($"round {round} settled", Server, paths);
            compared.Count($"round {round} settled", new Frames(Changes: 1, Replaced: 1));
            Check.That(settled[1].Metadata == Server, $"round {round} settled: b should be settled: {settled[1]}");
            Check.That(!compared.Tracks || ReferenceEquals(settled[1], raced.Documents[1]) != late,
                $"round {round} settled: b should be {(late ? "a new, settled document" : "the previous snapshot's document")}: {settled[1]}");
        }

        await Settle();
        pair.AssertQuiet("end");
        TestRunner.Write($"CHANGES_ORDER changes-write-then-outside: of {rounds} outside updates committed right after an accepted "
            + $"write, {echoFirst} arrived after the write came back, {together} with it, {updateFirst} before it");
        compared.Log("changes-write-then-outside");
    }

    // A write from this device and its acknowledgement, to a listener that asked for metadata changes and to one that
    // didn't. The write changes data, so both are called for it. The acknowledgement changes only the document's
    // pending state: the one is called and the other isn't, and for the other the shim sends a frame that is applied
    // and not raised, so the next snapshot it is shown has the document settled. Once the write changes the
    // document's value where it is and once it moves it to the front.
    private async Task LocalWrite(bool include)
    {
        string name = $"changes-local-write{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "write-metadata" : "write")}";
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        using Compared compared = Compare(ordered, include, watcher);
        SnapshotPair pair = compared.Pair;
        FirestoreDocument[] start = await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));

        // The acknowledgement of a write, which only the listener that asked for metadata changes is called for.
        // `step` is what the write's own frame counted.
        async Task Acknowledged(string phase, Task write, Frames step, long[] ranks, string[] order)
        {
            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until(phase, Server, ranks);
            if (include)
                await pair.Expect(phase, Server, order);
            await Settle();
            pair.AssertQuiet(phase);
            compared.Count(phase, step + new Frames(Changes: 1, Replaced: 1, NotRaised: include ? 0 : 1));
        }

        // 1. b changes where it is.
        Task write = Update(db, paths[1], 21);
        await watcher.Until("local write", Pending, 10, 21, 30);
        FirestoreDocument[] local = await pair.Expect("local write", Pending, paths);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Pending && local[2].Metadata == Server,
            $"local write: only b should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");
        Check.That(!compared.Tracks || (ReferenceEquals(local[0], start[0]) && ReferenceEquals(local[2], start[2])),
            "local write: a and c should be the first snapshot's documents");
        await Acknowledged("acknowledged", write, new Frames(Changes: 1, Replaced: 1), [10, 21, 30], paths);

        // 2. An update from outside: b is settled now, in a document the app that asked for no metadata changes was
        // never called with.
        await PublishOutside($"{root}/a", 11);
        await watcher.Until("outside a", Server, 11, 21, 30);
        FirestoreDocument[] outside = await pair.Expect("outside a", Server, paths);
        compared.Count("outside a", new Frames(Changes: 1, Replaced: 1));
        Check.That(outside[1].Metadata == Server && outside[1].Fields["rank"].AsInteger() == 21,
            $"outside a: b should be settled at 21: {outside[1]} {outside[1].Metadata}");
        Check.That(!compared.Tracks || (!ReferenceEquals(outside[1], local[1]) && ReferenceEquals(outside[2], start[2])),
            "outside a: b should be a new document and c the first snapshot's");

        // 3. c moves to the front, and is acknowledged there.
        string[] moved = [paths[2], paths[0], paths[1]];
        write = Update(db, paths[2], 5);
        await watcher.Until("local move", Pending, 5, 11, 21);
        FirestoreDocument[] front = await pair.Expect("local move", Pending, moved);
        Check.That(front[0].Metadata == Pending && front[1].Metadata == Server && front[2].Metadata == Server,
            $"local move: only c should have pending writes: {string.Join(", ", front.Select(d => d.Metadata))}");
        await Acknowledged("move acknowledged", write, new Frames(Changes: 1, Moved: 1), [5, 11, 21], moved);

        // 4. And once more from outside.
        await PublishOutside($"{root}/b", 22);
        await watcher.Until("outside b", Server, 5, 11, 22);
        FirestoreDocument[] last = await pair.Expect("outside b", Server, moved);
        compared.Count("outside b", new Frames(Changes: 1, Replaced: 1));
        Check.That(last.All(d => d.Metadata == Server), $"outside b: {string.Join(", ", last.Select(d => d.Metadata))}");

        await Settle();
        pair.AssertQuiet("end");
        compared.Log(name);
    }

    // Writes from this device that change no data by the SDK's comparison, which on iOS compares numbers by value:
    // the integer 1 written as the double 1.0, 0.0 as -0.0, and one NaN as another. To the SDK only the document's
    // pending state changes, so a listener that left metadata changes out is called neither for the write nor for its
    // acknowledgement. The document it is shown afterwards must still hold what was written: the shim sends each such
    // snapshot as a frame that is applied and not raised. An update from outside then raises a snapshot, which must
    // equal the binding's, value for value.
    private async Task EqualWrites(bool include)
    {
        string name = $"changes-equal-writes{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "equal-metadata" : "equal")}";
        string[] paths = Paths(root, "a", "b", "c", "d");
        double otherNaN = BitConverter.Int64BitsToDouble(0x7FF8_0000_0000_0001);
        await Seed(root, ("a", 10, NSNumber.FromInt64(1)), ("b", 20, NSNumber.FromDouble(0.0)),
            ("c", 30, NSNumber.FromDouble(double.NaN)), ("d", 40, null));
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30, 40);
        using Compared compared = Compare(ordered, include, watcher);
        SnapshotPair pair = compared.Pair;
        FirestoreDocument[] start = await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));
        static bool IsDouble(FirestoreValue value, Func<double, bool> holds) =>
            value.Kind == FirestoreValueKind.Double && holds(value.AsDouble());
        static bool IsOne(FirestoreValue value) => IsDouble(value, number => number == 1.0);
        static bool IsMinusZero(FirestoreValue value) =>
            IsDouble(value, number => BitConverter.DoubleToInt64Bits(number) == BitConverter.DoubleToInt64Bits(-0.0));
        static bool IsNaN(FirestoreValue value) => IsDouble(value, double.IsNaN);
        Check.That(start[0].Fields["n"].Kind == FirestoreValueKind.Integer && IsDouble(start[1].Fields["n"], number =>
                BitConverter.DoubleToInt64Bits(number) == 0) && IsNaN(start[2].Fields["n"]),
            $"start: the documents were seeded with {start[0].Fields["n"]}, {start[1].Fields["n"]} and {start[2].Fields["n"]}");

        // 1. The same change from outside. Nothing is pending, so to the SDK nothing happened at all: no listener is
        // called, and it keeps the document it had. The update to d that follows is the only thing either listener
        // is told, and both show whatever the SDK holds for a.
        await CommitOutside(root, ["a"], "n", """{"doubleValue":1.0}""");
        await PublishOutside($"{root}/d", 41);
        await watcher.Until("equal from outside", Server, 10, 20, 30, 41);
        FirestoreDocument[] outside = await pair.Expect("equal from outside", Server, paths);
        compared.Count("equal from outside", new Frames(Changes: 1, Replaced: 1));
        TestRunner.Write($"equal from outside: the SDK shows a's n as {outside[0].Fields["n"]}");
        Check.That(outside[3].Fields["rank"].AsInteger() == 41, $"equal from outside: d should be at 41: {outside[3]}");

        // 2. Each write, and its acknowledgement. The watcher, which is called for everything, says when each has
        // reached the device and what the SDK then holds.
        async Task Equal(string phase, int index, NSNumber value, Func<FirestoreValue, bool> written)
        {
            bool Holds(FirestoreQuerySnapshot snapshot, FirestoreSnapshotMetadata metadata) =>
                snapshot.Metadata == metadata && snapshot.Documents[index].Metadata == metadata
                && written(snapshot.Documents[index].Fields["n"]);
            Task write = Update(db, paths[index], "n", value);
            await watcher.Until($"{phase} written", "the value written, pending", snapshot => Holds(snapshot, Pending));
            if (include)
            {
                FirestoreDocument[] pending = await pair.Expect($"{phase} written", Pending, paths);
                Check.That(written(pending[index].Fields["n"]) && pending[index].Metadata == Pending,
                    $"{phase} written: the document holds {pending[index].Fields["n"]} with {pending[index].Metadata}");
            }
            else
            {
                await Delivered();
                pair.AssertQuiet($"{phase} written");
            }

            await write.WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until($"{phase} acknowledged", "the value written, settled", snapshot => Holds(snapshot, Server));
            if (include)
            {
                FirestoreDocument[] settled = await pair.Expect($"{phase} acknowledged", Server, paths);
                Check.That(written(settled[index].Fields["n"]),
                    $"{phase} acknowledged: the document holds {settled[index].Fields["n"]}");
            }

            await Settle();
            pair.AssertQuiet($"{phase} acknowledged");
            // Two frames, each replacing the one document: raised for a listener that asked for metadata changes,
            // applied without being raised for one that didn't.
            compared.Count(phase, new Frames(Changes: 2, Replaced: 2, NotRaised: include ? 0 : 2));
        }

        await Equal("integer as double", 0, NSNumber.FromDouble(1.0), IsOne);
        await Equal("zero as minus zero", 1, NSNumber.FromDouble(-0.0), IsMinusZero);
        await Equal("one NaN as another", 2, NSNumber.FromDouble(otherNaN), IsNaN);

        // 3. A snapshot both are called for. What was written is what the app sees, as the binding shows it.
        await PublishOutside($"{root}/d", 42);
        await watcher.Until("outside d", Server, 10, 20, 30, 42);
        FirestoreDocument[] last = await pair.Expect("outside d", Server, paths);
        compared.Count("outside d", new Frames(Changes: 1, Replaced: 1));
        Check.That(IsOne(last[0].Fields["n"]) && IsMinusZero(last[1].Fields["n"]) && IsNaN(last[2].Fields["n"]),
            $"outside d: the documents hold {last[0].Fields["n"]}, {last[1].Fields["n"]} and {last[2].Fields["n"]}, "
            + "not the double 1, minus zero and a NaN that were written");
        Check.That(last.All(d => d.Metadata == Server), $"outside d: {string.Join(", ", last.Select(d => d.Metadata))}");
        TestRunner.Write($"outside d: c's NaN is {BitConverter.DoubleToInt64Bits(last[2].Fields["n"].AsDouble()):X16}");

        await Settle();
        pair.AssertQuiet("end");
        compared.Log(name);
    }

    // Changes that a decoded snapshot can't show and the SDK still calls changes: a vector field (which Peerless
    // reports as unsupported, by its type's name alone) and a server timestamp that is still pending (which reads as
    // null, like the null it may be written over, and like the pending timestamp written before it). The binding's
    // listener is called for each, so Peerless's must be, though in .NET the document's fields equal those before.
    // Then the timestamps are acknowledged, and one more, written with another document that the access rules refuse,
    // is rolled back: the device goes online in between, so each of those goes through whatever snapshots the SDK
    // makes of it, compared pair by pair.
    private async Task ServerTimestamps(bool include)
    {
        string name = $"changes-server-timestamp{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "stamp-metadata" : "stamp")}";
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10, rich: true);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30, rich: true);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");
        static FirestoreValueKind Kind(FirestoreQuerySnapshot snapshot, int index, string field) =>
            snapshot.Documents[index].Fields.TryGetValue(field, out FirestoreValue value) ? value.Kind : FirestoreValueKind.Unsupported;

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        using Compared compared = Compare(ordered, include, watcher);
        SnapshotPair pair = compared.Pair;
        FirestoreDocument[] start = await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));

        // 1. Another vector from outside.
        await CommitOutside(root, ["a"], "vector",
            """{"mapValue":{"fields":{"__type__":{"stringValue":"__vector__"},"value":{"arrayValue":{"values":[{"doubleValue":2.0}]}}}}}""");
        FirestoreDocument[] vector = await pair.Expect("outside vector", Server, paths);
        compared.Count("outside vector", new Frames(Changes: 1, Replaced: 1));
        Check.That(vector[0].Fields.Equals(start[0].Fields), "outside vector: a's fields should read as they did");
        Check.That(!compared.Tracks || !ReferenceEquals(vector[0], start[0]), "outside vector: a should be a new document");

        // 2. And one written here: the write is raised, its acknowledgement only to a listener that asked.
        Task write = Update(db, paths[0], "vector", FieldValue.VectorWithArray([NSNumber.FromDouble(3.0)]));
        await watcher.Until("local vector", Pending, 10, 20, 30);
        FirestoreDocument[] local = await pair.Expect("local vector", Pending, paths);
        Check.That(local[0].Fields.Equals(start[0].Fields) && local[0].Metadata == Pending,
            $"local vector: a's fields should read as they did, with pending writes: {local[0].Metadata}");
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("vector acknowledged", Server, 10, 20, 30);
        if (include)
            await pair.Expect("vector acknowledged", Server, paths);
        await Settle();
        pair.AssertQuiet("vector acknowledged");
        compared.Count("vector acknowledged", new Frames(Changes: 2, Replaced: 2, NotRaised: include ? 0 : 1));

        // 3. Offline, so that what is written stays pending.
        Task[] writes;
        await DisableNetwork();
        try
        {
            await watcher.Until("offline", Cache, 10, 20, 30);
            if (include)
                await pair.Expect("offline", Cache, paths);
            await Delivered();
            pair.AssertQuiet("offline");
            // To a listener that asked for metadata changes, a frame with no changes that turns every document into
            // one from cache; to the other, nothing.
            compared.Count("offline", include ? new Frames(Changes: 1, Rewrapped: 3) : new Frames(Silent: 1));

            // A server timestamp on b, which had no such field. The frame carries b; the listener that was sent
            // nothing when the device went offline gets a and c as documents from cache with it.
            Task first = Update(db, paths[1], "stamp", FieldValue.ServerTimestamp);
            FirestoreDocument[] stamped = await pair.Expect("first stamp", CachePending, paths);
            compared.Count("first stamp", new Frames(Changes: 1, Replaced: 1, Rewrapped: include ? 0 : 2));
            Check.That(stamped[1].Fields["stamp"].Kind == FirestoreValueKind.Null && stamped[1].Metadata == CachePending
                && stamped[0].Metadata == Cache && stamped[2].Metadata == Cache,
                $"first stamp: b should hold a null stamp and be the only pending document: {stamped[1]}");

            // The same again while the first is pending. To the SDK the two differ (each has its own time of
            // writing), so it raises the write; here b reads exactly as before.
            Task second = Update(db, paths[1], "stamp", FieldValue.ServerTimestamp);
            FirestoreDocument[] again = await pair.Expect("second stamp", CachePending, paths);
            compared.Count("second stamp", new Frames(Changes: 1, Replaced: 1));
            Check.That(again[1].Fields.Equals(stamped[1].Fields) && again[1].Metadata == CachePending,
                $"second stamp: b should read as it did: {again[1]}");

            // And one over a's explicit null: null before, null now, and raised.
            Task third = Update(db, paths[0], "explicit", FieldValue.ServerTimestamp);
            FirestoreDocument[] over = await pair.Expect("stamp over null", CachePending, paths);
            compared.Count("stamp over null", new Frames(Changes: 1, Replaced: 1));
            Check.That(over[0].Fields.Equals(again[0].Fields) && over[0].Metadata == CachePending && again[0].Metadata == Cache,
                $"stamp over null: a should read as it did, now with pending writes: {over[0].Metadata}");
            writes = [first, second, third];
        }
        finally
        {
            await EnableNetwork();
        }

        // 4. Online: the timestamps resolve. The listeners are called for that in either case (the data changes), in
        // however many snapshots the SDK makes of it; the listener that left metadata changes out may see the last
        // of them while the result is still said to be from cache.
        await Task.WhenAll(writes).WaitAsync(TimeSpan.FromSeconds(15));
        bool Resolved(FirestoreQuerySnapshot snapshot) =>
            Kind(snapshot, 1, "stamp") == FirestoreValueKind.Timestamp && Kind(snapshot, 0, "explicit") == FirestoreValueKind.Timestamp;
        await Through(pair, "stamps acknowledged", snapshot => !snapshot.Metadata.HasPendingWrites
            && (!include || !snapshot.Metadata.IsFromCache) && Resolved(snapshot));
        await watcher.Until("stamps acknowledged", "the server's result, resolved", snapshot => snapshot.Metadata == Server && Resolved(snapshot));
        await Settle();
        pair.AssertQuiet("stamps acknowledged");
        compared.Recount("stamps acknowledged");

        // 5. Offline again, for a write the access rules refuse: a server timestamp over c's explicit null, in one
        // batch with a document no rule allows. It shows as pending, like any write.
        Task<NSError?> refused;
        await DisableNetwork();
        try
        {
            await watcher.Until("offline again", "the result from cache", snapshot => snapshot.Metadata == Cache);
            using WriteBatch batch = db.CreateBatch();
            batch.UpdateData(new Dictionary<object, object> { ["explicit"] = FieldValue.ServerTimestamp }, db.GetDocument(paths[2]));
            batch.SetData(new Dictionary<object, object> { ["rank"] = NSNumber.FromInt64(1) }, db.GetDocument($"{paths[2]}/refused/x"));
            var committed = new TaskCompletionSource<NSError?>(TaskCreationOptions.RunContinuationsAsynchronously);
            batch.Commit(error => committed.TrySetResult(error));
            refused = committed.Task;
            FirestoreQuerySnapshot tentative = await Through(pair, "refused write", snapshot => snapshot.Metadata == CachePending);
            Check.That(Kind(tentative, 2, "explicit") == FirestoreValueKind.Null && tentative.Documents[2].Metadata == CachePending,
                $"refused write: c should hold a null and have pending writes: {tentative.Documents[2]}");
        }
        finally
        {
            await EnableNetwork();
        }

        // 6. Online: the server refuses the batch and the SDK takes the write back. c's field was null, read as null
        // while the timestamp was pending and is null again, and the listeners are called all the same.
        NSError? reason = await refused.WaitAsync(TimeSpan.FromSeconds(15));
        Check.That(reason is { Domain: "FIRFirestoreErrorDomain", Code: (int)FirestoreListenErrorCode.PermissionDenied },
            $"the batch should have been refused by the access rules: {reason?.ToString() ?? "it was accepted"}");
        FirestoreQuerySnapshot back = await Through(pair, "write taken back", snapshot => !snapshot.Metadata.HasPendingWrites
            && (!include || !snapshot.Metadata.IsFromCache));
        Check.That(Kind(back, 2, "explicit") == FirestoreValueKind.Null && !back.Documents[2].Metadata.HasPendingWrites,
            $"write taken back: c should hold its null again, settled: {back.Documents[2]}");
        await watcher.Until("write taken back", "the server's result", snapshot => snapshot.Metadata == Server);
        await Settle();
        pair.AssertQuiet("write taken back");

        // 7. An update from outside finds both listeners with the same result.
        await PublishOutside($"{root}/b", 21);
        await watcher.Until("outside b", Server, 10, 21, 30);
        FirestoreDocument[] last = await pair.Expect("outside b", Server, paths);
        Check.That(last.All(d => d.Metadata == Server), $"outside b: {string.Join(", ", last.Select(d => d.Metadata))}");
        await Settle();
        pair.AssertQuiet("end");
        compared.Recount("end");
        compared.Log(name);
    }

    // Batches of writes, on a result of forty documents. A batch from this device is one snapshot when it is written
    // and one when it is acknowledged.
    //
    // A listener that left metadata changes out isn't shown the second. For five documents it is sent as a frame that
    // isn't raised. For all forty its list is longer than the shim sends for a snapshot nobody is shown (over forty
    // documents: 32), so nothing is sent, the base is given up, and the next snapshot the app is shown comes in full.
    // The shim doesn't ask Firestore for that list in either changes mode, only whether the app is shown the snapshot:
    // with the back-off because the write's own list was large, and without it because the write's list was too long.
    //
    // A listener that asked for metadata changes is shown the acknowledgement like any other snapshot. That of all forty
    // is a full frame with the back-off, and a changes-only frame that carries the whole result without it. Either way
    // the next snapshot has a base.
    //
    // Then, for both, a batch from outside that changes thirty documents: with the back-off, which is what an app gets,
    // the next snapshot is sent in full without asking what changed, and the one after is a changes-only frame again.
    private async Task BatchWrite(bool include)
    {
        string name = $"changes-batch-write{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "batch-metadata" : "batch")}";
        const int size = 40;
        string[] ids = [.. Enumerable.Range(0, size).Select(index => $"d{index:00}")];
        string[] paths = Paths(root, ids);
        long[] ranks = [.. Enumerable.Range(0, size).Select(index => 100L + index)];
        await Seed(root, [.. ids.Select((id, index) => (id, ranks[index], (NSObject?)null))]);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");
        static bool Hold(IEnumerable<FirestoreDocument> documents, long n) =>
            documents.All(d => d.Fields.TryGetValue("n", out FirestoreValue value) && value.Kind == FirestoreValueKind.Integer && value.AsInteger() == n);
        Task Batch(IEnumerable<string> written, long n)
        {
            using WriteBatch batch = db.CreateBatch();
            foreach (string path in written)
                batch.UpdateData(new Dictionary<object, object> { ["n"] = NSNumber.FromInt64(n) }, db.GetDocument(path));
            return batch.CommitAsync();
        }

        var watcher = new Watcher("batch");
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, ranks);
        using Compared compared = Compare(ordered, include, watcher);
        SnapshotPair pair = compared.Pair;
        FirestoreDocument[] start = await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));

        // The server has accepted a batch that set n in the first `count` documents, and the watcher has seen them settle.
        // A listener that asked for metadata changes is called for it once, and one that didn't isn't.
        async Task Acknowledged(string phase, Task batch, int count, long n)
        {
            await batch.WaitAsync(TimeSpan.FromSeconds(15));
            await watcher.Until(phase, "the batch settled", snapshot => snapshot.Metadata == Server && Hold(snapshot.Documents.Take(count), n));
            if (include)
            {
                FirestoreDocument[] settled = await pair.Expect(phase, Server, paths);
                Check.That(Hold(settled[..count], n) && settled.All(d => d.Metadata == Server),
                    $"{phase}: every document should be settled, the first {count} with the write");
            }

            await Settle();
            pair.AssertQuiet(phase);
        }

        // 1. Five documents: a changes-only frame that carries them, then another for their acknowledgement, which the
        // app is shown only if it asked for metadata changes.
        Task write = Batch(paths[..5], 1);
        FirestoreDocument[] few = await pair.Expect("batch of five", Pending, paths);
        Check.That(Hold(few[..5], 1) && few[..5].All(d => d.Metadata == Pending) && few[5..].All(d => d.Metadata == Server),
            "batch of five: the first five documents should hold the write and be the only pending ones");
        Check.That(!compared.Tracks || few[5..].Zip(start[5..]).All(d => ReferenceEquals(d.First, d.Second)),
            "batch of five: the other documents should be the first snapshot's");
        await Acknowledged("five acknowledged", write, 5, 1);
        compared.Count("five acknowledged", new Frames(Changes: 2, Replaced: 10, NotRaised: include ? 0 : 1));

        // 2. All forty: a changes-only frame that carries the whole result. For the acknowledgement, nothing where the app
        // isn't shown it. Where it is, a full frame if the shim is backing off after that list, or else the whole result
        // again as changes.
        write = Batch(paths, 2);
        FirestoreDocument[] all = await pair.Expect("batch of all", Pending, paths);
        Check.That(Hold(all, 2) && all.All(d => d.Metadata == Pending), "batch of all: every document should hold the write, pending");
        await Acknowledged("all acknowledged", write, size, 2);
        compared.Count("all acknowledged", new Frames(Changes: 1, Replaced: size) + (!include ? new Frames(Silent: 1)
            : compared.Mode == QueryFrames.Changes ? new Frames(Full: 1) : new Frames(Changes: 1, Replaced: size)));

        // 3. Where nothing was sent the next snapshot the app is shown has nothing to build on, so it is sent in full:
        // every document settled. Where the acknowledgement was sent it is one document's change.
        string last = $"{root}/{ids[^1]}";
        await PublishOutside(last, 1139);
        FirestoreDocument[] rebuilt = await pair.Expect("outside after the batch", Server, paths);
        compared.Count("outside after the batch", include ? new Frames(Changes: 1, Replaced: 1) : new Frames(Full: 1));
        Check.That(Hold(rebuilt[..^1], 2) && rebuilt.All(d => d.Metadata == Server) && rebuilt[^1].Fields["rank"].AsInteger() == 1139,
            "outside after the batch: every document should be settled, the first thirty-nine with the write");

        // 4. And the one after it is a changes-only frame, with the back-off too: the one snapshot it had to sit out was
        // a full frame before this.
        await PublishOutside(last, 1140);
        FirestoreDocument[] resumed = await pair.Expect("changes again", Server, paths);
        compared.Count("changes again", new Frames(Changes: 1, Replaced: 1));
        Check.That(!compared.Tracks || ReferenceEquals(resumed[0], rebuilt[0]), "changes again: the first document should be the previous snapshot's");

        // 5. Thirty documents changed in one commit from outside: one snapshot, one changes-only frame, and a list
        // long enough for the shim to back off.
        await CommitOutside(root, ids[..30], "n", """{"integerValue":"5"}""");
        FirestoreDocument[] churned = await pair.Expect("outside batch", Server, paths);
        compared.Count("outside batch", new Frames(Changes: 1, Replaced: 30));
        Check.That(Hold(churned[..30], 5) && Hold(churned[30..^1], 2), "outside batch: the first thirty documents should hold the outside write");

        // 6. So with the back-off the next snapshot, though one document changed, is sent in full without asking.
        await PublishOutside(last, 1141);
        FirestoreDocument[] quiet = await pair.Expect("after the outside batch", Server, paths);
        compared.Count("after the outside batch", compared.Mode == QueryFrames.Changes ? new Frames(Full: 1) : new Frames(Changes: 1, Replaced: 1));
        Check.That(Hold(quiet[..30], 5) && quiet[^1].Fields["rank"].AsInteger() == 1141, "after the outside batch: the result is not the server's");

        // 7. And the one after that is asked about again.
        await PublishOutside(last, 1142);
        FirestoreDocument[] asked = await pair.Expect("asked again", Server, paths);
        compared.Count("asked again", new Frames(Changes: 1, Replaced: 1));
        Check.That(!compared.Tracks || ReferenceEquals(asked[0], quiet[0]), "asked again: the first document should be the previous snapshot's");

        await Settle();
        pair.AssertQuiet("end");
        compared.Log(name);
    }

    // The network going off and on, which changes where the result is said to come from and nothing else, around
    // writes that stay pending meanwhile. A listener that asked for metadata changes is called each time and its
    // documents all become new ones, from cache or from the server. One that didn't is called for neither, and is
    // sent nothing: its documents keep what they said until the next snapshot it is shown, and a document that
    // snapshot doesn't carry keeps its own pending writes.
    private async Task NetworkPending(bool include)
    {
        string name = $"changes-network-pending{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "network-metadata" : "network")}";
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = db.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        using Compared compared = Compare(ordered, include, watcher);
        SnapshotPair pair = compared.Pair;
        await pair.Expect("start", Server, paths);
        compared.Count("start", new Frames(Full: 1));

        // The result's source changing with nothing else: `cache` is what it changes to.
        async Task Flipped(string phase, bool cache, params long[] ranks)
        {
            await watcher.Until(phase, cache ? Cache : Server, ranks);
            if (include)
                await pair.Expect(phase, cache ? Cache : Server, paths);
            await Delivered();
            pair.AssertQuiet(phase);
            compared.Count(phase, include ? new Frames(Changes: 1, Rewrapped: 3) : new Frames(Silent: 1));
        }

        // 1. Offline, two writes. The first frame carries b; the second carries c, and b, which it doesn't carry, is
        // the same pending document as before.
        Task[] writes;
        await DisableNetwork();
        try
        {
            await Flipped("offline", cache: true, 10, 20, 30);
            Task b = Update(db, paths[1], 21);
            FirestoreDocument[] first = await pair.Expect("first write", CachePending, paths);
            compared.Count("first write", new Frames(Changes: 1, Replaced: 1, Rewrapped: include ? 0 : 2));
            Check.That(first[0].Metadata == Cache && first[1].Metadata == CachePending && first[2].Metadata == Cache,
                $"first write: only b should have pending writes, all from cache: {string.Join(", ", first.Select(d => d.Metadata))}");
            Task c = Update(db, paths[2], 31);
            FirestoreDocument[] second = await pair.Expect("second write", CachePending, paths);
            compared.Count("second write", new Frames(Changes: 1, Replaced: 1));
            Check.That(second[0].Metadata == Cache && second[1].Metadata == CachePending && second[2].Metadata == CachePending,
                $"second write: b and c should have pending writes, all from cache: {string.Join(", ", second.Select(d => d.Metadata))}");
            Check.That(!compared.Tracks || (ReferenceEquals(second[0], first[0]) && ReferenceEquals(second[1], first[1])),
                "second write: a and b should be the previous snapshot's documents");
            writes = [b, c];
        }
        finally
        {
            await EnableNetwork();
        }

        // 2. Online: the writes are acknowledged and the result comes from the server again, in whatever order the
        // SDK has them. None of it changes data, so only the listener that asked for metadata changes is called.
        await Task.WhenAll(writes).WaitAsync(TimeSpan.FromSeconds(15));
        if (include)
        {
            FirestoreQuerySnapshot online = await Through(pair, "online", snapshot => snapshot.Metadata == Server);
            Check.That(Watcher.Ranks(online).SequenceEqual([10, 21, 31]) && online.Documents.All(d => d.Metadata == Server),
                $"online: {Watcher.Describe(online)}");
        }

        await watcher.Until("online", Server, 10, 21, 31);
        await Settle();
        pair.AssertQuiet("online");

        // 3. A snapshot both are called for: every document settled and from the server, whatever was sent meanwhile.
        await PublishOutside($"{root}/a", 11);
        await watcher.Until("outside a", Server, 11, 21, 31);
        FirestoreDocument[] after = await pair.Expect("outside a", Server, paths);
        Check.That(after.All(d => d.Metadata == Server), $"outside a: {string.Join(", ", after.Select(d => d.Metadata))}");
        compared.Recount("outside a");

        // 4. Off and on again with nothing pending. To the listener that left metadata changes out nothing happened,
        // and nothing was sent: the documents a later snapshot doesn't carry are the very objects it had.
        await DisableNetwork();
        try
        {
            await Flipped("offline again", cache: true, 11, 21, 31);
        }
        finally
        {
            await EnableNetwork();
        }

        await Flipped("online again", cache: false, 11, 21, 31);
        await PublishOutside($"{root}/a", 12);
        await watcher.Until("outside a again", Server, 12, 21, 31);
        FirestoreDocument[] last = await pair.Expect("outside a again", Server, paths);
        compared.Count("outside a again", new Frames(Changes: 1, Replaced: 1));
        Check.That(!compared.Tracks || (ReferenceEquals(last[1], after[1]) && ReferenceEquals(last[2], after[2])) != include,
            $"outside a again: b and c should be {(include ? "new documents" : "the documents of the snapshot before the network went off")}");

        await Settle();
        pair.AssertQuiet("end");
        compared.Log(name);
    }

    // Documents deleted from this device under an ordered query with a limit. The SDK takes the document out at once
    // and fills the result with what it has, which may be fewer documents than the limit until the server has
    // answered, and the result goes through sizes that are sent as changes and sizes that are sent in full (half the
    // result gone, an empty result, a result filling again). How many snapshots that takes is the SDK's affair: each
    // is compared with the binding's, pair by pair, until both show the result the deletes leave.
    private async Task LimitDeletes(bool include)
    {
        string name = $"changes-limit-deletes{(include ? "-metadata" : "")}";
        string root = $"changes/{(include ? "limit-deletes-metadata" : "limit-deletes")}";
        string[] ids = ["a", "b", "c", "d", "e", "f"];
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (index + 1) * 10);
        Query top = db.GetCollection($"{Collection}/{root}").OrderedBy("rank", descending: true).LimitedTo(3);

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(top, watcher);
        await watcher.Until("seeded", Server, 60, 50, 40);
        using Compared compared = Compare(top, include, watcher);
        SnapshotPair pair = compared.Pair;
        await pair.Expect("start", Server, Paths(root, "f", "e", "d"));
        compared.Count("start", new Frames(Full: 1));

        // Both listeners reach the result that is left, every snapshot on the way equal, and then are called no more.
        async Task Left(string phase, params string[] expected)
        {
            string[] wanted = Paths(root, expected);
            bool Shows(FirestoreQuerySnapshot snapshot) => snapshot.Documents.Select(d => d.Path).SequenceEqual(wanted);
            await Through(pair, phase, snapshot => Shows(snapshot) && !snapshot.Metadata.HasPendingWrites
                && (!include || !snapshot.Metadata.IsFromCache));
            await watcher.Until(phase, "the server's result", snapshot => snapshot.Metadata == Server && Shows(snapshot));
            await Settle();
            pair.AssertQuiet(phase);
            compared.Recount(phase);
        }

        // One out of the middle: the next in line comes in once the server has answered.
        await Delete(db, $"{Collection}/{root}/e").WaitAsync(TimeSpan.FromSeconds(15));
        await Left("delete e", "f", "d", "c");

        // Two of three at once.
        using (WriteBatch batch = db.CreateBatch())
        {
            batch.DeleteDocument(db.GetDocument($"{Collection}/{root}/f"));
            batch.DeleteDocument(db.GetDocument($"{Collection}/{root}/d"));
            await batch.CommitAsync().WaitAsync(TimeSpan.FromSeconds(15));
        }

        await Left("delete f and d", "c", "b", "a");

        // And the rest one by one, with nothing left to fill the result: three documents, two, one, none.
        await Delete(db, $"{Collection}/{root}/c").WaitAsync(TimeSpan.FromSeconds(15));
        await Left("delete c", "b", "a");
        await Delete(db, $"{Collection}/{root}/b").WaitAsync(TimeSpan.FromSeconds(15));
        await Left("delete b", "a");
        await Delete(db, $"{Collection}/{root}/a").WaitAsync(TimeSpan.FromSeconds(15));
        await Left("delete a");

        // The empty result fills again from outside.
        await PublishOutside($"{root}/g", 70);
        await Left("create g", "g");
        await PublishOutside($"{root}/h", 80);
        await Left("create h", "h", "g");

        Check.That(compared.State is null or { ChangesFrames: > 0 }, "no step of the deletes was sent as a changes-only frame");
        compared.Log(name);
    }

    // The shim's test for "this callback is in order" is that it runs on the main thread. A concurrent queue whose
    // target is the main queue passes that test without being the main queue, which is why an app's listener on such
    // a queue gets full frames (the resolver compares the queue itself). When changes-only frames are forced on it,
    // as the changes-always pass does, everything the ordered-limit case requires must hold there too: one
    // changes-only frame for each step, every snapshot equal to the binding's, and kept documents the previous
    // snapshot's own. That shows that Firestore's order is kept on such a queue with this SDK and this OS; it cannot
    // prove it.
    private async Task MainTargetQueue()
    {
        const string name = "changes-queue-main-target";
        var queue = new DispatchQueue($"{QueueLabel}.{name}", new DispatchQueue.Attributes { Concurrent = true }, DispatchQueue.MainQueue);
        FirebaseFirestore store = OnQueue(name, queue);
        var calls = new Calls();
        await OrderedLimit(name, store, "changes/queue-main-target", include: false, calls, mainQueue: false);

        (FirestoreQuerySnapshot[] binding, FirestoreQuerySnapshot[] peerless, int offMain, Exception[] errors) = calls.Read();
        Check.That(errors.Length == 0, $"a listener failed: {errors.FirstOrDefault()}");
        // Five: the first snapshot and one for each step.
        Check.That(offMain == 0 && peerless.Length == 5,
            $"{offMain} of Peerless's {peerless.Length} callbacks ran off the main thread, and five were expected (the binding had {binding.Length})");
    }

    // A callback queue of the app's own that is not the main queue. Firestore queues one block per snapshot, so on a
    // concurrent queue two snapshots of one listener can be handled in the wrong order, and nothing tells a serial
    // queue from a concurrent one. So an app's listener gets full frames there, and when changes-only frames are
    // forced on it the shim sends every snapshot in full all the same. This shows it with the real SDK: the four
    // outside steps of the ordered-limit case, no changes-only frame, no callback on the main thread, and the
    // binding's snapshots beside Peerless's.
    private async Task OffMainQueue(bool concurrent)
    {
        string name = $"changes-queue-{(concurrent ? "concurrent" : "serial")}";
        string root = $"changes/queue-{(concurrent ? "concurrent" : "serial")}";
        var queue = new DispatchQueue($"{QueueLabel}.{name}", concurrent);
        FirebaseFirestore store = OnQueue(name, queue);
        string[] ids = ["a", "b", "c", "d", "e", "f"];
        for (int index = 0; index < ids.Length; index++)
            await PublishOutside($"{root}/{ids[index]}", (index + 1) * 10);
        Query top = store.GetCollection($"{Collection}/{root}").OrderedBy("rank", descending: true).LimitedTo(3);

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(top, watcher);
        await watcher.Until("seeded", Server, 60, 50, 40);
        long before = QueryFrameState.TotalChangesFrames;
        var calls = new Calls();
        using Compared compared = Compare(top, include: false, watcher, calls, mainQueue: false);
        SnapshotPair pair = compared.Pair;

        if (concurrent)
        {
            // The two listeners' callbacks can overtake each other, the binding's as much as Peerless's, so no step
            // is compared as it happens: each waits for the watcher to reach its result and for the callbacks to end.
            // "In place" is last because it raises one snapshot, and one snapshot alone in flight is overtaken by
            // nothing. A delete can raise two.
            async Task Step(string phase, string id, int? rank, params long[] ranks)
            {
                await PublishOutside($"{root}/{id}", rank);
                await watcher.Until(phase, Server, ranks);
                await Handled(store, queue);
            }

            // The two first snapshots, of the result the watcher already has.
            await Handled(store, queue);
            await Step("enter and leave", "a", 55, 60, 55, 50);
            await Step("move", "e", 65, 65, 60, 55);
            await Step("delete", "a", null, 65, 60, 40);
            await Step("in place", "f", 61, 65, 61, 40);
        }
        else
        {
            // A serial queue keeps Firestore's order, so each step is compared as it happens.
            async Task Step(string phase, string id, int? rank, params string[] expected)
            {
                await PublishOutside($"{root}/{id}", rank);
                await pair.Expect(phase, Server, Paths(root, expected));
                watcher.Log(phase);
            }

            await pair.Expect("start", Server, Paths(root, "f", "e", "d"));
            await Step("enter and leave", "a", 55, "f", "a", "e");
            await Step("move", "e", 65, "e", "f", "a");
            await Step("in place", "f", 61, "e", "f", "a");
            await Step("delete", "a", null, "e", "f", "d");
            await Handled(store, queue);
            pair.AssertQuiet("end");
        }

        (FirestoreQuerySnapshot[] binding, FirestoreQuerySnapshot[] peerless, int offMain, Exception[] errors) = calls.Read();
        long changes = QueryFrameState.TotalChangesFrames - before;
        compared.Log(name);
        Check.That(errors.Length == 0, $"a listener failed: {errors.FirstOrDefault()}");
        // Counted for the whole process: nothing else listens meanwhile but the watcher, which asks for full frames.
        Check.That(changes == 0 && (compared.State is null || compared.State.ChangesFrames == 0),
            $"{changes} changes-only frames were sent off the main thread");
        // In a changes mode the shim sends a frame, in full, for each snapshot the app is shown and none for the rest.
        Check.That(peerless.Length >= 5 && (compared.State is null || compared.State.FullFrames == peerless.Length),
            $"{compared.State?.FullFrames.ToString() ?? "uncounted"} full frames for {peerless.Length} snapshots, of which five were expected at least");
        Check.That(offMain == peerless.Length, $"{peerless.Length - offMain} of {peerless.Length} callbacks ran on the main thread");
        if (!concurrent)
            return;

        // Every one of Peerless's snapshots is one Firestore raised, in full, so the two listeners saw the same
        // snapshots, in whatever order each handled them: each of Peerless's has one of the binding's to itself.
        List<FirestoreQuerySnapshot> unmatched = [.. binding];
        foreach (FirestoreQuerySnapshot snapshot in peerless)
        {
            int partner = unmatched.FindIndex(other => SnapshotAssertions.Difference(other, snapshot) is null);
            Check.That(partner >= 0, $"the binding had no snapshot equal to Peerless's {Watcher.Describe(snapshot)}");
            unmatched.RemoveAt(partner);
        }

        Check.That(unmatched.Count == 0, $"Peerless had no snapshot equal to the binding's {string.Join(", ", unmatched.Select(Watcher.Describe))}");
        Check.That(SnapshotAssertions.Difference(binding[^1], peerless[^1]) is null
            && peerless[^1].Metadata == Server && Watcher.Ranks(peerless[^1]).SequenceEqual([65, 61, 40]),
            $"the last snapshots: the binding's {Watcher.Describe(binding[^1])}, Peerless's {Watcher.Describe(peerless[^1])}");
    }

    // What an app does on an instance with a callback queue of its own: the public overload, with nothing chosen. It
    // gets full frames, and the results an ordinary listener gets, through updates from outside and a write of its
    // own with its acknowledgement, which a listener that left metadata changes out isn't called for.
    private async Task PublicOnQueue()
    {
        const string name = "changes-queue-public";
        const string root = "changes/queue-public";
        var queue = new DispatchQueue($"{QueueLabel}.{name}", concurrent: false);
        FirebaseFirestore store = OnQueue(name, queue);
        string[] paths = Paths(root, "a", "b", "c");
        await PublishOutside($"{root}/a", 10);
        await PublishOutside($"{root}/b", 20);
        await PublishOutside($"{root}/c", 30);
        Query ordered = store.GetCollection($"{Collection}/{root}").OrderedBy("rank");

        var watcher = new Watcher(root);
        using IDisposable watching = Watch(ordered, watcher);
        await watcher.Until("seeded", Server, 10, 20, 30);
        long before = QueryFrameState.TotalChangesFrames;
        var calls = new Calls();
        using Compared compared = Compare(ordered, include: false, watcher, calls, mainQueue: false, publicOverload: true);
        SnapshotPair pair = compared.Pair;
        await pair.Expect("start", Server, paths);
        await PublishOutside($"{root}/a", 11);
        await pair.Expect("outside a", Server, paths);

        Task write = Update(store, paths[1], 21);
        FirestoreDocument[] local = await pair.Expect("local write", Pending, paths);
        Check.That(local[0].Metadata == Server && local[1].Metadata == Pending && local[2].Metadata == Server,
            $"local write: only b should have pending writes: {string.Join(", ", local.Select(d => d.Metadata))}");
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        await watcher.Until("acknowledged", Server, 11, 21, 30);
        await Handled(store, queue);
        pair.AssertQuiet("acknowledged");

        await PublishOutside($"{root}/c", 31);
        FirestoreDocument[] last = await pair.Expect("outside c", Server, paths);
        Check.That(last.All(d => d.Metadata == Server) && last[1].Fields["rank"].AsInteger() == 21,
            $"outside c: b should be settled at 21: {last[1]} {last[1].Metadata}");
        await Handled(store, queue);
        pair.AssertQuiet("end");

        (_, FirestoreQuerySnapshot[] peerless, int offMain, Exception[] errors) = calls.Read();
        long changes = QueryFrameState.TotalChangesFrames - before;
        TestRunner.Write($"CHANGES_FRAMES {name}={changes} frames={compared.Mode}");
        Check.That(errors.Length == 0, $"a listener failed: {errors.FirstOrDefault()}");
        Check.That(changes == 0, $"{changes} changes-only frames were decoded for a listener on a queue of the app's own");
        Check.That(peerless.Length == 4 && offMain == 4, $"{offMain} of {peerless.Length} callbacks ran off the main thread, and four were expected");
    }

    // The seed of the two random cases below. SIMCTL_CHILD_PEERLESS_SEED in the environment of
    // scripts/test-ios-managed.sh chooses another run of both.
    private const int DefaultSeed = 20_261_225;

    private static int RandomSeed() =>
        int.TryParse(Environment.GetEnvironmentVariable("PEERLESS_SEED"), out int chosen) ? chosen : DefaultSeed;

    // One seeded run of everything at once, planned by the generator both hosts share (MixedWrites): writes by the
    // device and from outside, one document or several, creations, deletes and writes that change nothing, with the
    // network going off and on, against a limited query, so documents enter and leave the result as well. The default
    // seed has batches that change enough of the result at once for the shim to back off. Two pairs of listeners are on
    // the query, one registered with metadata changes and one without, and after every step each pair must have been
    // shown the same snapshots, callback for callback.
    private async Task SeededMixedWrites()
    {
        const string root = "changes/mixed";
        const int steps = 60;
        const int limit = 8;
        int seed = RandomSeed();
        var plan = new MixedWrites(seed, documents: 16, existing: 12);
        await CommitOutside(plan.Documents.Select(document => ($"{root}/{document.Id}", (int?)document.Rank)));
        long[] Ranks() => [.. plan.Documents.Take(limit).Select(document => (long)document.Rank)];
        string[] Held() => Paths(root, [.. plan.Documents.Take(limit).Select(document => document.Id)]);
        Query lowest = db.GetCollection($"{Collection}/{root}").OrderedBy("rank").LimitedTo(limit);
        TestRunner.Write($"MIXED seed={seed} steps={steps}");

        var watcher = new Watcher("mixed");
        using IDisposable watching = Watch(lowest, watcher);
        await watcher.Until("seeded", Server, Ranks());
        using Compared plain = Compare(lowest, include: false, watcher);
        using Compared informed = Compare(lowest, include: true, watcher);
        await plain.Pair.Expect("start", Server, Held());
        await informed.Pair.Expect("start", Server, Held());

        Task Local(MixedStep step)
        {
            static Dictionary<object, object> Fields(int rank) => new() { ["rank"] = NSNumber.FromInt64(rank) };
            string At(string id) => $"{Collection}/{root}/{id}";
            if (step.Writes.Count == 1)
            {
                (string id, int? rank) = step.Writes[0];
                return rank is int value ? db.GetDocument(At(id)).SetDataAsync(Fields(value)) : Delete(db, At(id));
            }

            using WriteBatch batch = db.CreateBatch();
            foreach ((string id, int? rank) in step.Writes)
            {
                if (rank is int value)
                    batch.SetData(Fields(value), db.GetDocument(At(id)));
                else
                    batch.DeleteDocument(db.GetDocument(At(id)));
            }

            return batch.CommitAsync();
        }

        int shownPlain = 0, shownInformed = 0;
        FirestoreSnapshot? lastPlain = null, lastInformed = null;
        List<Task> writes = [];

        // Carries a step out. `ranks` is what the query shows once the server has everything written so far.
        async Task Carry(string phase, MixedStep step, long[] ranks)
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
                await watcher.Reach(phase, snapshot => snapshot.Metadata == Server && Watcher.Ranks(snapshot).SequenceEqual(ranks));
            }

            List<FirestoreSnapshot> first = await plain.Pair.Drain(phase, Delivered);
            List<FirestoreSnapshot> second = await informed.Pair.Drain(phase, Delivered);
            shownPlain += first.Count;
            shownInformed += second.Count;
            lastPlain = first.LastOrDefault() ?? lastPlain;
            lastInformed = second.LastOrDefault() ?? lastInformed;
        }

        try
        {
            for (int index = 1; index <= steps; index++)
            {
                MixedStep step = plan.Next();
                await Carry($"step {index}", step, Ranks());
            }
        }
        finally
        {
            // Back online whether or not the run passed, so a failure here doesn't fail every later case.
            if (!plan.Online)
                await EnableNetwork();
        }

        if (plan.Finish() is { } finish)
            await Carry("last step", finish, Ranks());

        // A last write from outside that both listeners are certainly shown: the lowest document goes lower still.
        string[] paths = Held();
        long[] closing = [0, .. Ranks()[1..]];
        await Carry("closing write", new MixedStep(MixedKind.Outside, [(plan.Documents[0].Id, 0)]), closing);
        foreach ((string which, FirestoreSnapshot? last) in new[] { ("without", lastPlain), ("with", lastInformed) })
        {
            var result = (FirestoreQuerySnapshot)(last ?? throw new TestFailure($"the listeners {which} metadata changes were shown nothing"));
            Check.That(result.Documents.Select(d => d.Path).SequenceEqual(paths) && Watcher.Ranks(result).SequenceEqual(closing)
                && !result.Metadata.HasPendingWrites, $"the listeners {which} metadata changes were last shown {Watcher.Describe(result)} (seed {seed})");
        }

        plain.Pair.AssertQuiet("end");
        informed.Pair.AssertQuiet("end");
        TestRunner.Write($"MIXED shown: {shownPlain} snapshots without metadata changes, {shownInformed} with");
        plain.Recount("end, without metadata changes");
        informed.Recount("end, with metadata changes");
        plain.Log("changes-mixed-writes");
        informed.Log("changes-mixed-writes-metadata");
        // The run must have had in it what it is for: snapshots that only a listener with metadata changes is shown, of
        // which Peerless applied some without raising them, and changes-only frames for both.
        Check.That(shownInformed > shownPlain,
            $"the listeners with metadata changes were shown {shownInformed} snapshots and those without {shownPlain} (seed {seed})");
        if (plain.State is { } without && informed.State is { } with)
        {
            Check.That(without.NotRaisedFrames > 0 && with.NotRaisedFrames == 0,
                $"{without.NotRaisedFrames} frames were not raised without metadata changes, and {with.NotRaisedFrames} with (seed {seed})");
            Check.That(without.ChangesFrames > 0 && with.ChangesFrames > 0,
                $"{without.ChangesFrames} changes-only frames without metadata changes, and {with.ChangesFrames} with (seed {seed})");
            // And in the mode an app gets, a back-off: the default seed's plan has batches large enough for one, which
            // not every seed's has.
            Check.That(plain.Mode != QueryFrames.Changes || seed != DefaultSeed || (without.FullFrames > 1 && with.FullFrames > 1),
                $"the run never backed off: {without.FullFrames} full frames without metadata changes, and {with.FullFrames} with");
        }
    }

    // A run of writes chosen by a seeded generator, to two pairs of listeners on one ordered query with a limit: one
    // pair that left metadata changes out and one that asked for them. Each round is one to three writes, each to a
    // different document: sets, updates and deletes from this device, writes that only change how a number is
    // written (which the SDK calls no change), and sets and deletes from outside; some rounds are written with the
    // network off. After each round the watcher must show what the writes leave on the server, and each pair's two
    // listeners must have been called the same number of times with equal snapshots, every callback of the run. It
    // writes one document at a time, so it never backs off, which SeededMixedWrites does; what it has that the shared
    // plan hasn't is the writes that only change how a number is written.
    private async Task RandomWrites()
    {
        const string root = "changes/random";
        const int limit = 6;
        const int rounds = 36;
        int seed = RandomSeed();
        TestRunner.Write($"CHANGES_RANDOM seed={seed}");
        var random = new Random(seed);
        string[] ids = [.. Enumerable.Range(0, 10).Select(index => $"r{index}")];
        // What the server holds: each document's rank, and how its n is written (0 for none, 1 for the integer 1, 2
        // for the double 1.0). A rank's last digit is its document's, so no two documents ever share one.
        var model = new Dictionary<string, (long Rank, int N)>();
        long Rank(int index) => random.Next(1, 500) * 10L + index;
        for (int index = 0; index < limit; index++)
            model[ids[index]] = (Rank(index), 1);
        await Seed(root, [.. model.Select(held => (held.Key, held.Value.Rank, (NSObject?)NSNumber.FromInt64(1)))]);
        Query top = db.GetCollection($"{Collection}/{root}").OrderedBy("rank").LimitedTo(limit);

        static int Written(FirestoreDocument document) => !document.Fields.TryGetValue("n", out FirestoreValue n) ? 0
            : n.Kind == FirestoreValueKind.Integer ? 1 : n.Kind == FirestoreValueKind.Double ? 2 : -1;
        bool Settled(FirestoreQuerySnapshot snapshot)
        {
            (string Path, long Rank, int N)[] expected = [.. model.OrderBy(held => held.Value.Rank).Take(limit)
                .Select(held => ($"{Collection}/{root}/{held.Key}", held.Value.Rank, held.Value.N))];
            return snapshot.Metadata == Server && snapshot.Documents.Count == expected.Length
                && snapshot.Documents.Zip(expected).All(d => d.First.Path == d.Second.Path && d.First.Metadata == Server
                    && d.First.Fields["rank"].AsInteger() == d.Second.Rank && Written(d.First) == d.Second.N);
        }

        var watcher = new Watcher("random");
        using IDisposable watching = Watch(top, watcher);
        await watcher.Reach("seeded", Settled);
        var plainCalls = new Calls();
        var metadataCalls = new Calls();
        using Compared plain = Compare(top, include: false, watcher, plainCalls);
        using Compared metadata = Compare(top, include: true, watcher, metadataCalls);
        var written = new List<string>();

        // Every callback so far of one pair, the binding's against Peerless's. Both are called from one queue, the
        // binding first, so a count taken between the two is tried again once the queue has been through.
        async Task<int> Same(string phase, string pair, Calls calls, int from)
        {
            FirestoreQuerySnapshot[] binding = [], peerless = [];
            for (int attempt = 0; attempt < 3; attempt++)
            {
                (binding, peerless, _, Exception[] errors) = calls.Read();
                Check.That(errors.Length == 0, $"{phase}: a listener {pair} failed: {errors.FirstOrDefault()}");
                if (binding.Length == peerless.Length)
                    break;
                await Delivered();
            }

            string How() => $"(seed {seed}; rounds so far: {string.Join(" | ", written)})";
            for (int index = from; index < Math.Min(binding.Length, peerless.Length); index++)
            {
                if (SnapshotAssertions.Difference(binding[index], peerless[index]) is string difference)
                    throw new TestFailure($"{phase}: callback {index + 1} {pair} differs: {difference} {How()}");
            }

            Check.That(binding.Length == peerless.Length,
                $"{phase}: {pair} the binding was called {binding.Length} times and Peerless {peerless.Length} {How()}");
            return binding.Length;
        }

        int plainSame = 0, metadataSame = 0;
        for (int round = 1; round <= rounds; round++)
        {
            bool offline = random.Next(6) == 0;
            int writes = 1 + random.Next(3);
            var local = new List<Task>();
            var touched = new HashSet<string>();
            var described = new StringBuilder($"{round}{(offline ? " offline" : "")}:");
            if (offline)
                await DisableNetwork();
            try
            {
                for (int write = 0; write < writes; write++)
                {
                    int index = random.Next(ids.Length);
                    // Outside writes need the server; and one write per document in a round, so that the order the
                    // writes land in doesn't matter to what they leave.
                    int kind = random.Next(offline ? 4 : 7);
                    long rank = Rank(index);
                    string id = ids[index];
                    if (!touched.Add(id))
                        continue;
                    string path = $"{Collection}/{root}/{id}";
                    bool exists = model.TryGetValue(id, out (long Rank, int N) held);
                    switch (kind)
                    {
                        case 1 when exists:
                            described.Append($" update {id}={rank}");
                            local.Add(Update(db, path, rank));
                            model[id] = (rank, held.N);
                            break;
                        case 2 when exists:
                            // The integer 1 as the double 1.0 or the other way round: no change, to the SDK. A
                            // document that has no n gets one, which is a change.
                            int n = held.N == 1 ? 2 : 1;
                            described.Append($" rewrite {id} n={(n == 1 ? "1" : "1.0")}");
                            local.Add(Update(db, path, "n", n == 1 ? NSNumber.FromInt64(1) : NSNumber.FromDouble(1.0)));
                            model[id] = (held.Rank, n);
                            break;
                        case 3:
                            described.Append($" delete {id}");
                            local.Add(Delete(db, path));
                            model.Remove(id);
                            break;
                        case 4 or 5:
                            described.Append($" outside {id}={rank}");
                            await PublishOutside($"{root}/{id}", (int)rank);
                            model[id] = (rank, 0);
                            break;
                        case 6 when exists:
                            described.Append($" outside delete {id}");
                            await PublishOutside($"{root}/{id}", null);
                            model.Remove(id);
                            break;
                        default:
                            described.Append($" set {id}={rank}");
                            local.Add(db.GetDocument(path).SetDataAsync(new Dictionary<object, object>
                            {
                                ["rank"] = NSNumber.FromInt64(rank),
                                ["n"] = NSNumber.FromInt64(1),
                            }));
                            model[id] = (rank, 1);
                            break;
                    }
                }
            }
            finally
            {
                if (offline)
                    await EnableNetwork();
            }

            written.Add(described.ToString());
            TestRunner.Write($"CHANGES_RANDOM round {described}");
            string phase = $"round {round}";
            await Task.WhenAll(local).WaitAsync(TimeSpan.FromSeconds(20));
            await watcher.Reach(phase, Settled);
            await Settle();
            plainSame = await Same(phase, "without metadata changes", plainCalls, plainSame);
            metadataSame = await Same(phase, "with metadata changes", metadataCalls, metadataSame);
        }

        // Whatever is still on its way after the last round is compared too.
        await Task.Delay(TimeSpan.FromMilliseconds(500));
        await Settle();
        await Delivered();
        plainSame = await Same("end", "without metadata changes", plainCalls, plainSame);
        metadataSame = await Same("end", "with metadata changes", metadataCalls, metadataSame);
        TestRunner.Write($"CHANGES_RANDOM {plainSame} callbacks without metadata changes and {metadataSame} with them, of {watcher.Seen} snapshots");
        Check.That(plainSame > rounds / 2 && metadataSame > plainSame,
            $"the run raised {plainSame} snapshots without metadata changes and {metadataSame} with them, too few to have tested much");
        plain.Recount("end");
        metadata.Recount("end");
        plain.Log("changes-random");
        metadata.Log("changes-random-metadata");
        // The listener that left metadata changes out was not shown every snapshot, and the shim said so one way or
        // the other: with a frame that isn't raised, or by sending nothing.
        Check.That(plain.State is not { } state || (state.ChangesFrames > 0 && state.NotRaisedFrames + plain.Read().Silent > 0),
            "the run decoded no changes-only frame, or none for a snapshot the app isn't shown");
    }

    private const string QueueLabel = "com.adame.firestore.peerless.tests";

    private string[] Paths(string root, params string[] ids) => [.. ids.Select(id => $"{Collection}/{root}/{id}")];

    // A Firestore instance whose callbacks go to `queue`. An instance's settings can only be changed before it is
    // first used, so each such case has a Firebase app of its own, named after the case and on the same project, which
    // makes it another client of the same emulator documents.
    private FirebaseFirestore OnQueue(string name, DispatchQueue queue)
    {
        App.Configure(name, AppOptions());
        App app = App.From(name) ?? throw new TestFailure($"the {name} app was not configured");
        FirebaseFirestore store = FirebaseFirestore.Create(app);
        store.UseEmulatorWithHost(Host, Port);
        FirestoreSettings settings = store.Settings;
        settings.SslEnabled = false;
        settings.DispatchQueue = queue;
        store.Settings = settings;
        return store;
    }

    // What an app's listener on such an instance gets in this pass, which the resolver is held to in every case.
    private QueryFrames Expected(bool mainQueue) => pass switch
    {
        FramesPass.ChangesAlways => QueryFrames.ChangesAlways,
        FramesPass.Full => QueryFrames.Full,
        _ => mainQueue ? QueryFrames.Changes : QueryFrames.Full,
    };

    // The binding first, then Peerless, back to back on one query and in one turn of the main queue, both registered
    // with the same metadata option. Peerless listens as an app's listener would in this pass, which
    // PeerlessListener.ResolveQueryFrames says: through the internal overload, so that in a changes mode the case can
    // read the listener's frame state, or with `publicOverload` through the public one itself. `watcher` is the
    // case's listener on the same query, already listening; `mainQueue` says whether the query's instance calls back
    // on the main queue.
    private Compared Compare(Query target, bool include, Watcher watcher, Calls? calls = null, bool mainQueue = true,
        bool publicOverload = false)
    {
        QueryFrames frames = PeerlessListener.ResolveQueryFrames(target);
        Check.That(frames == Expected(mainQueue),
            $"a public listener would get {frames} in the {pass} pass on {(mainQueue ? "the main queue" : "a queue of the app's own")}, not {Expected(mainQueue)}");
        QueryFrameState? state = frames == QueryFrames.Full || publicOverload ? null : new QueryFrameState();
        var pair = new SnapshotPair(View.Ordered, TestRunner.Write);
        var compared = new Compared(pair, frames, state, watcher);
        try
        {
            OnMain(() =>
            {
                void OnQuery(QuerySnapshot? snapshot, NSError? error) => pair.Native(() =>
                {
                    if (error is not null)
                    {
                        var failure = new NSErrorException(error);
                        calls?.Failed(failure);
                        throw failure;
                    }

                    FirestoreQuerySnapshot read = PeeredConversion.Query(snapshot!);
                    calls?.Binding(read);
                    return read;
                });
                var native = include ? target.AddSnapshotListener(true, OnQuery) : target.AddSnapshotListener(OnQuery);
                pair.Remove = native.Remove;
                Action<FirestoreQuerySnapshot> receive = pair.Receive;
                Action<Exception> fail = pair.Fail;
                if (calls is not null)
                {
                    receive = snapshot =>
                    {
                        calls.Peerless(snapshot);
                        pair.Receive(snapshot);
                    };
                    fail = error =>
                    {
                        calls.Failed(error);
                        pair.Fail(error);
                    };
                }

                compared.Started();
                pair.Peerless = publicOverload
                    ? include ? PeerlessListener.Listen(target, receive, fail, true) : PeerlessListener.Listen(target, receive, fail)
                    : PeerlessListener.Listen(target, receive, fail, observer: null, includeMetadataChanges: include,
                        frames: frames, state: state);
            });
            return compared;
        }
        catch
        {
            pair.Dispose();
            throw;
        }
    }

    // Reads the two listeners' next snapshots pair by pair, each pair equal, until one is what the step leads to: for
    // a step the SDK takes in a number of snapshots that isn't its to promise. Both listeners must get there in the
    // same number of callbacks.
    private static async Task<FirestoreQuerySnapshot> Through(SnapshotPair pair, string phase, Func<FirestoreQuerySnapshot, bool> reached)
    {
        const int most = 12;
        for (int read = 1; read <= most; read++)
        {
            var snapshot = (FirestoreQuerySnapshot)await pair.Next($"{phase} #{read}");
            TestRunner.Write($"{phase} #{read}: {Watcher.Describe(snapshot)}");
            if (reached(snapshot))
                return snapshot;
        }

        throw new TestFailure($"{phase}: the listeners were called {most} times without getting there");
    }

    // Runs on the main thread and returns when it has. The tests themselves run on the thread pool, but a
    // continuation can find itself on the main thread, where waiting for the main queue would wait for ever.
    private static void OnMain(Action action)
    {
        if (NSThread.IsMain)
        {
            action();
            return;
        }

        // An exception must not leave the block: it could not unwind through the queue's native frames.
        ExceptionDispatchInfo? failure = null;
        DispatchQueue.MainQueue.DispatchSync(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = ExceptionDispatchInfo.Capture(exception);
            }
        });
        failure?.Throw();
    }

    // Always full frames, with metadata changes, whatever the pass: the watcher is called for every snapshot of the
    // query's view, and only says what state the device has reached.
    private static IDisposable Watch(Query target, Watcher watcher) =>
        PeerlessListener.Listen(target, watcher.Receive, watcher.Fail, observer: null,
            includeMetadataChanges: true, frames: QueryFrames.Full);

    // Writes through the SDK: each task completes when the server has accepted the write.
    private static Task Update(FirebaseFirestore store, string path, long rank) => Update(store, path, "rank", NSNumber.FromInt64(rank));

    private static Task Update(FirebaseFirestore store, string path, string field, NSObject value) =>
        store.GetDocument(path).UpdateDataAsync(new Dictionary<object, object> { [field] = value });

    private static Task Delete(FirebaseFirestore store, string path) => store.GetDocument(path).DeleteDocumentAsync();

    // Documents written through the SDK before anything listens, for a case whose documents need more than the rank
    // the shared scenario's outside writes give them: an n of a chosen number type, or forty of them at once.
    private async Task Seed(string root, params (string Id, long Rank, NSObject? N)[] documents)
    {
        using WriteBatch batch = db.CreateBatch();
        foreach ((string id, long rank, NSObject? n) in documents)
        {
            var data = new Dictionary<object, object> { ["rank"] = NSNumber.FromInt64(rank) };
            if (n is not null)
                data["n"] = n;
            batch.SetData(data, db.GetDocument($"{Collection}/{root}/{id}"));
        }

        await batch.CommitAsync().WaitAsync(TimeSpan.FromSeconds(15));
    }

    // One commit from outside the SDK that sets one field of several documents and leaves their others alone, which
    // the shared scenario's outside writes (one document, replaced whole) can't do.
    private async Task CommitOutside(string root, IEnumerable<string> ids, string field, string value)
    {
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        string documents = $"projects/{Project}/databases/(default)/documents";
        string writes = string.Join(",", ids.Select(id =>
            """{"update":{"name":"NAME","fields":{"FIELD":VALUE}},"updateMask":{"fieldPaths":["FIELD"]}}"""
                .Replace("NAME", $"{documents}/{Collection}/{root}/{id}").Replace("FIELD", field).Replace("VALUE", value)));
        using var content = new StringContent($"{{\"writes\":[{writes}]}}", Encoding.UTF8, "application/json");
        using HttpResponseMessage response = await client.PostAsync(new Uri($"http://{Host}:{Port}/v1/{documents}:commit"), content);
        response.EnsureSuccessStatusCode();
    }

    private Task Settle() => Settle(db);

    // Lets every snapshot Firestore has already raised reach its listener. The call goes through Firestore's own
    // queue, behind whatever is raising snapshots there, and completes on its callback queue, behind the callbacks
    // that were queued there (on a concurrent queue that is not enough: see Handled). It also waits for every write
    // to be acknowledged, so it is only for when none is meant to stay pending.
    private static Task Settle(FirebaseFirestore store) => store.WaitForPendingWritesAsync().WaitAsync(TimeSpan.FromSeconds(15));

    // The same without waiting for a write, for while one is pending or the device is offline: a read from the cache
    // takes the same way through Firestore's queue and the main queue.
    private Task Delivered()
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        db.GetDocument($"{Collection}/delivered").GetDocument(FirestoreSource.Cache, (_, _) => done.TrySetResult());
        return done.Task.WaitAsync(TimeSpan.FromSeconds(15));
    }

    // Everything Firestore has raised so far on an instance with a callback queue of its own has been handled: its
    // own queue is behind the pending-writes call, and a barrier on the callback queue runs once every block queued
    // before it has finished, on a concurrent queue as on a serial one.
    private static async Task Handled(FirebaseFirestore store, DispatchQueue queue)
    {
        await Settle(store);
        var drained = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        queue.DispatchBarrierAsync(() => drained.SetResult());
        await drained.Task.WaitAsync(TimeSpan.FromSeconds(15));
    }

    /// <summary>
    /// What a listener in a changes mode has been sent, as its frame state counted it, and the snapshots it was sent
    /// nothing for.
    /// </summary>
    /// <param name="Full">Full frames.</param>
    /// <param name="Changes">Changes-only frames, raised or not.</param>
    /// <param name="Added">Documents changes-only frames added.</param>
    /// <param name="Removed">Documents they removed.</param>
    /// <param name="Moved">Documents they put at another index.</param>
    /// <param name="Replaced">Documents they replaced where they were.</param>
    /// <param name="Rewrapped">Documents they kept and gave the snapshot's source: new objects around the same fields.</param>
    /// <param name="NotRaised">Of <paramref name="Changes"/>, the frames that were applied without the app being called.</param>
    /// <param name="Silent">Snapshots of the query's view the shim sent no frame for.</param>
    private readonly record struct Frames(long Full = 0, long Changes = 0, long Added = 0, long Removed = 0, long Moved = 0,
        long Replaced = 0, long Rewrapped = 0, long NotRaised = 0, long Silent = 0)
    {
        public static Frames operator +(Frames left, Frames right) => new(left.Full + right.Full, left.Changes + right.Changes,
            left.Added + right.Added, left.Removed + right.Removed, left.Moved + right.Moved, left.Replaced + right.Replaced,
            left.Rewrapped + right.Rewrapped, left.NotRaised + right.NotRaised, left.Silent + right.Silent);
    }

    /// <summary>
    /// A binding listener and a Peerless listener on one query, and what the Peerless one has been sent. In a changes
    /// mode it has a frame state, and a case says what each of its steps should have added to the state's counters;
    /// with full frames nothing is kept or counted, and only the snapshots are compared.
    /// </summary>
    private sealed class Compared(SnapshotPair pair, QueryFrames frames, QueryFrameState? state, Watcher watcher) : IDisposable
    {
        private Frames expected;
        private int seenAtStart;

        public SnapshotPair Pair => pair;

        /// <summary>What the Peerless listener asked the shim for.</summary>
        public QueryFrames Mode => frames;

        /// <summary>The Peerless listener's frame state, or null when it gets full frames.</summary>
        public QueryFrameState? State => state;

        /// <summary>Whether the listener is in a changes mode, so that its frames and its documents' identity can be checked.</summary>
        public bool Tracks => state is not null;

        /// <summary>Called as the Peerless listener registers: the watcher's snapshots from here on are its view's.</summary>
        public void Started() => seenAtStart = watcher.Seen;

        /// <summary>
        /// The state's counters now. The watcher is called for every snapshot of the view, and the shim's listener
        /// too, after its first: what it sent no frame for is what the watcher saw more than the state applied. Only
        /// to be read when nothing is on its way: after a snapshot both listeners were called for, or once the
        /// callbacks queued so far have run.
        /// </summary>
        public Frames Read()
        {
            QueryFrameState counted = state ?? throw new InvalidOperationException("A listener of full frames has no frame state.");
            long sent = counted.FullFrames + counted.ChangesFrames;
            return new Frames(counted.FullFrames, counted.ChangesFrames, counted.Added, counted.Removed, counted.Moved,
                counted.Replaced, counted.Rewrapped, counted.NotRaisedFrames, watcher.Seen - seenAtStart - (sent - 1));
        }

        /// <summary>Adds what a step should have been sent as, and checks the counters against the sum.</summary>
        public void Count(string phase, Frames step)
        {
            expected += step;
            if (state is null)
                return;
            Frames actual = Read();
            Check.That(actual == expected, $"{phase}: the listener was sent {actual}, expected {expected}");
        }

        /// <summary>
        /// Takes the counters as they are, after a step whose frames are the SDK's affair (how many snapshots it made
        /// of a reconnect, and in which order), so that the steps after it are counted from here.
        /// </summary>
        public void Recount(string phase)
        {
            if (state is null)
                return;
            expected = Read();
            TestRunner.Write($"{phase}: sent so far {expected}");
        }

        public void Log(string name) => TestRunner.Write(state is null
            ? $"CHANGES_FRAMES {name}=0 frames={frames}"
            : $"CHANGES_FRAMES {name}={state.ChangesFrames} full={state.FullFrames} not-raised={state.NotRaisedFrames} silent={Read().Silent} frames={frames}");

        public void Dispose() => pair.Dispose();
    }

    /// <summary>
    /// What a compared pair's two listeners were called with, each in the order its callbacks ran, and whether
    /// Peerless's ran on the main thread: for the cases about the callback queue, where callbacks can run at the same
    /// time, and for the random run, which compares every callback at the end of each round.
    /// </summary>
    private sealed class Calls
    {
        private readonly object sync = new();
        private readonly List<FirestoreQuerySnapshot> binding = [];
        private readonly List<FirestoreQuerySnapshot> peerless = [];
        private readonly List<Exception> errors = [];
        private int offMain;

        public void Binding(FirestoreQuerySnapshot snapshot)
        {
            lock (sync)
                binding.Add(snapshot);
        }

        public void Peerless(FirestoreQuerySnapshot snapshot)
        {
            bool main = NSThread.IsMain;
            lock (sync)
            {
                peerless.Add(snapshot);
                if (!main)
                    offMain++;
            }
        }

        public void Failed(Exception error)
        {
            lock (sync)
                errors.Add(error);
        }

        public (FirestoreQuerySnapshot[] Binding, FirestoreQuerySnapshot[] Peerless, int OffMain, Exception[] Errors) Read()
        {
            lock (sync)
                return ([.. binding], [.. peerless], offMain, [.. errors]);
        }
    }

    /// <summary>A listener's snapshots in order, for waiting until the device has reached a state.</summary>
    private sealed class Watcher(string name)
    {
        private readonly Channel<FirestoreQuerySnapshot> events = Channel.CreateUnbounded<FirestoreQuerySnapshot>();
        private FirestoreQuerySnapshot? last;
        private int seen;

        /// <summary>How many snapshots the listener has been called with.</summary>
        public int Seen => Volatile.Read(ref seen);

        public void Receive(FirestoreQuerySnapshot snapshot)
        {
            Interlocked.Increment(ref seen);
            events.Writer.TryWrite(snapshot);
        }

        public void Fail(Exception error) => events.Writer.TryComplete(error);

        /// <summary>Logs the snapshots nobody waited for, which say how the SDK got through a step.</summary>
        public void Log(string phase)
        {
            while (events.Reader.TryRead(out FirestoreQuerySnapshot? snapshot))
            {
                last = snapshot;
                TestRunner.Write($"{phase} watcher {name}: {Describe(snapshot)}");
            }
        }

        /// <summary>
        /// Reads on until a snapshot has exactly this metadata and these ranks, in order. Returns every snapshot it
        /// read, that one last: how the SDK got there.
        /// </summary>
        public Task<List<FirestoreQuerySnapshot>> Until(string phase, FirestoreSnapshotMetadata metadata, params long[] ranks) =>
            Until(phase, $"{metadata} [{string.Join(", ", ranks)}]", snapshot => snapshot.Metadata == metadata && Ranks(snapshot).SequenceEqual(ranks));

        /// <summary>Reads on until a snapshot is what the step leads to, which <paramref name="wanted"/> names.</summary>
        public async Task<List<FirestoreQuerySnapshot>> Until(string phase, string wanted, Func<FirestoreQuerySnapshot, bool> reached)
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
                        $"{phase}: watcher {name} waiting for {wanted}, last saw {(last is null ? "nothing" : Describe(last))}", error);
                }

                read.Add(snapshot);
                last = snapshot;
                TestRunner.Write($"{phase} watcher {name}: {Describe(snapshot)}");
                if (reached(snapshot))
                    return read;
            }
        }

        /// <summary>
        /// Returns once the latest snapshot is what the step leads to, which it may be already: for a step that may
        /// change nothing the query shows.
        /// </summary>
        public async Task Reach(string phase, Func<FirestoreQuerySnapshot, bool> reached)
        {
            Log(phase);
            if (last is null || !reached(last))
                await Until(phase, "what the writes leave", reached);
        }

        public static IEnumerable<long> Ranks(FirestoreQuerySnapshot snapshot) =>
            snapshot.Documents.Select(d => d.Fields["rank"].AsInteger());

        public static string Describe(FirestoreQuerySnapshot snapshot) =>
            $"{snapshot.Metadata} [{string.Join(", ", snapshot.Documents.Select(d => $"{d.Path[(d.Path.LastIndexOf('/') + 1)..]}={d.Fields["rank"].AsInteger()}"))}]";
    }
}
