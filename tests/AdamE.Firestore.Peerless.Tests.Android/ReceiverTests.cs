using System.Reflection;
using System.Runtime.CompilerServices;
using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using Android.OS;
using Android.Runtime;
using Java.Interop;
using Firebase;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

/// <summary>
/// The Android <see cref="FrameReceiver"/>, with real JNI peers and real loopers. Most tests call its <c>FrameSink</c>
/// methods (and <see cref="FrameReceiver.Attach"/>, as Listen's last step) from managed code, skipping the JNI
/// marshalling the shim's calls go through; the two "through JNI" tests call <c>FrameSink.onError</c> on the Java
/// side with a cause that has no managed peer yet, as the shim does.
/// </summary>
internal static class ReceiverTests
{
    public static IReadOnlyList<TestCase> All { get; } =
    [
        new("closed gate disposes an encoding failure's cause", ClosedGateDisposesEncodingCause),
        new("closed gate keeps a Firestore error's cause", ClosedGateKeepsFirestoreCause),
        new("closed gate keeps an OutOfMemoryError cause", ClosedGateKeepsOutOfMemoryCause),
        new("through JNI, closed gate disposes an encoding failure's cause", JniClosedGateDisposesEncodingCause),
        new("through JNI, closed gate keeps an OutOfMemoryError cause", JniClosedGateKeepsOutOfMemoryCause),
        new("open gate delivers an encoding failure with its live cause", OpenGateDeliversEncodingCause),
        new("open gate delivers a Firestore error with its live cause", OpenGateDeliversFirestoreCause),
        new("post runs the action on the looper's thread", PostRunsOnLooperThread),
        new("refused post drops the action and releases its wrapper", RefusedPostDropsAction),
        new("early error is removed once at Attach and delivered on main after it returns",
            EarlyErrorDeliveredOnMainAfterAttach),
        new("stop before delivery cancels an early error", StopBeforeDeliveryCancelsEarlyError),
        new("stop before attach disposes a dropped encoding failure's cause", StopBeforeAttachDisposesEncodingCause),
        new("stop before delivery disposes a dropped encoding failure's cause",
            StopBeforeDeliveryDisposesEncodingCause),
        new("stop before delivery keeps a dropped Firestore error's cause", StopBeforeDeliveryKeepsFirestoreCause),
        new("stop before attach keeps a dropped OutOfMemoryError cause", StopBeforeAttachKeepsOutOfMemoryCause),
        new("a stopped receiver lets go of its callbacks", StoppedReceiverLetsCallbacksGo),
        new("a failed receiver lets go of its callbacks", FailedReceiverLetsCallbacksGo),
        new("a receiver stopped inside onSnapshot lets go of its callbacks", SelfStoppedReceiverLetsCallbacksGo),
        new("timed frame reports its arrival before onSnapshot", TimedFrameReportsArrival),
        new("a frame after Stop is dropped and its Java array released", FrameAfterStopIsReleased),
        new("a frame with a bad length fails the listener and its Java array is released", BadLengthFrameIsReleased),
        new("direct frames are read from the current buffer and replaced ones are released", DirectFramesFollowTheBuffer),
        new("a buffer that is not direct fails the listener and is released", HeapBufferFailsListener),
        new("a direct frame outside its buffer fails the listener", DirectFrameOutsideBufferFailsListener),
        new("a buffer after Stop is released", BufferAfterStopIsReleased),
        new("a stopped changes-mode receiver lets go of its last result", StoppedReceiverLetsLastResultGo),
        new("a changes-only frame is applied to the full frame before it", ChangesFrameFollowsFullFrame),
        new("a frame that is not raised is applied and the app is not called", NotRaisedFrameIsAppliedSilently),
        new("a changes-only frame with no full frame before it fails the listener", ChangesFrameFirstFailsListener),
        new("a rejected changes-only frame stops the listener and names the switch", RejectedChangesFrameNamesTheSwitch),
        new("the public query overloads ask for changes-only frames unless the switch or the override says otherwise",
            PublicOverloadsResolveFrames),
        new("a public query listener gets changes-only frames by default and full frames with the switch",
            PublicListenerGetsChangesFrames, TimeoutSeconds: 60),
        new("a frame state is refused once a listener has it and stays free when Listen registers nothing", UsedFrameStateIsRefused, TimeoutSeconds: 30),
    ];

    private const int PermissionDenied = (int)FirestoreListenErrorCode.PermissionDenied;
    private const int EncodingFailed = -1; // any negative code is the shim's own encoding failure
    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromSeconds(5);
    private static readonly FirestoreSnapshotMetadata Settled = new(false, false);
    private static readonly FirestoreSnapshotMetadata Pending = new(false, true);

    // The tests run one after another, on whichever pool thread the one before finished on.
    private static FirebaseFirestore? offlineFirestore;

    // #51: once the gate is closed the error goes nowhere, and an encoding failure's cause is this listener's own
    // exception, so its global reference is dropped at once.
    private static Task ClosedGateDisposesEncodingCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        receiver.Stop();
        var cause = new Java.Lang.Throwable("encoder failed");

        receiver.OnError(EncodingFailed, "too big", cause, "java.lang.Throwable", codeName: null);

