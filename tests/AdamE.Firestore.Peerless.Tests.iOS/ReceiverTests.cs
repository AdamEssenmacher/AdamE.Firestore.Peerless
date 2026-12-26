using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using AdamE.Firestore.Peerless.iOS;
using CoreFoundation;
using Firebase.CloudFirestore;
using Firebase.Core;
using ObjCRuntime;
using FirebaseFirestore = Firebase.CloudFirestore.Firestore;

namespace AdamE.Firestore.Peerless.Tests.iOS;

/// <summary>
/// The iOS <see cref="FrameReceiver"/>, driven as the shim drives it: through its [UnmanagedCallersOnly] entry points,
/// with a GC handle context, and <see cref="FrameReceiver.Attach"/> as Start's last step, on real GCD queues. The
/// last three tests go through <see cref="PeerlessListener"/> and Firestore itself, with the network disabled.
/// </summary>
internal static class ReceiverTests
{
    public static IReadOnlyList<TestCase> All { get; } =
    [
        new("early error runs on the custom callback queue after Listen returns",
            EarlyErrorRunsOnCallbackQueueAfterListen),
        new("dispose before delivery cancels an early error", DisposeBeforeDeliveryCancelsEarlyError),
        new("early error falls back to the main queue when the callback queue can't be read",
            EarlyErrorFallsBackToMain),
        new("first frame carries its timing before any handle is stored", FirstFrameCarriesTiming),
        new("an untimed frame is delivered without an arrival", UntimedFrameHasNoArrival),
        new("an NSError keeps its domain and code", NSErrorKeepsDomainAndCode),
        new("an error with another native object is still delivered", OtherNativeObjectStillDelivers),
        new("dispose is idempotent and stops later callbacks", DisposeIsIdempotentAndFinal),
        new("a disposed receiver lets go of its callbacks", DisposedReceiverLetsCallbacksGo),
        new("a failed receiver lets go of its callbacks", FailedReceiverLetsCallbacksGo),
        new("a receiver disposed inside onSnapshot lets go of its callbacks", SelfDisposedReceiverLetsCallbacksGo),
        new("a stopped changes-mode receiver lets go of its last result", StoppedReceiverLetsLastResultGo),
        new("changes-only frames are applied to the full frame before them, and one not raised calls nobody",
            ChangesFramesFollowFullFrame),
        new("a changes-only frame with no full frame before it fails the listener", ChangesFrameFirstFailsListener),
        new("a frame that is not raised and can't be applied fails the listener", NotRaisedFrameOutOfTurnFailsListener),
        new("the public query overloads choose their frames by the switch, the callback queue and the override",
            PublicQueryFramesAreResolved, TimeoutSeconds: 60),
        new("a public query listener gets changes-only frames only where the resolver says so",
            PublicListenersGetResolvedFrames, TimeoutSeconds: 60),
        new("a frame state is refused once a listener has it and stays free when Listen registers nothing",
            UsedFrameStateIsRefused, TimeoutSeconds: 60),
    ];

    private const int PermissionDenied = (int)FirestoreListenErrorCode.PermissionDenied;
    private const string MainQueueLabel = "com.apple.main-thread";
    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(5);

    // #20 (a, b): an error from before Attach goes through the main queue, so a main-thread caller has stored Listen's
    // handle, and then to Firestore's custom queue.
    private static async Task EarlyErrorRunsOnCallbackQueueAfterListen()
    {
        var queue = new DispatchQueue("com.adame.firestore.peerless.tests.callback", concurrent: false);
        var stored = new StrongBox<bool>();
        int removes = 0;
        var delivered = NewDelivery();
        using var harness = new Harness(
            error => delivered.TrySetResult(Delivery.Now(error, Volatile.Read(ref stored.Value))));

        RaiseError(harness.Context, PermissionDenied, "denied");
        Check.That(!delivered.Task.IsCompleted, "onError ran before Attach");
        await OnMain(() =>
        {
            harness.Receiver.Attach(() => Interlocked.Increment(ref removes), () => queue);
            // As a caller storing Listen's handle. Held long enough that a delivery skipping the main-queue hop would
            // run first.
            Thread.Sleep(200);
            Volatile.Write(ref stored.Value, true);
        }).ConfigureAwait(false);

        Delivery delivery = await delivered.Task.WaitAsync(DeliveryTimeout).ConfigureAwait(false);
        Check.That(delivery.Label == queue.Label, $"ran on '{delivery.Label}', expected '{queue.Label}'");
        Check.That(!delivery.IsMain, "ran on the main thread");
        Check.That(delivery.HandleStored, "ran before the main-thread caller had stored its handle");
        CheckListenError(delivery.Error, PermissionDenied, "denied");
        Check.That(removes == 1, $"removed {removes} times");
    }

    // #20 (c): Stop after Attach, before the posted error runs, cancels it.
    private static async Task DisposeBeforeDeliveryCancelsEarlyError()
    {
        var queue = new DispatchQueue("com.adame.firestore.peerless.tests.cancel", concurrent: false);
        int removes = 0;
        int errors = 0;
        using var harness = new Harness(_ => Interlocked.Increment(ref errors));

        RaiseError(harness.Context, PermissionDenied, "denied");
        await OnMain(() =>
        {
            harness.Receiver.Attach(() => Interlocked.Increment(ref removes), () => queue);
            harness.Receiver.Dispose();
        }).ConfigureAwait(false);

        await Drain(queue).ConfigureAwait(false);
        Check.That(Volatile.Read(ref errors) == 0, "onError ran after Dispose");
        Check.That(removes == 1, $"removed {removes} times");
    }

