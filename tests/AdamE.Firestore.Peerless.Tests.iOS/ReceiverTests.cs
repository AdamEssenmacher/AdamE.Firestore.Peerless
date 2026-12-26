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
/// with a GC handle context, and <see cref="FrameReceiver.Attach"/> as Start's last step, on real GCD queues. One
/// test, the last, goes through <see cref="PeerlessListener"/> and Firestore itself, with the network disabled.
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
        new("a changes-only frame is applied to the full frame before it", ChangesFrameFollowsFullFrame),
        new("a changes-only frame with no full frame before it fails the listener", ChangesFrameFirstFailsListener),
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
    // the call and is written again for the next frame. So both frames go through one native buffer here, overwritten
    // between the calls and after them: the result kept from the full frame must not depend on the buffer's bytes.
    // The fixture removes items/b and adds items/c at the front; items/a is not in it (fixtures/wire/README.md).
    private static unsafe Task ChangesFrameFollowsFullFrame()
    {
        byte[] full = ReadChangesBase();
        byte[] changes = Fixture("query-changes.bin");
        var state = new QueryFrameState();
        var received = new List<FirestoreSnapshot>();
        var errors = new List<Exception>();
        using var harness = new Harness(state.Decode, errors.Add, received.Add);
        harness.Receiver.Attach(static () => { }, static () => DispatchQueue.MainQueue);

        int capacity = Math.Max(full.Length, changes.Length);
        byte* native = (byte*)NativeMemory.Alloc((nuint)capacity);
        try
        {
            var buffer = new Span<byte>(native, capacity);
            full.CopyTo(buffer);
            FrameReceiver.OnFrameEntry(harness.Context, native, (nuint)full.Length, null);
            buffer.Fill(0xA5); // nothing of the full frame is left, past the shorter frame's end either
            changes.CopyTo(buffer);
            FrameReceiver.OnFrameEntry(harness.Context, native, (nuint)changes.Length, null); // same buffer, new bytes
            buffer.Fill(0xA5);
        }
        finally
        {
            NativeMemory.Free(native);
        }

        Check.That(errors.Count == 0, $"onError: {(errors.Count == 0 ? "" : errors[0].ToString())}");
        FirestoreQuerySnapshot[] snapshots = [.. received.Cast<FirestoreQuerySnapshot>()];
        Check.That(snapshots.Length == 2, $"{snapshots.Length} snapshots");
        string[] before = [.. snapshots[0].Documents.Select(document => document.Path)];
        string[] after = [.. snapshots[1].Documents.Select(document => document.Path)];
        Check.That(before is ["items/a", "items/b"], $"the full frame gave {string.Join(", ", before)}");
        Check.That(after is ["items/c", "items/a"], $"the changes-only frame gave {string.Join(", ", after)}");
        Check.That(snapshots[1].Metadata == new FirestoreSnapshotMetadata(false, false),
            $"the result's metadata is {snapshots[1].Metadata}");

        // items/a had pending writes in the full frame. Every document of a changes-only frame's result carries that
        // frame's metadata, so it is a new document around the same fields; the earlier snapshot keeps its own.
        FirestoreDocument kept = snapshots[0].Documents[0];
        FirestoreDocument rewrapped = snapshots[1].Documents[1];
        Check.That(kept.Metadata == new FirestoreSnapshotMetadata(false, true), $"items/a had {kept.Metadata}");
        Check.That(rewrapped.Metadata == new FirestoreSnapshotMetadata(false, false),
            $"items/a now has {rewrapped.Metadata}");
        Check.That(ReferenceEquals(rewrapped.Fields, kept.Fields), "items/a's fields were not kept");
        FirestoreDocument added = snapshots[1].Documents[0];
        Check.That(added.Metadata == new FirestoreSnapshotMetadata(false, false)
            && added.Fields.Count == 1 && added.Fields["n"].AsInteger() == 1, $"items/c is {added} with {added.Metadata}");

        Check.That(state is { FullFrames: 1, ChangesFrames: 1, Added: 1, Removed: 1, Moved: 0, Replaced: 0, Rewrapped: 1 },
            $"frames {state.FullFrames} full, {state.ChangesFrames} changes; {state.Added} added, " +
            $"{state.Removed} removed, {state.Moved} moved, {state.Replaced} replaced, {state.Rewrapped} rewrapped");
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

    // A frame state follows one encoder's frames, so a second listener on it would fail at its first frame. Listen
    // refuses it up front instead, and a Listen that registers nothing leaves the state free for the next one. The
    // only test here that goes through PeerlessListener and Firestore itself, since Listen needs a real query: the
    // network is disabled first, so nothing is contacted (and the emulator address keeps even a stray attempt away
    // from production). A named app, so the default one stays unconfigured for this launch.
    private static async Task UsedFrameStateIsRefused()
    {
        Check.That(PeerlessListener.QueryFramesOverride is null,
            $"the public overloads' frames are overridden with {PeerlessListener.QueryFramesOverride}");
        const string Host = "127.0.0.1";
        const int Port = 8181;
        App.Configure("receiver", new Options("1:000000000000:ios:0000000000000000", "000000000000")
        {
            ApiKey = "demo-key-not-used",
            ProjectId = "demo-peerless-receiver",
        });
        App app = App.From("receiver") ?? throw new TestFailure("the receiver app was not configured");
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
        // can't be seen with the network disabled (a write would be pending, and so sent in full in either mode);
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

        public void Arrived(in FrameArrival arrival) => Arrivals.Add(arrival);

        public void Completed() => Completions++;

        public void Skipped() => Skips++;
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