        Check.That(errors.Count == 0, "onError ran after Stop");
        Check.That(cause.Handle == IntPtr.Zero && !cause.PeerReference.IsValid, "the cause was not disposed");
        return Task.CompletedTask;
    }

    // Firestore hands one exception to every listener on a query, so another listener may hold this peer.
    private static Task ClosedGateKeepsFirestoreCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        receiver.Stop();
        using var cause = new Java.Lang.Throwable("shared by every listener");

        receiver.OnError(PermissionDenied, "denied", cause, "java.lang.Throwable", "PERMISSION_DENIED");

        Check.That(errors.Count == 0, "onError ran after Stop");
        CheckAlive(cause, "shared by every listener");
        return Task.CompletedTask;
    }

    // ART may throw one preallocated OutOfMemoryError on any thread, so even an encoding failure's OOM may be shared.
    private static Task ClosedGateKeepsOutOfMemoryCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        receiver.Stop();
        using var cause = new Java.Lang.OutOfMemoryError("preallocated");

        receiver.OnError(EncodingFailed, "out of memory", cause, "java.lang.OutOfMemoryError", codeName: null);

        Check.That(errors.Count == 0, "onError ran after Stop");
        CheckAlive(cause, "preallocated");
        return Task.CompletedTask;
    }

    // The OutOfMemoryError exclusion relies on marshalling giving a Java-made OOM a Java.Lang.OutOfMemoryError peer;
    // these two let JNI make the peer, then look for it by the Java object's identity.
    private static Task JniClosedGateDisposesEncodingCause()
    {
        object? peer = OnErrorThroughJni("java/lang/IllegalStateException", EncodingFailed);
        Check.That(peer is null, $"the cause's peer is still registered: {peer?.GetType().Name}");
        return Task.CompletedTask;
    }

    private static Task JniClosedGateKeepsOutOfMemoryCause()
    {
        object? peer = OnErrorThroughJni("java/lang/OutOfMemoryError", EncodingFailed);
        Check.That(peer is Java.Lang.OutOfMemoryError { Handle: not 0 },
            $"the cause's peer is {peer?.GetType().Name ?? "gone"}");
        (peer as IDisposable)?.Dispose();
        return Task.CompletedTask;
    }

    // Makes a cause of class causeClass in Java (no managed peer), calls a stopped receiver's Java onError with it,
    // and returns the managed peer still registered for that Java object afterwards, if any.
    private static object? OnErrorThroughJni(string causeClass, int code)
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        receiver.Stop();
        IntPtr type = JNIEnv.FindClass(causeClass);
        IntPtr cause = IntPtr.Zero, message = IntPtr.Zero, typeName = IntPtr.Zero, sink = IntPtr.Zero;
        try
        {
            message = JNIEnv.NewString("made in Java");
            cause = JNIEnv.NewObject(type, JNIEnv.GetMethodID(type, "<init>", "(Ljava/lang/String;)V"),
                new JValue(message));
            Check.That(PeerOf(cause) is null, "the Java-made cause already has a peer");
            typeName = JNIEnv.NewString(causeClass.Replace('/', '.'));
            sink = JNIEnv.FindClass("com/adame/firestore/peerless/FrameSink");
            IntPtr onError = JNIEnv.GetMethodID(sink, "onError",
                "(ILjava/lang/String;Ljava/lang/Throwable;Ljava/lang/String;Ljava/lang/String;)V");
            JValue noCodeName = new(IntPtr.Zero);
            JNIEnv.CallVoidMethod(receiver.Handle, onError,
                [new JValue(code), new JValue(message), new JValue(cause), new JValue(typeName), noCodeName]);
            Check.That(errors.Count == 0, "onError ran after Stop");
            return PeerOf(cause);
        }
        finally
        {
            GC.KeepAlive(receiver); // only its handle was passed on
            JNIEnv.DeleteLocalRef(cause);
            JNIEnv.DeleteLocalRef(message);
            JNIEnv.DeleteLocalRef(typeName);
            JNIEnv.DeleteGlobalRef(sink);
            JNIEnv.DeleteGlobalRef(type);
        }
    }

    private static object? PeerOf(IntPtr handle) =>
        JniEnvironment.Runtime.ValueManager.PeekPeer(new JniObjectReference(handle));

    private static Task OpenGateDeliversEncodingCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        var registration = new FakeRegistration();
        receiver.Attach(registration);
        using var cause = new Java.Lang.Throwable("encoder failed");

        receiver.OnError(EncodingFailed, "too big", cause, "java.lang.Throwable", codeName: null);

        Check.That(errors.Count == 1, $"onError ran {errors.Count} times");
        Check.That(errors[0] is PeerlessFormatException, $"got {errors[0].GetType().Name}");
        Check.That(ReferenceEquals(errors[0].InnerException, cause), "the inner exception is not the cause");
        CheckAlive(cause, "encoder failed");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
        return Task.CompletedTask;
    }

    private static Task OpenGateDeliversFirestoreCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        var registration = new FakeRegistration();
        receiver.Attach(registration);
        using var cause = new Java.Lang.Throwable("denied by rules");

        receiver.OnError(PermissionDenied, "denied", cause, "java.lang.Throwable", "PERMISSION_DENIED");

        Check.That(errors.Count == 1, $"onError ran {errors.Count} times");
        Check.That(errors[0] is FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied },
            $"got {errors[0]}");
        Check.That(ReferenceEquals(errors[0].InnerException, cause), "the inner exception is not the cause");
        CheckAlive(cause, "denied by rules");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
        return Task.CompletedTask;
    }

    private static async Task PostRunsOnLooperThread()
    {
        using var thread = new HandlerThread("peerless-tests-post");
        thread.Start();
        try
        {
            Looper looper = thread.Looper ?? throw new TestFailure("the HandlerThread has no looper");
            var ran = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            Action action = () => ran.TrySetResult(ReferenceEquals(Looper.MyLooper(), looper));

            FrameReceiver.PostToLooper(looper, action);

            bool onLooper = await ran.Task.WaitAsync(DeliveryTimeout).ConfigureAwait(false);
            Check.That(onLooper, "the action ran off the looper's thread");
        }
        finally
        {
            thread.QuitSafely();
        }
    }

    // The main looper can't quit in a running app, so a quit HandlerThread's looper stands in for it.
    private static async Task RefusedPostDropsAction()
    {
        using var thread = new HandlerThread("peerless-tests-quit");
        thread.Start();
        Looper looper = thread.Looper ?? throw new TestFailure("the HandlerThread has no looper");
        thread.Quit();
        thread.Join();
        int runs = 0;
        Action action = () => Interlocked.Increment(ref runs);

        FrameReceiver.PostToLooper(looper, action); // throwing here fails the test

        // Give an action rerouted elsewhere (the main looper, the thread pool) its chance to run before counting.
        await OnMain(static () => { }).ConfigureAwait(false);
        await Task.Delay(100).ConfigureAwait(false);
        Check.That(Volatile.Read(ref runs) == 0, "the refused action ran");
        // Handler.Post(Action) records its Java wrapper in RunnableImplementor's table and, when refused, disposes
        // the wrapper but leaves the entry; only RemoveCallbacks removes it. Reflection on Mono.Android internals, so
        // a change there fails loudly rather than leaving the check silently off.
        Check.That(!WrapperRecorded(action), "the refused action's wrapper is still in RunnableImplementor's table");
    }

    // #54 part 2: an error before Attach is removed at Attach and delivered on the main thread, after Attach returns
    // to a main-thread caller, so Listen's handle is stored first.
    private static async Task EarlyErrorDeliveredOnMainAfterAttach()
    {
        var attachReturned = new StrongBox<bool>();
        var delivered = new TaskCompletionSource<(Exception Error, bool OnMain, bool AfterAttach)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        FrameReceiver receiver = NewReceiver(error => delivered.TrySetResult(
            (error, Looper.MyLooper() == Looper.MainLooper, Volatile.Read(ref attachReturned.Value))));
        var registration = new FakeRegistration();

        receiver.OnError(PermissionDenied, "denied", cause: null, causeType: null, "PERMISSION_DENIED");
        Check.That(!delivered.Task.IsCompleted, "onError ran before Attach");
        int removesAtAttach = -1;
        await OnMain(() =>
        {
            receiver.Attach(registration);
            removesAtAttach = registration.Removes;
            // As a caller storing Listen's handle.
            Volatile.Write(ref attachReturned.Value, true);
        }).ConfigureAwait(false);

        (Exception error, bool onMain, bool afterAttach) =
            await delivered.Task.WaitAsync(DeliveryTimeout).ConfigureAwait(false);
        Check.That(removesAtAttach == 1, $"removed {removesAtAttach} times by the time Attach returned");
        Check.That(onMain, "onError ran off the main thread");
        Check.That(afterAttach, "onError ran before Attach returned");
        Check.That(error is FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied }, $"got {error}");
        await OnMain(static () => { }).ConfigureAwait(false);
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
    }

    private static async Task StopBeforeDeliveryCancelsEarlyError()
    {
        int delivered = 0;
        FrameReceiver receiver = NewReceiver(_ => Interlocked.Increment(ref delivered));
        var registration = new FakeRegistration();

        receiver.OnError(PermissionDenied, "denied", cause: null, causeType: null, "PERMISSION_DENIED");
        await OnMain(() =>
        {
            receiver.Attach(registration);
            receiver.Stop(); // before the main looper reaches the posted delivery
        }).ConfigureAwait(false);
        // The main looper runs posts in order, so once this one has run the delivery has had its turn.
        await OnMain(static () => { }).ConfigureAwait(false);

        Check.That(Volatile.Read(ref delivered) == 0, "onError ran after Stop");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
    }

    // #52: an early error that Stop drops undelivered (Attach threw and Register stopped, or Listen failed and
    // Abandon stopped) releases an encoding failure's cause, as the closed gate does.
    private static Task StopBeforeAttachDisposesEncodingCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        var cause = new Java.Lang.Throwable("encoder failed");

        receiver.OnError(EncodingFailed, "too big", cause, "java.lang.Throwable", codeName: null);
        CheckAlive(cause, "encoder failed"); // held for delivery after Attach
        receiver.Stop();

        Check.That(errors.Count == 0, "onError ran after Stop");
        Check.That(cause.Handle == IntPtr.Zero && !cause.PeerReference.IsValid, "the cause was not disposed");
        return Task.CompletedTask;
    }

    // The app disposed its handle before the main looper reached the posted delivery.
    private static async Task StopBeforeDeliveryDisposesEncodingCause()
    {
        var errors = new List<Exception>();
        var cause = new Java.Lang.Throwable("encoder failed");
        await StopBeforeDelivery(errors, EncodingFailed, cause).ConfigureAwait(false);

        Check.That(errors.Count == 0, "onError ran after Stop");
        Check.That(cause.Handle == IntPtr.Zero && !cause.PeerReference.IsValid, "the cause was not disposed");
    }

    // Firestore hands one exception to every listener on a query, so dropping it must not dispose the shared peer.
    private static async Task StopBeforeDeliveryKeepsFirestoreCause()
    {
        var errors = new List<Exception>();
        using var cause = new Java.Lang.Throwable("shared by every listener");
        await StopBeforeDelivery(errors, PermissionDenied, cause).ConfigureAwait(false);

        Check.That(errors.Count == 0, "onError ran after Stop");
        CheckAlive(cause, "shared by every listener");
    }

    private static Task StopBeforeAttachKeepsOutOfMemoryCause()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        using var cause = new Java.Lang.OutOfMemoryError("preallocated");

        receiver.OnError(EncodingFailed, "out of memory", cause, "java.lang.OutOfMemoryError", codeName: null);
        receiver.Stop();

        Check.That(errors.Count == 0, "onError ran after Stop");
        CheckAlive(cause, "preallocated");
        return Task.CompletedTask;
    }

    // An early error, then Attach and Stop on main before the posted delivery has its turn, then that turn.
    private static async Task StopBeforeDelivery(List<Exception> errors, int code, Java.Lang.Throwable cause)
    {
        FrameReceiver receiver = NewReceiver(errors.Add);
        var registration = new FakeRegistration();
        receiver.OnError(code, "early", cause, "java.lang.Throwable", code < 0 ? null : "PERMISSION_DENIED");
        await OnMain(() =>
        {
            receiver.Attach(registration);
            receiver.Stop();
        }).ConfigureAwait(false);
        await OnMain(static () => { }).ConfigureAwait(false);
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
    }

    // The app can keep its handle, and so the receiver, long after the listener ended. What onSnapshot and onError
    // captured must not stay with it.
    private static Task StoppedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        stopInSnapshot: false, static receiver => receiver.Stop());

    private static Task FailedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        stopInSnapshot: false,
        static receiver => receiver.OnError(
            PermissionDenied, "denied", cause: null, causeType: null, "PERMISSION_DENIED"));

    private static Task SelfStoppedReceiverLetsCallbacksGo() => EndedReceiverLetsCallbacksGo(
        stopInSnapshot: true,
        static receiver =>
        {
            byte[] frame = ReadFixture("document-scalars.bin");
            receiver.OnTimedFrame(NewJavaFrame(frame), frame.Length, 11, 22, 33, 44);
        });

    private static Task EndedReceiverLetsCallbacksGo(bool stopInSnapshot, Action<FrameReceiver> end)
    {
        (FrameReceiver receiver, WeakReference target) = OnEndedThread(() =>
        {
            // One target behind both callbacks and the observer, so it goes only once all three are let go.
            var target = new CallbackTarget();
            var receiver = new FrameReceiver(
                DecodeDocument, target.OnSnapshot, target.OnError, target);
            if (stopInSnapshot)
                target.StopInSnapshot = receiver;
            receiver.Attach(new FakeRegistration());
            end(receiver);
            return (receiver, new WeakReference(target));
        });

        CheckCollected(target);
        GC.KeepAlive(receiver);
        return Task.CompletedTask;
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

    // The Android side of #38: a timed frame's arrival reaches the observer, with the shim's timings, before
    // onSnapshot; nothing is looked up through a handle that may not be stored yet.
    private static Task TimedFrameReportsArrival()
    {
        byte[] frame = ReadFixture("document-scalars.bin");
        var observer = new RecordingObserver();
        bool arrivedFirst = false;
        var snapshots = new List<FirestoreSnapshot>();
        var receiver = new FrameReceiver(
            DecodeDocument,
            snapshot =>
            {
                arrivedFirst = observer.Arrivals.Count == 1;
                snapshots.Add(snapshot);
            },
            error => throw new TestFailure($"onError: {error}"),
            observer);

        // As the shim sends it in byte-array delivery: a Java byte[], which the receiver copies and then releases.
        Java.Lang.Object javaFrame = NewJavaFrame(frame);
        receiver.OnTimedFrame(javaFrame, frame.Length, 11, 22, 33, 44);
        Check.That(javaFrame.Handle == IntPtr.Zero, "the receiver kept the Java frame's reference");

        Check.That(snapshots.Count == 1, $"{snapshots.Count} snapshots");
        Check.That(arrivedFirst, "onSnapshot ran before the arrival was observed");
        Check.That(observer.Arrivals.Count == 1, $"{observer.Arrivals.Count} arrivals");
        FrameArrival arrival = observer.Arrivals[0];
        Check.That(arrival is { StartNanos: 11, StartCpuNanos: 22, EncodeNanos: 33, EncodeCpuNanos: 44 }
            && arrival.Length == frame.Length && arrival.ArrivedTimestamp != 0, $"arrival {arrival}");
        Check.That(observer.Completions == 1, $"{observer.Completions} completions");
        receiver.Stop();
        return Task.CompletedTask;
    }

    // The gate turns the frame away, so Deliver itself has to release it.
    private static Task FrameAfterStopIsReleased()
    {
        FrameReceiver receiver = NewReceiver(static error => throw new TestFailure($"onError: {error}"));
        receiver.Stop();
        Java.Lang.Object javaFrame = NewJavaFrame(ReadFixture("document-scalars.bin"));
        receiver.OnFrame(javaFrame, 1);
        Check.That(javaFrame.Handle == IntPtr.Zero, "the receiver kept the Java frame's reference");
        return Task.CompletedTask;
    }

    // Both ways a length can be wrong, each on its own listener, since the first failure stops one.
    private static Task BadLengthFrameIsReleased()
    {
        byte[] frame = ReadFixture("document-scalars.bin");
        foreach (int length in (int[])[-1, frame.Length + 1])
        {
            var errors = new List<Exception>();
            FrameReceiver receiver = NewReceiver(errors.Add);
            receiver.Attach(new FakeRegistration());
            Java.Lang.Object javaFrame = NewJavaFrame(frame);
            receiver.OnFrame(javaFrame, length);
            Check.That(errors is [PeerlessFormatException], $"length {length}: errors {string.Join("; ", errors)}");
            Check.That(javaFrame.Handle == IntPtr.Zero, $"length {length}: the Java frame's reference was kept");
            receiver.Stop();
        }

        return Task.CompletedTask;
    }

    // Production delivery: the frame is in the last buffer passed to OnBuffer, and OnFrame gets no array. The shim
    // reuses a buffer for later frames and replaces it to grow or shrink.
    private static Task DirectFramesFollowTheBuffer()
    {
        byte[] scalars = ReadFixture("document-scalars.bin");
        byte[] cachedCopy = MarkedFromCache(scalars);
        var snapshots = new List<FirestoreDocumentSnapshot>();
        var receiver = new FrameReceiver(
            DecodeDocument,
            snapshot => snapshots.Add((FirestoreDocumentSnapshot)snapshot),
            error => throw new TestFailure($"onError: {error}"),
            observer: null);
        receiver.Attach(new FakeRegistration());

        Java.Nio.ByteBuffer first = DirectBuffer(scalars, scalars.Length);
        receiver.OnBuffer(first);
        receiver.OnFrame(null, scalars.Length);
        first.Clear();
        first.Put(cachedCopy);
        receiver.OnFrame(null, cachedCopy.Length); // same buffer, new bytes
        Check.That(first.Handle != IntPtr.Zero, "the buffer in use was released");

        Java.Nio.ByteBuffer second = DirectBuffer(scalars, scalars.Length * 2);
        receiver.OnBuffer(second);
        Check.That(first.Handle == IntPtr.Zero, "the replaced buffer's reference was kept");
        receiver.OnFrame(null, scalars.Length);

        bool[] fromCache = [.. snapshots.Select(snapshot => snapshot.Metadata.IsFromCache)];
        Check.That(fromCache is [false, true, false], $"snapshots from cache: {string.Join(", ", fromCache)}");
        Check.That(snapshots[0].Document.Fields.Equals(snapshots[2].Document.Fields), "the fields differ");
        receiver.Stop();
        Check.That(second.Handle == IntPtr.Zero, "Stop kept the buffer's reference");
        return Task.CompletedTask;
    }

    // The same document, from the cache. The metadata section comes first, so its flags byte follows the 8-byte header,
    // the section's id and its 4-byte length (docs/wire-format.md).
    private static byte[] MarkedFromCache(byte[] frame)
    {
        byte[] copy = [.. frame];
        copy[8 + 1 + 4] |= 0x01;
        return copy;
    }

    private static Task HeapBufferFailsListener()
    {
        var errors = new List<Exception>();
        FrameReceiver receiver = NewReceiver(errors.Add);
        var registration = new FakeRegistration();
        receiver.Attach(registration);
        Java.Nio.ByteBuffer heap = Java.Nio.ByteBuffer.Allocate(64) ?? throw new TestFailure("no buffer");
        receiver.OnBuffer(heap);
        Check.That(errors is [PeerlessFormatException], $"errors {string.Join("; ", errors)}");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
        Check.That(heap.Handle == IntPtr.Zero, "the refused buffer's reference was kept");
        receiver.Stop();
        return Task.CompletedTask;
    }

    private static Task DirectFrameOutsideBufferFailsListener()
    {
        byte[] frame = ReadFixture("document-scalars.bin");
        foreach (int length in (int[])[-1, frame.Length + 1])
        {
            var errors = new List<Exception>();
            FrameReceiver receiver = NewReceiver(errors.Add);
            receiver.Attach(new FakeRegistration());
            Java.Nio.ByteBuffer buffer = DirectBuffer(frame, frame.Length);
            receiver.OnBuffer(buffer);
            receiver.OnFrame(null, length);
            Check.That(errors is [PeerlessFormatException], $"length {length}: errors {string.Join("; ", errors)}");
            Check.That(buffer.Handle == IntPtr.Zero, $"length {length}: the failed listener kept its buffer");
        }

        return Task.CompletedTask;
    }

    private static Task BufferAfterStopIsReleased()
    {
        FrameReceiver receiver = NewReceiver(static error => throw new TestFailure($"onError: {error}"));
        receiver.Stop();
        Java.Nio.ByteBuffer buffer = DirectBuffer([], 64);
        receiver.OnBuffer(buffer);
        Check.That(buffer.Handle == IntPtr.Zero, "the buffer's reference was kept");
        return Task.CompletedTask;
    }

    // In changes mode the decoder is a QueryFrameState's, which holds the listener's last result so the next frame can
    // be applied to it. A handle kept after the listener ended must not keep that result alive either.
    private static Task StoppedReceiverLetsLastResultGo()
    {
        (FrameReceiver receiver, WeakReference lastResult, WeakReference frameState) = OnEndedThread(() =>
        {
            var state = new QueryFrameState();
            var receiver = new FrameReceiver(
                state.Decode,
                static _ => { },
                static error => throw new TestFailure($"onError: {error}"),
                observer: null);
            receiver.Attach(new FakeRegistration());
            byte[] full = ReadChangesBase();
            receiver.OnFrame(NewJavaFrame(full), full.Length);
            FirestoreDocument[] documents = state.Documents ?? throw new TestFailure("the state kept no result");
            Check.That(documents.Length == 2, $"the state kept {documents.Length} documents");
            receiver.Stop();
            return (receiver, new WeakReference(documents), new WeakReference(state));
        });

        CheckCollected(lastResult, "the stopped receiver still keeps its last result alive");
        CheckCollected(frameState, "the stopped receiver still keeps its frame state alive");
        GC.KeepAlive(receiver);
        return Task.CompletedTask;
    }

    // Production delivery in changes mode: both frames arrive in the one direct buffer the shim reuses, so the result
    // kept from the full frame must not depend on the buffer's bytes once the changes-only frame has overwritten them.
    // The fixture removes items/b and adds items/c at the front; items/a is not in it (fixtures/wire/README.md).
    private static Task ChangesFrameFollowsFullFrame()
    {
        byte[] full = ReadChangesBase();
        byte[] changes = ReadFixture("query-changes.bin");
        var state = new QueryFrameState();
        var snapshots = new List<FirestoreQuerySnapshot>();
        var receiver = new FrameReceiver(
            state.Decode,
            snapshot => snapshots.Add((FirestoreQuerySnapshot)snapshot),
            error => throw new TestFailure($"onError: {error}"),
            observer: null);
        receiver.Attach(new FakeRegistration());

        Java.Nio.ByteBuffer buffer = DirectBuffer(full, full.Length);
        receiver.OnBuffer(buffer);
        receiver.OnFrame(null, full.Length);
        buffer.Clear();
        buffer.Put(changes);
        receiver.OnFrame(null, changes.Length); // same buffer, new bytes

        Check.That(snapshots.Count == 2, $"{snapshots.Count} snapshots");
        string[] before = [.. snapshots[0].Documents.Select(document => document.Path)];
        string[] after = [.. snapshots[1].Documents.Select(document => document.Path)];
        Check.That(before is ["items/a", "items/b"], $"the full frame gave {string.Join(", ", before)}");
        Check.That(after is ["items/c", "items/a"], $"the changes-only frame gave {string.Join(", ", after)}");
        // The result has pending writes because items/a, which the frame doesn't carry, still has them.
        Check.That(snapshots[1].Metadata == Pending, $"the result's metadata is {snapshots[1].Metadata}");

        // A document a changes-only frame doesn't carry keeps its own pending writes, and the result comes from where
        // the last one did, so items/a is the very object the full frame's snapshot has.
        FirestoreDocument kept = snapshots[0].Documents[0];
        Check.That(kept.Metadata == Pending, $"items/a had {kept.Metadata}");
        Check.That(ReferenceEquals(snapshots[1].Documents[1], kept), "items/a is not the document the full frame gave");
        FirestoreDocument added = snapshots[1].Documents[0];
        Check.That(added.Metadata == Settled && added.Fields.Count == 1 && added.Fields["n"].AsInteger() == 1,
            $"items/c is {added} with {added.Metadata}");

        Check.That(state is { FullFrames: 1, ChangesFrames: 1, NotRaisedFrames: 0, Added: 1, Removed: 1, Moved: 0, Replaced: 0, Rewrapped: 0 },
            $"frames {Counted(state)}");
        receiver.Stop();
        Check.That(buffer.Handle == IntPtr.Zero, "Stop kept the buffer's reference");
        return Task.CompletedTask;
    }

    // The three fixtures as one listener's frames 0, 1 and 2, timed, through the one direct buffer. The second is a
    // snapshot the app is shown. The third is one it isn't (the app wrote a value Firestore compares as equal, so to
    // a listener without metadata changes nothing happened): the receiver decodes it, so the state has the result
    // the next frame builds on, and calls neither onSnapshot nor the observer's Completed.
    private static Task NotRaisedFrameIsAppliedSilently()
    {
        byte[][] frames = [ReadChangesBase(), ReadFixture("query-changes.bin"), ReadFixture("query-changes-not-raised.bin")];
        var state = new QueryFrameState();
        var observer = new RecordingObserver();
        var snapshots = new List<FirestoreQuerySnapshot>();
        var receiver = new FrameReceiver(
            state.Decode,
            snapshot => snapshots.Add((FirestoreQuerySnapshot)snapshot),
            error => throw new TestFailure($"onError: {error}"),
            observer);
        var registration = new FakeRegistration();
        receiver.Attach(registration);

        Java.Nio.ByteBuffer buffer = DirectBuffer([], frames.Max(frame => frame.Length));
        receiver.OnBuffer(buffer);
        for (int index = 0; index < frames.Length; index++)
        {
            buffer.Clear();
            buffer.Put(frames[index]);
            receiver.OnTimedFrame(null, frames[index].Length, 1, 2, 3, 4);
            // Each frame is reported once it arrives, and then ends in one of the two: the third in Skipped.
            (int completions, int skips) = index < 2 ? (index + 1, 0) : (2, 1);
            Check.That(observer.Arrivals.Count == index + 1 && observer.Completions == completions && observer.Skips == skips,
                $"after frame {index}: {observer.Arrivals.Count} arrivals, {observer.Completions} completions, {observer.Skips} skips");
            Check.That(snapshots.Count == Math.Min(index + 1, 2), $"after frame {index}: {snapshots.Count} snapshots");
        }

        Check.That(registration.Removes == 0, "the listener was stopped");
        FirestoreQuerySnapshot raised = snapshots[1];
        Check.That(raised.Metadata == Pending && raised.Documents.Select(document => document.Path).SequenceEqual(["items/c", "items/a"]),
            $"the raised frame gave {string.Join(", ", raised.Documents.Select(document => document.Path))} with {raised.Metadata}");

        // The snapshot the app has is untouched: its items/c is still the settled integer.
        Check.That(raised.Documents[0].Metadata == Settled && raised.Documents[0].Fields["n"].AsInteger() == 1,
            $"the raised snapshot's items/c is now {raised.Documents[0]} with {raised.Documents[0].Metadata}");

        // The result the state keeps is the third frame's: items/c is the document it carried, a pending double, and
        // items/a, which neither changes-only frame carried, is still the object the full frame gave.
        FirestoreDocument[] kept = state.Documents ?? throw new TestFailure("the state kept no result");
        Check.That(kept.Select(document => document.Path).SequenceEqual(["items/c", "items/a"]),
            $"the state keeps {string.Join(", ", kept.Select(document => document.Path))}");
        Check.That(!ReferenceEquals(kept[0], raised.Documents[0]) && kept[0].Metadata == Pending
            && kept[0].Fields["n"].Kind == FirestoreValueKind.Double && kept[0].Fields["n"].AsDouble() == 1.0,
            $"the state's items/c is {kept[0]} with {kept[0].Metadata}");
        Check.That(ReferenceEquals(kept[1], raised.Documents[1]) && ReferenceEquals(kept[1], snapshots[0].Documents[0])
            && kept[1].Metadata == Pending, "the state's items/a is not the document the full frame gave");
        Check.That(state is { FullFrames: 1, ChangesFrames: 2, NotRaisedFrames: 1, Added: 1, Removed: 1, Moved: 0, Replaced: 1, Rewrapped: 0, Applied: 3, PendingDocuments: 2 },
            $"frames {Counted(state)}; {state.Applied} applied, {state.PendingDocuments} pending documents");
        receiver.Stop();
        return Task.CompletedTask;
    }

    // A listener's first frame is always full. A changes-only frame with nothing to apply it to cannot be decoded, so
    // it fails the listener like any other bad frame, and leaves the state as it was.
    private static Task ChangesFrameFirstFailsListener()
    {
        byte[] changes = ReadFixture("query-changes.bin");
        var state = new QueryFrameState();
        var errors = new List<Exception>();
        int snapshots = 0;
        var receiver = new FrameReceiver(state.Decode, _ => snapshots++, errors.Add, observer: null);
        var registration = new FakeRegistration();
        receiver.Attach(registration);

        Java.Lang.Object javaFrame = NewJavaFrame(changes);
        receiver.OnFrame(javaFrame, changes.Length);

        Check.That(errors is [PeerlessFormatException], $"errors {string.Join("; ", errors)}");
        CheckNamesTheSwitch(errors[0]);
        Check.That(snapshots == 0, $"{snapshots} snapshots");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
        Check.That(javaFrame.Handle == IntPtr.Zero, "the receiver kept the Java frame's reference");
        Check.That(state is { Documents: null, FullFrames: 0, ChangesFrames: 0 }, "the rejected frame changed the state");

        // The listener has stopped, so the full frame that would have put a live one right is turned away.
        byte[] full = ReadChangesBase();
        Java.Lang.Object late = NewJavaFrame(full);
        receiver.OnFrame(late, full.Length);
        Check.That(snapshots == 0 && errors.Count == 1, $"after the failure: {snapshots} snapshots, {errors.Count} errors");
        Check.That(state is { Documents: null, FullFrames: 0 }, "a frame after the failure changed the state");
        Check.That(late.Handle == IntPtr.Zero, "the receiver kept the late Java frame's reference");
        receiver.Stop();
        return Task.CompletedTask;
    }

    // A changes-only frame that doesn't follow the last one applied (here frame 2 straight after frame 0, as if frame
    // 1 was lost) is refused, and the listener stops: an app that never asked for changes-only frames gets an error
    // on a listener that was working. So the message has to say what happened, that listening again recovers, and
    // which switch turns changes-only frames off. The result the state kept is as it was.
    private static Task RejectedChangesFrameNamesTheSwitch()
    {
        byte[] full = ReadChangesBase();
        byte[] skipped = ReadFixture("query-changes-not-raised.bin");
        var state = new QueryFrameState();
        var observer = new RecordingObserver();
        var errors = new List<Exception>();
        var snapshots = new List<FirestoreQuerySnapshot>();
        var receiver = new FrameReceiver(state.Decode, snapshot => snapshots.Add((FirestoreQuerySnapshot)snapshot), errors.Add, observer);
        var registration = new FakeRegistration();
        receiver.Attach(registration);

        receiver.OnTimedFrame(NewJavaFrame(full), full.Length, 1, 2, 3, 4);
        FirestoreDocument[] kept = state.Documents ?? throw new TestFailure("the state kept no result");
        Java.Lang.Object javaFrame = NewJavaFrame(skipped);
        receiver.OnTimedFrame(javaFrame, skipped.Length, 1, 2, 3, 4);

        Check.That(errors is [PeerlessFormatException], $"errors {string.Join("; ", errors)}");
        CheckNamesTheSwitch(errors[0]);
        Check.That(errors[0].Message.Contains("frame 1 is expected", StringComparison.Ordinal), $"the message is: {errors[0].Message}");
        Check.That(snapshots.Count == 1, $"{snapshots.Count} snapshots");
        Check.That(registration.Removes == 1, $"removed {registration.Removes} times");
        Check.That(javaFrame.Handle == IntPtr.Zero, "the receiver kept the Java frame's reference");
        // The rejected frame arrived, and ended in neither of the two a decoded frame ends in.
        Check.That(observer is { Arrivals.Count: 2, Completions: 1, Skips: 0 },
            $"{observer.Arrivals.Count} arrivals, {observer.Completions} completions, {observer.Skips} skips");
        Check.That(ReferenceEquals(state.Documents, kept) && state is { FullFrames: 1, ChangesFrames: 0, NotRaisedFrames: 0, Applied: 1 },
            $"the rejected frame changed the state: {Counted(state)}; {state.Applied} applied");
        receiver.Stop();
        return Task.CompletedTask;
    }

    // What an app must be able to read in the error of a listener a changes-only frame stopped.
    private static void CheckNamesTheSwitch(Exception error)
    {
        Check.That(error.Message.Contains("A changes-only frame could not be applied", StringComparison.Ordinal)
            && error.Message.Contains("Listening again recovers.", StringComparison.Ordinal)
            && error.Message.Contains($"set the AppContext switch {FramesPasses.FullQueryFramesSwitch} to true", StringComparison.Ordinal),
            $"the message is: {error.Message}");
    }

    // What the public query overloads ask the shim for is decided each time one registers a listener: changes-only
    // frames with the back-off unless the app's switch says full frames, and the tests' override before either.
    private static Task PublicOverloadsResolveFrames()
    {
        Check.That(PeerlessListener.QueryFramesOverride is null && !SwitchIsSet(),
            "the receiver tests must be launched with neither the switch nor the override set");
        try
        {
            Check.That(PeerlessListener.ResolveQueryFrames() == QueryFrames.Changes, $"by default: {PeerlessListener.ResolveQueryFrames()}");
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, true);
            Check.That(PeerlessListener.ResolveQueryFrames() == QueryFrames.Full, $"with the switch: {PeerlessListener.ResolveQueryFrames()}");
            foreach (QueryFrames frames in (QueryFrames[])[QueryFrames.ChangesAlways, QueryFrames.Changes, QueryFrames.Full])
            {
                PeerlessListener.QueryFramesOverride = frames;
                Check.That(PeerlessListener.ResolveQueryFrames() == frames,
                    $"with the switch and the override {frames}: {PeerlessListener.ResolveQueryFrames()}");
            }

            PeerlessListener.QueryFramesOverride = null;
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, false);
            Check.That(PeerlessListener.ResolveQueryFrames() == QueryFrames.Changes,
                $"with the switch set to false: {PeerlessListener.ResolveQueryFrames()}");
            PeerlessListener.QueryFramesOverride = QueryFrames.Full;
            Check.That(PeerlessListener.ResolveQueryFrames() == QueryFrames.Full,
                $"with the override Full and no switch: {PeerlessListener.ResolveQueryFrames()}");
        }
        finally
        {
            PeerlessListener.QueryFramesOverride = null;
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, false);
        }

        return Task.CompletedTask;
    }

    private static bool SwitchIsSet() => AppContext.TryGetSwitch(FramesPasses.FullQueryFramesSwitch, out bool enabled) && enabled;

    // The resolver's answer reaching the shim, through Firestore itself: with the network disabled a collection grows
    // by the device's own writes, one document at a time, and from the third snapshot on a listener in changes mode
    // is sent a changes-only frame (the first two are full: there is nothing to build on, and then a result that
    // grew from nothing). The frames a listener was sent show in the process's count of changes-only frames decoded,
    // so nothing else may be listening meanwhile. Both public query overloads, by default, with the switch, and with
    // the override on top of the switch; then the internal overload with each kind of frames named.
    private static async Task PublicListenerGetsChangesFrames()
    {
        FirebaseFirestore db = await OfflineFirestore().ConfigureAwait(false);
        Check.That(PeerlessListener.QueryFramesOverride is null && !SwitchIsSet(),
            "the receiver tests must be launched with neither the switch nor the override set");
        int runs = 0;

        // Returns how many changes-only frames the listener was sent for its five snapshots: none, then one document
        // more each time.
        async Task<long> Frames(string name, Func<Query, Action<FirestoreQuerySnapshot>, Action<Exception>, IDisposable> listen)
        {
            using CollectionReference collection = db.Collection($"public-{++runs}");
            var snapshots = System.Threading.Channels.Channel.CreateUnbounded<FirestoreQuerySnapshot>();
            long before = QueryFrameState.TotalChangesFrames;
            long notRaised = QueryFrameState.TotalNotRaisedFrames;
            using IDisposable listener = listen(collection, snapshot => snapshots.Writer.TryWrite(snapshot),
                error => snapshots.Writer.TryComplete(error));
            for (int count = 0; count <= 4; count++)
            {
                if (count > 0)
                {
                    // Never accepted, with the network off: the write is the device's own and stays pending.
                    using var fields = new Java.Util.HashMap();
                    fields.Put(new Java.Lang.String("n"), Java.Lang.Long.ValueOf(count));
                    _ = collection.Document($"d{count}").Set(fields);
                }

                FirestoreQuerySnapshot snapshot;
                try
                {
                    snapshot = await snapshots.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10)).ConfigureAwait(false);
                }
                catch (Exception error)
                {
                    throw new TestFailure($"{name}: no snapshot with {count} documents: {error}");
                }

                Check.That(snapshot.Documents.Count == count && snapshot.Metadata == new FirestoreSnapshotMetadata(true, count > 0)
                    && snapshot.Documents.Select(document => document.Fields["n"].AsInteger()).SequenceEqual(Enumerable.Range(1, count).Select(n => (long)n)),
                    $"{name}: snapshot {count} has {snapshot.Documents.Count} documents with {snapshot.Metadata}");
            }

            listener.Dispose();
            Check.That(!snapshots.Reader.TryRead(out _), $"{name}: the listener was shown a sixth snapshot");
            Check.That(QueryFrameState.TotalNotRaisedFrames == notRaised, $"{name}: a frame was not raised");
            return QueryFrameState.TotalChangesFrames - before;
        }

        static IDisposable Plain(Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError) =>
            PeerlessListener.Listen(query, onSnapshot, onError);
        static IDisposable WithMetadata(Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError) =>
            PeerlessListener.Listen(query, onSnapshot, onError, includeMetadataChanges: true);
        static Func<Query, Action<FirestoreQuerySnapshot>, Action<Exception>, IDisposable> Asking(QueryFrames frames) =>
            (query, onSnapshot, onError) => PeerlessListener.Listen(
                query, onSnapshot, onError, FrameDelivery.DirectBuffer, observer: null, frames: frames);

        // Of the five snapshots the last three are changes-only frames: one added document each.
        async Task Expect(string name, Func<Query, Action<FirestoreQuerySnapshot>, Action<Exception>, IDisposable> listen, long expected)
        {
            long frames = await Frames(name, listen).ConfigureAwait(false);
            Check.That(frames == expected, $"{name}: {frames} changes-only frames were decoded, expected {expected}");
        }

        try
        {
            await Expect("by default", Plain, 3).ConfigureAwait(false);
            await Expect("by default, with metadata changes", WithMetadata, 3).ConfigureAwait(false);
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, true);
            await Expect("with the switch", Plain, 0).ConfigureAwait(false);
            await Expect("with the switch, with metadata changes", WithMetadata, 0).ConfigureAwait(false);
            PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
            await Expect("with the switch and the override", Plain, 3).ConfigureAwait(false);
            await Expect("with the switch and the override, with metadata changes", WithMetadata, 3).ConfigureAwait(false);
            PeerlessListener.QueryFramesOverride = QueryFrames.Full;
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, false);
            await Expect("with the override for full frames", Plain, 0).ConfigureAwait(false);
        }
        finally
        {
            PeerlessListener.QueryFramesOverride = null;
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, false);
        }

        // The internal overload, which the harnesses use, sends what it is asked for whatever the switch says.
        AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, true);
        try
        {
            await Expect("asked for full frames", Asking(QueryFrames.Full), 0).ConfigureAwait(false);
            await Expect("asked for changes-only frames", Asking(QueryFrames.Changes), 3).ConfigureAwait(false);
            await Expect("asked for changes-only frames always", Asking(QueryFrames.ChangesAlways), 3).ConfigureAwait(false);
        }
        finally
        {
            AppContext.SetSwitch(FramesPasses.FullQueryFramesSwitch, false);
        }
    }

    // A frame state follows one encoder's frames, so a second listener on it would fail at its first frame. Listen
    // refuses it up front instead, and a Listen that registers nothing leaves the state free for the next one. It
    // goes through PeerlessListener and Firestore itself, since Listen needs a real query.
    private static async Task UsedFrameStateIsRefused()
    {
        FirebaseFirestore db = await OfflineFirestore().ConfigureAwait(false);
        using var query = db.Collection("items");
        var state = new QueryFrameState();
        IDisposable Listen(Query target, QueryFrames frames) => PeerlessListener.Listen(
            target, static _ => { }, static _ => { }, FrameDelivery.DirectBuffer, observer: null, frames: frames, state: state);

        // Full frames keep nothing between frames, so a state passed with them would sit unused with its counters at
        // zero, as if no changes-only frame had been sent: refused, as is a mode that doesn't exist.
        Exception? unused = Record(() => Listen(query, QueryFrames.Full));
        Check.That(unused is ArgumentException { ParamName: "state" } and not ArgumentOutOfRangeException,
            $"full frames with a frame state: {unused?.ToString() ?? "no exception"}");
        Exception? unknown = Record(() => Listen(query, (QueryFrames)7));
        Check.That(unknown is ArgumentOutOfRangeException { ParamName: "frames" },
            $"an unknown frames value: {unknown?.ToString() ?? "no exception"}");

        // Firestore's own refusal, which carries the Java exception: limitToLast needs an order.
        using Query unordered = query.LimitToLast(1);
        Exception? refused = Record(() => Listen(unordered, QueryFrames.ChangesAlways));
        Check.That(refused is InvalidOperationException { InnerException: Java.Lang.IllegalStateException },
            $"a query Firestore refuses: {refused?.ToString() ?? "no exception"}");

        // None of those registered a listener, so the state is still free: a retry has to reach Firestore again, not
        // be told the state is taken. What the first listener receives doesn't matter here, only that the state is
        // now its own.
        Check.That(state is { Documents: null, FullFrames: 0, ChangesFrames: 0 }, "a refused Listen changed the state");
        using IDisposable first = Listen(query, QueryFrames.ChangesAlways);
        Exception? second = Record(() => Listen(query, QueryFrames.ChangesAlways));
        // Not Firestore's own refusal: there is no Java exception behind it.
        Check.That(second is InvalidOperationException { InnerException: null },
            second is null
                ? "Listen accepted a frame state that already belongs to a listener"
                : $"a frame state already in use: {second}");

        // A listener that did register and then stopped keeps its state: the state followed that listener's encoder.
        first.Dispose();
        Exception? afterStop = Record(() => Listen(query, QueryFrames.ChangesAlways));
        Check.That(afterStop is InvalidOperationException { InnerException: null },
            $"a frame state whose listener stopped: {afterStop?.ToString() ?? "no exception"}");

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

    // Firestore for the tests that need a real query, with its network disabled so nothing is contacted (and the
    // emulator address keeps even a stray attempt away from production). Its cache is in memory: the writes these
    // tests make are never accepted, and must not be waiting on disk at the next launch.
    private static async Task<FirebaseFirestore> OfflineFirestore()
    {
        if (offlineFirestore is null)
        {
            var options = new FirebaseOptions.Builder()
                .SetProjectId("demo-peerless-receiver")
                .SetApplicationId("1:000000000000:android:0000000000000000")
                .SetApiKey("demo-key-not-used")
                .Build();
            var app = FirebaseApp.InitializeApp(Application.Context, options, "receiver");
            var db = FirebaseFirestore.GetInstance(app);
            db.UseEmulator("10.0.2.2", 8181);
            db.FirestoreSettings = new FirebaseFirestoreSettings.Builder(db.FirestoreSettings)
                .SetLocalCacheSettings(MemoryCacheSettings.NewBuilder().Build())
                .Build();
            // Firestore's first use in the process opens its local store, which can take a while on a cold emulator.
            await db.DisableNetwork().AsTask().WaitAsync(TimeSpan.FromSeconds(20)).ConfigureAwait(false);
            offlineFirestore = db;
        }

        return offlineFirestore;
    }

    // The full frame query-changes.bin applies to: query-nested.bin as frame 0 of a changes-mode listener, which is
    // the fixture followed by a sequence section (id 3, 4 bytes) holding 0. See fixtures/wire/README.md.
    private static byte[] ReadChangesBase() => [.. ReadFixture("query-nested.bin"), 0x03, 0x04, 0, 0, 0, 0, 0, 0, 0];

    private static string Counted(QueryFrameState state) =>
        $"{state.FullFrames} full, {state.ChangesFrames} changes, {state.NotRaisedFrames} not raised; {state.Added} added, "
        + $"{state.Removed} removed, {state.Moved} moved, {state.Replaced} replaced, {state.Rewrapped} rewrapped";

    private static Java.Nio.ByteBuffer DirectBuffer(byte[] content, int capacity)
    {
        Java.Nio.ByteBuffer buffer = Java.Nio.ByteBuffer.AllocateDirect(capacity) ?? throw new TestFailure("no buffer");
        buffer.Put(content);
        return buffer;
    }

    private static Java.Lang.Object NewJavaFrame(byte[] frame) =>
        new(JNIEnv.NewArray(frame), JniHandleOwnership.TransferLocalRef);

    // A document listener's decoder: every frame of one is a snapshot the app is shown.
    private static FirestoreSnapshot DecodeDocument(ReadOnlySpan<byte> frame, out bool raised)
    {
        raised = true;
        return SnapshotDecoder.DecodeDocument(frame);
    }

    private static FrameReceiver NewReceiver(Action<Exception> onError) => new(
        DecodeDocument,
        _ => throw new TestFailure("unexpected snapshot"),
        onError,
        observer: null);

    // A live peer answers JNI calls; a disposed one has no handle.
    private static void CheckAlive(Java.Lang.Throwable cause, string message)
    {
        Check.That(cause.Handle != IntPtr.Zero, "the cause was disposed");
        Check.That(cause.LocalizedMessage == message, $"the cause's message is '{cause.LocalizedMessage}'");
        string? className = cause.Class?.Name;
        Check.That(className?.StartsWith("java.lang.", StringComparison.Ordinal) == true,
            $"the cause's class is '{className}'");
    }

    private static Task OnMain(Action action)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var handler = new Handler(Looper.MainLooper ?? throw new TestFailure("no main looper"));
        bool posted = handler.Post(() =>
        {
            try
            {
                action();
                done.TrySetResult();
            }
            catch (Exception exception)
            {
                done.TrySetException(exception);
            }
        });
        Check.That(posted, "the main looper refused a post");
        return done.Task.WaitAsync(DeliveryTimeout);
    }

    private static bool WrapperRecorded(Action action)
    {
        Type type = typeof(Java.Lang.Thread).GetNestedType("RunnableImplementor", BindingFlags.NonPublic)
            ?? throw new TestFailure("Mono.Android has no Java.Lang.Thread.RunnableImplementor");
        object table = type.GetField("instances", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null)
            ?? throw new TestFailure("RunnableImplementor has no static 'instances' table");
        // A ConditionalWeakTable<Action, RunnableImplementor>; its value type is internal, hence reflection.
        MethodInfo tryGetValue = table.GetType().GetMethod("TryGetValue")
            ?? throw new TestFailure($"RunnableImplementor's table is a {table.GetType()}");
        object?[] arguments = [action, null];
        lock (table) // RunnableImplementor locks it too
            return (bool)tryGetValue.Invoke(table, arguments)!;
    }

    private static byte[] ReadFixture(string name)
    {
        using Stream stream = typeof(ReceiverTests).Assembly.GetManifestResourceStream(name)
            ?? throw new TestFailure($"missing resource {name}");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }

    /// <summary>What Listen gets back from Firestore, counting removals.</summary>
    private sealed class FakeRegistration : Java.Lang.Object, IListenerRegistration
    {
        private int removes;

        public int Removes => Volatile.Read(ref removes);

        public void Remove() => Interlocked.Increment(ref removes);
    }

    /// <summary>Stands in for the page an app's callbacks capture.</summary>
    private sealed class CallbackTarget : IFrameObserver
    {
        public FrameReceiver? StopInSnapshot { get; set; }

        public void OnSnapshot(FirestoreSnapshot snapshot) => StopInSnapshot?.Stop();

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
}