    // #20 (d): if Firestore's callback queue can't be read, the error still arrives, on the main queue.
    private static async Task EarlyErrorFallsBackToMain()
    {
        var delivered = NewDelivery();
        using var harness = new Harness(error => delivered.TrySetResult(Delivery.Now(error, handleStored: true)));

        RaiseError(harness.Context, PermissionDenied, "denied");
        await OnMain(() => harness.Receiver.Attach(
            static () => { },
            static () => throw new InvalidOperationException("settings unreadable"))).ConfigureAwait(false);

        Delivery delivery = await delivered.Task.WaitAsync(DeliveryTimeout).ConfigureAwait(false);
        Check.That(
            delivery.IsMain && delivery.Label == MainQueueLabel, $"ran on '{delivery.Label}', not the main queue");
        CheckListenError(delivery.Error, PermissionDenied, "denied");
    }

    // #38: timing travels with the frame. The original bug looked it up through the listener handle, which isn't
    // stored yet when the first frame arrives, so that frame's timing came out zero.
    private static unsafe Task FirstFrameCarriesTiming()
    {
        var observer = new RecordingObserver();
        var snapshots = new List<FirestoreSnapshot>();
        var errors = new List<Exception>();
        using var harness = new Harness(errors.Add, snapshots.Add, observer);
        byte[] frame = Fixture("document-scalars.bin");
        var timing = new FrameTiming
        {
            StartNanos = 11,
            StartCpuNanos = 22,
            EncodeNanos = 33,
            EncodeCpuNanos = 44,
            DataNanos = 55,
        };

        // Before Attach: as the shim calls it while Listen hasn't returned.
        fixed (byte* data = frame)
            FrameReceiver.OnFrameEntry(harness.Context, data, (nuint)frame.Length, &timing);

        Check.That(errors.Count == 0, $"onError: {(errors.Count == 0 ? "" : errors[0].ToString())}");
        Check.That(observer.Arrivals.Count == 1, $"{observer.Arrivals.Count} arrivals");
        FrameArrival arrival = observer.Arrivals[0];
        Check.That(
            arrival is { StartNanos: 11, StartCpuNanos: 22, EncodeNanos: 33, EncodeCpuNanos: 44, DataNanos: 55 },
            $"arrival timing {arrival}");
        Check.That(arrival.Length == frame.Length, $"arrival length {arrival.Length}, frame {frame.Length}");
        Check.That(arrival.ArrivedNanos > 0, "no arrival clock read");
        Check.That(observer.Completions == 1, $"{observer.Completions} completions");
        CheckScalarsSnapshot(snapshots);
        return Task.CompletedTask;
    }

    // The shim passes NULL timing for an untimed listener: the frame is delivered, and the observer sees no arrival
    // (so no completion to pair with another frame's).
    private static unsafe Task UntimedFrameHasNoArrival()
    {
        var observer = new RecordingObserver();
        var snapshots = new List<FirestoreSnapshot>();
        using var harness = new Harness(static _ => { }, snapshots.Add, observer);
        byte[] frame = Fixture("document-scalars.bin");

        fixed (byte* data = frame)
            FrameReceiver.OnFrameEntry(harness.Context, data, (nuint)frame.Length, null);

        Check.That(observer.Arrivals.Count == 0, $"{observer.Arrivals.Count} arrivals for an untimed frame");
        Check.That(observer.Completions == 0, $"{observer.Completions} completions for an untimed frame");
        CheckScalarsSnapshot(snapshots);
        return Task.CompletedTask;
    }

    private static Task NSErrorKeepsDomainAndCode()
    {
        var errors = new List<Exception>();
        using var harness = new Harness(errors.Add);
        harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);
        using var nsError = new NSError(new NSString("FIRFirestoreErrorDomain"), PermissionDenied);

        RaiseError(harness.Context, PermissionDenied, "denied", nsError.Handle);

        Check.That(errors.Count == 1, $"{errors.Count} errors");
        CheckListenError(errors[0], PermissionDenied, "denied");
        var error = (FirestoreListenException)errors[0];
        Check.That(
            error.InnerException is NSErrorException { Error.Code: PermissionDenied },
            $"inner {error.InnerException}");
        Check.That(
            error is
            {
                NativeExceptionTypeName: "NSError",
                NativeErrorDomain: "FIRFirestoreErrorDomain",
                NativeErrorCode: "PermissionDenied",
            },
            $"native {error.NativeExceptionTypeName} {error.NativeErrorDomain} {error.NativeErrorCode}");
        return Task.CompletedTask;
    }

    // Neither an NSError nor an NSException: there is no inner exception, but onError still runs.
    private static Task OtherNativeObjectStillDelivers()
    {
        var errors = new List<Exception>();
        using var harness = new Harness(errors.Add);
        harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);
        using var notAnError = new NSString("not an error");

        RaiseError(harness.Context, (int)FirestoreListenErrorCode.Unavailable, "offline", notAnError.Handle);

        Check.That(errors.Count == 1, $"{errors.Count} errors");
        CheckListenError(errors[0], (int)FirestoreListenErrorCode.Unavailable, "offline");
        var error = (FirestoreListenException)errors[0];
        Check.That(
            error is { InnerException: null, NativeExceptionTypeName: null, NativeErrorDomain: null },
            $"inner {error.InnerException}, native {error.NativeExceptionTypeName} {error.NativeErrorDomain}");
        return Task.CompletedTask;
    }

    private static unsafe Task DisposeIsIdempotentAndFinal()
    {
        int removes = 0;
        int snapshots = 0;
        int errors = 0;
        using var harness = new Harness(_ => errors++, _ => snapshots++);
        harness.Receiver.Attach(() => removes++, static () => DispatchQueue.MainQueue);

        harness.Receiver.Dispose();
        harness.Receiver.Dispose();
        byte[] frame = Fixture("document-scalars.bin");
        fixed (byte* data = frame)
            FrameReceiver.OnFrameEntry(harness.Context, data, (nuint)frame.Length, null);
        RaiseError(harness.Context, PermissionDenied, "denied");

        Check.That(removes == 1, $"removed {removes} times");
        Check.That(snapshots == 0 && errors == 0, $"{snapshots} snapshots and {errors} errors after Dispose");
        return Task.CompletedTask;
    }

    // The app can keep its handle, and so the receiver, long after the listener ended. What onSnapshot and onError
    // captured must not stay with it.
    private static Task DisposedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        disposeInSnapshot: false, static harness => harness.Receiver.Dispose());

    private static Task FailedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        disposeInSnapshot: false, static harness => RaiseError(harness.Context, PermissionDenied, "denied"));

    private static unsafe Task SelfDisposedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        disposeInSnapshot: true,
        static harness =>
        {
            byte[] frame = Fixture("document-scalars.bin");
            var timing = new FrameTiming { StartNanos = 11 };
            fixed (byte* data = frame)
                FrameReceiver.OnFrameEntry(harness.Context, data, (nuint)frame.Length, &timing);
        });

    private static Task EndedReceiverLetsCallbacksGo(bool disposeInSnapshot, Action<Harness> end)
    {
        (Harness harness, WeakReference target) = OnEndedThread(() =>
        {
            // One target behind both callbacks and the observer, so it goes only once all three are let go.
            var target = new CallbackTarget();
            var harness = new Harness(target.OnError, target.OnSnapshot, target);
            if (disposeInSnapshot)
                target.DisposeInSnapshot = harness.Receiver;
            harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);
            end(harness);
            return (harness, new WeakReference(target));
        });

        using (harness)
            CheckCollected(target);
        return Task.CompletedTask;
    }

    // In changes mode the decoder is a QueryFrameState's, which holds the listener's last result so the next frame can
    // be applied to it. A handle kept after the listener ended must not keep that result alive either.
    private static Task StoppedReceiverLetsLastResultGo()
    {
        (Harness harness, WeakReference lastResult, WeakReference frameState) = OnEndedThread(() =>
        {
            var state = new QueryFrameState();
            var errors = new List<Exception>();
            var harness = new Harness(state.Decode, errors.Add);
            harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);
            SendFrame(harness.Context, ReadChangesBase());
            Check.That(errors.Count == 0, $"onError: {(errors.Count == 0 ? "" : errors[0].ToString())}");
            FirestoreDocument[] documents = state.Documents ?? throw new TestFailure("the state kept no result");
            Check.That(documents.Length == 2, $"the state kept {documents.Length} documents");
            harness.Receiver.Dispose();
            return (harness, new WeakReference(documents), new WeakReference(state));
        });

        using (harness)
        {
            CheckCollected(lastResult, "the stopped receiver still keeps its last result alive");
            CheckCollected(frameState, "the stopped receiver still keeps its frame state alive");
        }

        return Task.CompletedTask;
    }

    // Production delivery in changes mode: every frame arrives in the shim's one buffer, which is valid only during
    // the call and is written again for the next frame. So all three frames go through one native buffer here,
    // overwritten between the calls and after them: the result kept from one frame must not depend on the buffer's
    // bytes. The frames are a listener's first three (fixtures/wire/README.md): the full result, items/a (pending)
    // and items/b; query-changes.bin, which removes items/b and adds items/c at the front; and
    // query-changes-not-raised.bin, which replaces items/c where it is, for a snapshot the app isn't shown.
    private static unsafe Task ChangesFramesFollowFullFrame()
    {
        byte[][] frames = [ReadChangesBase(), Fixture("query-changes.bin"), Fixture("query-changes-not-raised.bin")];
        var state = new QueryFrameState();
        var observer = new RecordingObserver();
        var received = new List<FirestoreSnapshot>();
        var errors = new List<Exception>();
        // The observer sees the snapshot callback too, so the order of the three is on record.
        using var harness = new Harness(state.Decode, errors.Add, snapshot =>
        {
            observer.Events.Add("snapshot");
            received.Add(snapshot);
        }, observer);
        harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);

        // What the state held after each frame: the result the next frame builds on.
        var kept = new List<FirestoreDocument[]>();
        int capacity = frames.Max(frame => frame.Length);
        byte* native = (byte*)NativeMemory.Alloc((nuint)capacity);
        try
        {
            var buffer = new Span<byte>(native, capacity);
            var timing = new FrameTiming { StartNanos = 11 }; // timed, so the observer is told of every frame
            foreach (byte[] frame in frames)
            {
                frame.CopyTo(buffer); // same buffer, new bytes
                FrameReceiver.OnFrameEntry(harness.Context, native, (nuint)frame.Length, &timing);
                buffer.Fill(0xA5); // nothing of the frame is left, past a shorter frame's end either
                kept.Add(state.Documents ?? []);
            }
        }
        finally
        {
            NativeMemory.Free(native);
        }

        Check.That(errors.Count == 0, $"onError: {(errors.Count == 0 ? "" : errors[0].ToString())}");
        var pending = new FirestoreSnapshotMetadata(false, true);
        var settled = new FirestoreSnapshotMetadata(false, false);

        // The app is shown the first two frames and not the third.
        FirestoreQuerySnapshot[] snapshots = [.. received.Cast<FirestoreQuerySnapshot>()];
        Check.That(snapshots.Length == 2, $"{snapshots.Length} snapshots");
        string[] before = [.. snapshots[0].Documents.Select(document => document.Path)];
        string[] after = [.. snapshots[1].Documents.Select(document => document.Path)];
        Check.That(before is ["items/a", "items/b"], $"the full frame gave {string.Join(", ", before)}");
        Check.That(after is ["items/c", "items/a"], $"the changes-only frame gave {string.Join(", ", after)}");
        // items/a, which the changes-only frame doesn't carry, still has pending writes, so the result has.
        Check.That(snapshots[1].Metadata == pending, $"the result's metadata is {snapshots[1].Metadata}");

        // A document a frame doesn't carry keeps its own pending writes, and takes the frame's isFromCache, which
        // items/a has already: it is the very document of the snapshot before.
        FirestoreDocument first = snapshots[0].Documents[0];
        Check.That(first.Metadata == pending, $"items/a had {first.Metadata}");
        Check.That(ReferenceEquals(snapshots[1].Documents[1], first), "items/a is not the full frame's document");
        FirestoreDocument added = snapshots[1].Documents[0];
        Check.That(added.Metadata == settled && added.Fields.Count == 1 && added.Fields["n"].AsInteger() == 1,
            $"items/c is {added} with {added.Metadata}");

        // The third frame replaced items/c in the result the state keeps: it now has pending writes and its n is the
        // double the app wrote. The snapshot the app was handed before it is as it was.
        Check.That(kept[1].Length == 2 && ReferenceEquals(kept[1][0], added) && ReferenceEquals(kept[1][1], first),
            "after the second frame the state did not hold the documents the app was shown");
        FirestoreDocument[] last = kept[2];
        Check.That(last.Length == 2 && last[0].Path == "items/c" && last[1].Path == "items/a",
            $"after the frame that is not raised the state holds {string.Join(", ", last.Select(document => document.Path))}");
        Check.That(!ReferenceEquals(last, kept[1]), "the frame that is not raised wrote into the array of the snapshot before");
        Check.That(last[0].Metadata == pending && last[0].Fields.Count == 1
            && last[0].Fields["n"].Kind == FirestoreValueKind.Double && last[0].Fields["n"].AsDouble() == 1.0,
            $"items/c is now {last[0]} with {last[0].Metadata}");
        Check.That(ReferenceEquals(last[1], first), "items/a is no longer the full frame's document");
        Check.That(added.Metadata == settled && added.Fields["n"].Kind == FirestoreValueKind.Integer
            && snapshots[1].Documents.Count == 2 && ReferenceEquals(snapshots[1].Documents[0], added),
            "the snapshot the app was shown changed under it");

        Check.That(state is
            {
                FullFrames: 1, ChangesFrames: 2, NotRaisedFrames: 1, Added: 1, Removed: 1, Moved: 0, Replaced: 1,
                Rewrapped: 0, PendingDocuments: 2, Applied: 3, UniformFromCache: false,
            },
            $"frames {state.FullFrames} full, {state.ChangesFrames} changes ({state.NotRaisedFrames} not raised); "
            + $"{state.Added} added, {state.Removed} removed, {state.Moved} moved, {state.Replaced} replaced, "
            + $"{state.Rewrapped} rewrapped; {state.PendingDocuments} pending; next {state.Applied}");

        // Each frame arrives, then ends in exactly one of the two: after the app's callback, or with no callback.
        string[] expected = ["arrived", "snapshot", "completed", "arrived", "snapshot", "completed", "arrived", "skipped"];
        Check.That(observer.Events.SequenceEqual(expected), $"the observer saw {string.Join(", ", observer.Events)}");
        Check.That(observer is { Arrivals.Count: 3, Completions: 2, Skips: 1 },
            $"{observer.Arrivals.Count} arrivals, {observer.Completions} completions, {observer.Skips} skips");
        return Task.CompletedTask;
    }

    // A listener's first frame is always full. A changes-only frame with nothing to apply it to cannot be decoded, so
    // it fails the listener like any other bad frame, and leaves the state as it was.
    private static Task ChangesFrameFirstFailsListener()
    {
        var state = new QueryFrameState();
        var errors = new List<Exception>();
        int snapshots = 0;
        int removes = 0;
        using var harness = new Harness(state.Decode, errors.Add, _ => snapshots++);
        harness.Receiver.Attach(() => removes++, static () => DispatchQueue.MainQueue);

        SendFrame(harness.Context, Fixture("query-changes.bin"));

        Check.That(errors is [PeerlessFormatException], $"errors {string.Join("; ", errors)}");
        CheckNamesTheSwitch(errors[0]);
        Check.That(snapshots == 0, $"{snapshots} snapshots");
        Check.That(removes == 1, $"removed {removes} times");
        Check.That(state is { Documents: null, FullFrames: 0, ChangesFrames: 0 }, "the rejected frame changed the state");

        // The listener has stopped, so the full frame that would have put a live one right is turned away.
        SendFrame(harness.Context, ReadChangesBase());
        Check.That(snapshots == 0 && errors.Count == 1, $"after the failure: {snapshots} snapshots, {errors.Count} errors");
        Check.That(state is { Documents: null, FullFrames: 0 }, "a frame after the failure changed the state");
        harness.Receiver.Dispose();
        Check.That(removes == 1, $"removed {removes} times after Dispose");
        return Task.CompletedTask;
    }

    // A frame the app would not have been shown fails the listener like any other when it can't be applied: here
    // frame 2 arrives where frame 1 is expected. The app's snapshot callback isn't called for it, the observer is told
    // neither that it completed nor that it was skipped, and onError says what an app can do about it.
    private static unsafe Task NotRaisedFrameOutOfTurnFailsListener()
    {
        var state = new QueryFrameState();
        var observer = new RecordingObserver();
        var errors = new List<Exception>();
        int snapshots = 0;
        int removes = 0;
        using var harness = new Harness(state.Decode, errors.Add, _ => snapshots++, observer);
        harness.Receiver.Attach(() => removes++, static () => DispatchQueue.MainQueue);
        var timing = new FrameTiming { StartNanos = 11 };

        foreach (byte[] frame in (byte[][])[ReadChangesBase(), Fixture("query-changes-not-raised.bin")])
        {
            fixed (byte* data = frame)
                FrameReceiver.OnFrameEntry(harness.Context, data, (nuint)frame.Length, &timing);
        }

        Check.That(errors is [PeerlessFormatException], $"errors {string.Join("; ", errors)}");
        CheckNamesTheSwitch(errors[0]);
        Check.That(snapshots == 1, $"{snapshots} snapshots");
        Check.That(removes == 1, $"removed {removes} times");
        Check.That(observer is { Arrivals.Count: 2, Completions: 1, Skips: 0 },
            $"{observer.Arrivals.Count} arrivals, {observer.Completions} completions, {observer.Skips} skips");
        // As the full frame left it: a rejected frame writes nothing.
        Check.That(state is { Documents.Length: 2, FullFrames: 1, ChangesFrames: 0, NotRaisedFrames: 0, Applied: 1 },
            "the rejected frame changed the state");

        // The listener has stopped: the frame that was expected is turned away too.
        SendFrame(harness.Context, Fixture("query-changes.bin"));
        Check.That(snapshots == 1 && errors.Count == 1 && state.ChangesFrames == 0,
            $"after the failure: {snapshots} snapshots, {errors.Count} errors, {state.ChangesFrames} changes-only frames");
        return Task.CompletedTask;
    }

    // What an app is told when a changes-only frame is rejected: that listening again recovers, and the switch that
    // turns such frames off.
    private static void CheckNamesTheSwitch(Exception error) =>
        Check.That(error.Message.StartsWith("A changes-only frame could not be applied", StringComparison.Ordinal)
            && error.Message.Contains("Listening again recovers", StringComparison.Ordinal)
            && error.Message.Contains("AdamE.Firestore.Peerless.FullQueryFrames", StringComparison.Ordinal),
            $"the error does not say how to recover or name the switch: {error.Message}");

    private const string Host = "127.0.0.1";
    private const int Port = 8181;
    private const string QueueLabel = "com.adame.firestore.peerless.tests.receiver";
    private static readonly Lazy<App> ReceiverApp = new(() =>
    {
        App.Configure("receiver", new Options("1:000000000000:ios:0000000000000000", "000000000000")
        {
            ApiKey = "demo-key-not-used",
            ProjectId = "demo-peerless-receiver",
        });
        return App.From("receiver") ?? throw new TestFailure("the receiver app was not configured");
    });

    // A Firestore instance of the receiver app with the network disabled, so nothing is contacted (and the emulator
    // address keeps even a stray attempt away from production). Its callbacks go to `queue`, or to the main queue.
    // An instance's settings can only be changed before it is first used, so each has a database of its own; and it
    // keeps its documents in memory, so the writes a test leaves pending are gone with the process.
    private static async Task<FirebaseFirestore> OfflineStore(string database, DispatchQueue? queue)
    {
        FirebaseFirestore store = FirebaseFirestore.Create(ReceiverApp.Value, database);
        store.UseEmulatorWithHost(Host, Port);
        FirestoreSettings settings = store.Settings;
        settings.SslEnabled = false;
        settings.CacheSettings = new MemoryCacheSettings();
        if (queue is not null)
            settings.DispatchQueue = queue;
        store.Settings = settings;
        // Firestore's first use in the process opens its local store, which can take a while on a cold simulator.
        await store.DisableNetworkAsync().WaitAsync(TimeSpan.FromSeconds(20)).ConfigureAwait(false);
        return store;
    }

    private static bool SwitchIsSet => AppContext.TryGetSwitch(PeerlessSwitches.FullQueryFramesName, out bool set) && set;

    // The receiver tests run as an app does: nothing overridden, the switch not set.
    private static void CheckNothingForcesFrames() =>
        Check.That(PeerlessListener.QueryFramesOverride is null && !SwitchIsSet,
            $"the public overloads' frames are forced: override {PeerlessListener.QueryFramesOverride?.ToString() ?? "none"}, "
            + $"switch {(SwitchIsSet ? "set" : "not set")}");

    // What the two public query overloads ask the shim for (PeerlessListener.ResolveQueryFrames): changes-only frames
    // on an instance whose callback queue is the main queue, full frames when the app has set the switch or given
    // the instance a queue of its own, and whatever a test host's override says before either. All of them are read
    // each time, so setting and clearing them shows at the next call.
    private static async Task PublicQueryFramesAreResolved()
    {
        CheckNothingForcesFrames();
        var serial = new DispatchQueue($"{QueueLabel}.resolver-serial", concurrent: false);
        // Its blocks run on the main thread, which is all the shim could check; the resolver compares the queue itself.
        var mainTarget = new DispatchQueue($"{QueueLabel}.resolver-main-target", new DispatchQueue.Attributes(), DispatchQueue.MainQueue);
        using Query onMain = (await OfflineStore("resolver-main", null).ConfigureAwait(false)).GetCollection("items");
        using Query onSerial = (await OfflineStore("resolver-serial", serial).ConfigureAwait(false)).GetCollection("items");
        using Query onMainTarget = (await OfflineStore("resolver-main-target", mainTarget).ConfigureAwait(false)).GetCollection("items");

        void Resolves(string when, Query query, QueryFrames expected)
        {
            QueryFrames resolved = PeerlessListener.ResolveQueryFrames(query);
            Check.That(resolved == expected, $"{when}: resolved {resolved}, expected {expected}");
        }

        Resolves("the main queue", onMain, QueryFrames.Changes);
        Resolves("a serial queue of the app's own", onSerial, QueryFrames.Full);
        Resolves("a queue that targets the main queue", onMainTarget, QueryFrames.Full);
        // A limited, ordered query is asked about through its instance like any other.
        using (Query narrowed = onMain.OrderedBy("n").LimitedTo(3))
            Resolves("a narrowed query on the main queue", narrowed, QueryFrames.Changes);
        try
        {
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, true);
            Resolves("the switch set, on the main queue", onMain, QueryFrames.Full);
            Resolves("the switch set, on a serial queue", onSerial, QueryFrames.Full);

            // The override wins over the switch and over the queue.
            PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
            Resolves("the override over the switch", onMain, QueryFrames.ChangesAlways);
            Resolves("the override over the switch and a serial queue", onSerial, QueryFrames.ChangesAlways);
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, false);
            Resolves("the override over a serial queue", onSerial, QueryFrames.ChangesAlways);
            Resolves("the override over a queue that targets the main queue", onMainTarget, QueryFrames.ChangesAlways);
            PeerlessListener.QueryFramesOverride = QueryFrames.Full;
            Resolves("the override of full frames on the main queue", onMain, QueryFrames.Full);
        }
        finally
        {
            PeerlessListener.QueryFramesOverride = null;
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, false);
        }

        // A switch set to false is a switch that isn't set.
        Resolves("the switch cleared, on the main queue", onMain, QueryFrames.Changes);
        Resolves("the switch cleared, on a serial queue", onSerial, QueryFrames.Full);
        try
        {
            PeerlessListener.ResolveQueryFrames(null!);
            throw new TestFailure("a null query was resolved");
        }
        catch (ArgumentNullException)
        {
        }
    }

    // The same rule, seen from what a listener registered through a public overload then receives. With the network
    // disabled a write stays pending and shows at once: after the first, which fills an empty result and so is sent
    // in full in any mode, the second replaces the one document where it is, which a listener in changes mode gets as
    // a changes-only frame and any other in full. Decoded changes-only frames are counted for the whole process, and
    // nothing else listens meanwhile.
    //
    // The queue that targets the main queue is the case only the resolver decides: its callbacks run on the main
    // thread, so the shim would send it changes-only frames, as the last step shows by forcing them.
    private static async Task PublicListenersGetResolvedFrames()
    {
        CheckNothingForcesFrames();
        var serial = new DispatchQueue($"{QueueLabel}.listen-serial", concurrent: false);
        var mainTarget = new DispatchQueue($"{QueueLabel}.listen-main-target", new DispatchQueue.Attributes(), DispatchQueue.MainQueue);
        FirebaseFirestore onMain = await OfflineStore("listen-main", null).ConfigureAwait(false);
        FirebaseFirestore onSerial = await OfflineStore("listen-serial", serial).ConfigureAwait(false);
        FirebaseFirestore onMainTarget = await OfflineStore("listen-main-target", mainTarget).ConfigureAwait(false);

        async Task Sends(string when, FirebaseFirestore store, string collection, bool include, bool mainThread, long expected)
        {
            (long changes, int offMain) = await ChangesFramesOfPublicListener(store, collection, include).ConfigureAwait(false);
            Check.That(changes == expected, $"{when}: {changes} changes-only frames were decoded, expected {expected}");
            Check.That(mainThread ? offMain == 0 : offMain == 3,
                $"{when}: {offMain} of 3 snapshots arrived off the main thread");
        }

        await Sends("the main queue", onMain, "plain", include: false, mainThread: true, 1).ConfigureAwait(false);
        await Sends("the main queue, with metadata changes", onMain, "metadata", include: true, mainThread: true, 1).ConfigureAwait(false);
        await Sends("a serial queue of the app's own", onSerial, "plain", include: false, mainThread: false, 0).ConfigureAwait(false);
        await Sends("a queue that targets the main queue", onMainTarget, "plain", include: false, mainThread: true, 0).ConfigureAwait(false);
        await Sends("a queue that targets the main queue, with metadata changes", onMainTarget, "metadata", include: true,
            mainThread: true, 0).ConfigureAwait(false);
        try
        {
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, true);
            await Sends("the switch set, on the main queue", onMain, "switched", include: false, mainThread: true, 0).ConfigureAwait(false);
            await Sends("the switch set, with metadata changes", onMain, "switched-metadata", include: true, mainThread: true, 0)
                .ConfigureAwait(false);
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, false);
            // Read at each registration: this listener is back on changes-only frames.
            await Sends("the switch cleared again", onMain, "cleared", include: false, mainThread: true, 1).ConfigureAwait(false);

            PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
            await Sends("the override, on a queue that targets the main queue", onMainTarget, "forced", include: false,
                mainThread: true, 1).ConfigureAwait(false);
            // Off the main thread the shim sends every snapshot in full whatever it was asked for.
            await Sends("the override, on a serial queue", onSerial, "forced", include: false, mainThread: false, 0).ConfigureAwait(false);
        }
        finally
        {
            PeerlessListener.QueryFramesOverride = null;
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, false);
        }
    }

    // Listens to an empty collection through a public overload, writes one document and then writes it again, and
    // returns how many changes-only frames were decoded meanwhile and how many of the three snapshots arrived off the
    // main thread. Each snapshot is checked: every one of them is from cache, and the two after a write have it
    // pending.
    private static async Task<(long Changes, int OffMain)> ChangesFramesOfPublicListener(
        FirebaseFirestore store, string collection, bool include)
    {
        long before = QueryFrameState.TotalChangesFrames;
        var snapshots = System.Threading.Channels.Channel.CreateUnbounded<(FirestoreQuerySnapshot Snapshot, bool Main)>();
        void OnSnapshot(FirestoreQuerySnapshot snapshot) => snapshots.Writer.TryWrite((snapshot, NSThread.IsMain));
        void OnError(Exception error) => snapshots.Writer.TryComplete(error);
        using Query query = store.GetCollection(collection);
        using DocumentReference document = store.GetDocument($"{collection}/a");
        int offMain = 0;

        async Task<FirestoreQuerySnapshot> Next(string phase, FirestoreSnapshotMetadata metadata, long? n)
        {
            (FirestoreQuerySnapshot snapshot, bool main) = await snapshots.Reader.ReadAsync().AsTask()
                .WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
            if (!main)
                offMain++;
            long? found = snapshot.Documents.Count == 1 ? snapshot.Documents[0].Fields["n"].AsInteger() : null;
            Check.That(snapshot.Metadata == metadata && snapshot.Documents.Count == (n is null ? 0 : 1) && found == n,
                $"{collection} {phase}: {snapshot.Metadata} with {snapshot.Documents.Count} documents, n {found?.ToString() ?? "none"}");
            return snapshot;
        }

        using (include ? PeerlessListener.Listen(query, OnSnapshot, OnError, true) : PeerlessListener.Listen(query, OnSnapshot, OnError))
        {
            await Next("start", new(true, false), null).ConfigureAwait(false);
            // Never acknowledged: the network is disabled, so the tasks are left alone.
            _ = document.SetDataAsync(new Dictionary<object, object> { ["n"] = NSNumber.FromInt64(1) });
            await Next("first write", new(true, true), 1).ConfigureAwait(false);
            _ = document.UpdateDataAsync(new Dictionary<object, object> { ["n"] = NSNumber.FromInt64(2) });
            FirestoreQuerySnapshot last = await Next("second write", new(true, true), 2).ConfigureAwait(false);
            Check.That(last.Documents[0].Metadata == new FirestoreSnapshotMetadata(true, true),
                $"{collection}: the document has {last.Documents[0].Metadata}");
        }

        Check.That(!snapshots.Reader.TryRead(out _), $"{collection}: a snapshot nothing caused");
        return (QueryFrameState.TotalChangesFrames - before, offMain);
    }

    // A frame state follows one encoder's frames, so a second listener on it would fail at its first frame. Listen
    // refuses it up front instead, and a Listen that registers nothing leaves the state free for the next one. It
    // goes through PeerlessListener and Firestore itself, since Listen needs a real query: the network is disabled
    // first, so nothing is contacted (and the emulator address keeps even a stray attempt away from production). A
    // named app, so the default one stays unconfigured for this launch.
    private static async Task UsedFrameStateIsRefused()
    {
        App app = ReceiverApp.Value;
        using FirebaseFirestore db = FirebaseFirestore.Create(app);
        db.UseEmulatorWithHost(Host, Port);
        FirestoreSettings settings = db.Settings;
        settings.SslEnabled = false;
        db.Settings = settings;
        // Firestore's first use in the process opens its local store, which can take a while on a cold simulator.
        await db.DisableNetworkAsync().WaitAsync(TimeSpan.FromSeconds(20)).ConfigureAwait(false);
        using Query query = db.GetCollection("items");
        var state = new QueryFrameState();
        var arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IDisposable Listen(Query target, QueryFrames frames) => PeerlessListener.Listen(
            target, _ => arrived.TrySetResult(), error => arrived.TrySetException(error), observer: null,
            frames: frames, state: state);

        // Full frames keep nothing between frames, so a state passed with them would sit unused with its counters at
        // zero, as if no changes-only frame had been sent: refused, as is a mode that doesn't exist.
        Exception? unused = Record(() => Listen(query, QueryFrames.Full));
        Check.That(unused is ArgumentException { ParamName: "state" } and not ArgumentOutOfRangeException,
            $"full frames with a frame state: {unused?.ToString() ?? "no exception"}");
        Exception? unknown = Record(() => Listen(query, (QueryFrames)7));
        Check.That(unknown is ArgumentOutOfRangeException { ParamName: "frames" },
            $"an unknown frames value: {unknown?.ToString() ?? "no exception"}");

        // Firestore's own refusal, which carries the NSException it raised. Unlike Android, iOS accepts a limitToLast
        // query without an order; what it refuses is a listen on a terminated instance. That instance refuses every
        // listen, so it is a second database, which terminating cannot affect the one the rest of the test uses.
        using FirebaseFirestore stopped = FirebaseFirestore.Create(app, "refused");
        stopped.UseEmulatorWithHost(Host, Port);
        using Query terminated = stopped.GetCollection("items");
        await stopped.TerminateAsync().WaitAsync(TimeSpan.FromSeconds(15)).ConfigureAwait(false);
        Exception? refused = Record(() => Listen(terminated, QueryFrames.ChangesAlways));
        Check.That(refused is InvalidOperationException { InnerException: ObjCException },
            $"a query Firestore refuses: {refused?.ToString() ?? "no exception"}");

        // None of those registered a listener, so the state is still free: a retry has to reach Firestore again, not
        // be told the state is taken.
        Check.That(state is { Documents: null, FullFrames: 0, ChangesFrames: 0 }, "a refused Listen changed the state");
        Check.That(!arrived.Task.IsCompleted, "a Listen that registered nothing called back");
        using IDisposable first = Listen(query, QueryFrames.ChangesAlways);
        Exception? second = Record(() => Listen(query, QueryFrames.ChangesAlways));
        // Not Firestore's own refusal: there is no native exception behind it.
        Check.That(second is InvalidOperationException { InnerException: null },
            second is null
                ? "Listen accepted a frame state that already belongs to a listener"
                : $"a frame state already in use: {second}");

        // The first listener did ask the shim for changes mode. With the network disabled its first snapshot comes
        // from the local store, as a full frame carrying sequence 0. A frame from the shim's original entry point
        // carries no sequence, and the state's decoder would have failed the listener over it.
        await arrived.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);

        // A listener that did register and then stopped keeps its state: the state followed that listener's encoder.
        // Dispose waits for a callback in flight, so the state is read with nothing writing it.
        first.Dispose();
        Check.That(state is { Documents: not null, ChangesFrames: 0 } && state.FullFrames >= 1
            && state.Applied == state.FullFrames,
            $"the first listener's state has {state.FullFrames} full and {state.ChangesFrames} changes-only frames "
            + $"and expects frame {state.Applied}");
        Exception? afterStop = Record(() => Listen(query, QueryFrames.ChangesAlways));
        Check.That(afterStop is InvalidOperationException { InnerException: null },
            $"a frame state whose listener stopped: {afterStop?.ToString() ?? "no exception"}");

        // The other changes mode, through the same binding and entry point: QueryFrames.Changes, the one with the
        // back-off, which nothing else in the tests asks the shim for. The shim takes its number and answers as it
        // does for ChangesAlways, with a full frame carrying sequence 0. What the number means there, the back-off,
        // is for the compatibility suite, whose default pass listens in this mode against the emulator;
        // scripts/test-ios-shim.sh checks that each of .NET's numbers is the header's for its mode.
        var backoffState = new QueryFrameState();
        var backoffArrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using (PeerlessListener.Listen(
            query, _ => backoffArrived.TrySetResult(), error => backoffArrived.TrySetException(error), observer: null,
            frames: QueryFrames.Changes, state: backoffState))
        {
            await backoffArrived.Task.WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
        }

        Check.That(backoffState is { Documents: not null, ChangesFrames: 0 } && backoffState.FullFrames >= 1
            && backoffState.Applied == backoffState.FullFrames,
            $"the back-off mode's state has {backoffState.FullFrames} full and {backoffState.ChangesFrames} "
            + $"changes-only frames and expects frame {backoffState.Applied}");

        // The listener is disposed if Listen unexpectedly returns one, so a failed check leaves nothing registered.
        static Exception? Record(Func<IDisposable> listen)
        {
            try
            {
                listen().Dispose();
                return null;
            }
            catch (Exception exception)
            {
                return exception;
            }
        }
    }

    // On a thread of its own, which has ended by the time of the collection, so nothing left on a stack keeps the
    // target alive.
    private static T OnEndedThread<T>(Func<T> run)
    {
        T result = default!;
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                result = run();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        thread.Start();
        thread.Join();
        return failure is null ? result : throw new TestFailure(failure.ToString());
    }

    private static void CheckCollected(WeakReference target) =>
        CheckCollected(target, "the stopped receiver still keeps what its callbacks captured alive");

    private static void CheckCollected(WeakReference target, string detail)
    {
        for (int attempt = 0; attempt < 5 && target.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Check.That(!target.IsAlive, detail);
    }

    private static void CheckListenError(Exception error, int code, string message) =>
        Check.That(
            error is FirestoreListenException listen && (int)listen.Code == code && listen.Message == message,
            $"error {error.GetType().Name}: {error.Message}");

    private static void CheckScalarsSnapshot(List<FirestoreSnapshot> snapshots) =>
        Check.That(
            snapshots is [FirestoreDocumentSnapshot { Document: { Path: "fixtures/scalars", Exists: true } }],
            $"snapshots: {string.Join(", ", snapshots)}");

    // As the shim calls on_error: a NUL-terminated UTF-8 message, and a borrowed native object or 0.
    private static unsafe void RaiseError(nint context, int code, string message, nint native = 0)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(message + "\0");
        fixed (byte* text = bytes)
            FrameReceiver.OnErrorEntry(context, code, text, native);
    }

    // As the shim calls on_frame for an untimed listener: the frame's bytes, valid only during the call.
    private static unsafe void SendFrame(nint context, byte[] frame)
    {
        fixed (byte* data = frame)
            FrameReceiver.OnFrameEntry(context, data, (nuint)frame.Length, null);
    }

    // The full frame query-changes.bin applies to: query-nested.bin as frame 0 of a changes-mode listener, which is
    // the fixture followed by a sequence section (id 3, 4 bytes) holding 0. See fixtures/wire/README.md.
    private static byte[] ReadChangesBase() => [.. Fixture("query-nested.bin"), 0x03, 0x04, 0, 0, 0, 0, 0, 0, 0];

    private static byte[] Fixture(string name)
    {
        using Stream stream = typeof(ReceiverTests).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"No embedded fixture {name}.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    private static Task OnMain(Action action)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        DispatchQueue.MainQueue.DispatchAsync(() =>
        {
            try
            {
                action();
                done.SetResult();
            }
            catch (Exception exception)
            {
                done.SetException(exception);
            }
        });
        return done.Task;
    }

    // Completes once everything already posted to the main queue, and anything that posts on to queue, has run.
    private static Task Drain(DispatchQueue queue)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        DispatchQueue.MainQueue.DispatchAsync(() => queue.DispatchAsync(() => done.SetResult()));
        return done.Task.WaitAsync(DeliveryTimeout);
    }

    private static TaskCompletionSource<Delivery> NewDelivery() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Where and when an onError call ran.</summary>
    private sealed record Delivery(Exception Error, string Label, bool IsMain, bool HandleStored)
    {
        public static Delivery Now(Exception error, bool handleStored) =>
            new(error, DispatchQueue.CurrentQueueLabel ?? "", NSThread.IsMain, handleStored);
    }

    /// <summary>Stands in for the page an app's callbacks capture.</summary>
    private sealed class CallbackTarget : IFrameObserver
    {
        public FrameReceiver? DisposeInSnapshot { get; set; }

        public void OnSnapshot(FirestoreSnapshot snapshot) => DisposeInSnapshot?.Dispose();

        public void OnError(Exception error)
        {
        }

        public void Arrived(in FrameArrival arrival)
        {
        }

        public void Completed()
        {
        }

        public void Skipped()
        {
        }
    }

    private sealed class RecordingObserver : IFrameObserver
    {
        public List<FrameArrival> Arrivals { get; } = [];

        public int Completions { get; private set; }

        public int Skips { get; private set; }

        /// <summary>What it was told, in order; a test may add what else it wants placed among them.</summary>
        public List<string> Events { get; } = [];

        public void Arrived(in FrameArrival arrival)
        {
            Arrivals.Add(arrival);
            Events.Add("arrived");
        }

        public void Completed()
        {
            Completions++;
            Events.Add("completed");
        }

        public void Skipped()
        {
            Skips++;
            Events.Add("skipped");
        }
    }

    /// <summary>A receiver no shim listener holds, and the GC handle context a listen would give the shim.</summary>
    private sealed class Harness : IDisposable
    {
        private GCHandle handle;

        public Harness(
            Action<Exception> onError, Action<FirestoreSnapshot>? onSnapshot = null, IFrameObserver? observer = null)
            : this(DecodeDocument, onError, onSnapshot, observer)
        {
        }

        // A document listener's decoder: every frame of one is a snapshot the app is shown.
        private static FirestoreSnapshot DecodeDocument(ReadOnlySpan<byte> frame, out bool raised)
        {
            raised = true;
            return SnapshotDecoder.DecodeDocument(frame);
        }

        // With the decoder a listener of another kind has: a changes-mode query listener's is its QueryFrameState's.
        public Harness(
            FrameReceiver.FrameDecoder decode,
            Action<Exception> onError,
            Action<FirestoreSnapshot>? onSnapshot = null,
            IFrameObserver? observer = null)
        {
            Receiver = new FrameReceiver(
                decode,
                onSnapshot ?? (static _ => { }),
                onError,
                observer);
            handle = GCHandle.Alloc(Receiver);
            Context = GCHandle.ToIntPtr(handle);
        }

        public FrameReceiver Receiver { get; }

        public nint Context { get; }

        // Stopped first, so a native call still queued can't reach the receiver; the shim's release would free the
        // handle, and here nothing else does.
        public void Dispose()
        {
            Receiver.Dispose();
            if (handle.IsAllocated)
                handle.Free();
        }
    }
}
