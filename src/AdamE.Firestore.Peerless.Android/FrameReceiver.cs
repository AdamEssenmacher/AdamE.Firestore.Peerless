using System.Diagnostics;
using AdamE.Firestore.Peerless.Android.Shim;
using Android.OS;
using Android.Runtime;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Android;

/// <summary>What the shim reported about one frame, for measurement.</summary>
/// <param name="StartNanos">CLOCK_MONOTONIC nanoseconds when the Java callback began.</param>
/// <param name="StartCpuNanos">The callback thread's CPU time, in nanoseconds, when the Java callback began.</param>
/// <param name="EncodeNanos">Wall time the Java side spent encoding.</param>
/// <param name="EncodeCpuNanos">Thread CPU time the Java side spent encoding.</param>
/// <param name="Length">The frame's length in bytes.</param>
/// <param name="ArrivedTimestamp"><see cref="Stopwatch.GetTimestamp"/> on entry into .NET.</param>
internal readonly record struct FrameArrival(
    long StartNanos,
    long StartCpuNanos,
    long EncodeNanos,
    long EncodeCpuNanos,
    int Length,
    long ArrivedTimestamp);

/// <summary>
/// Sees each frame on arrival (before decoding) and once it has been dealt with. Internal, for the benchmark: the
/// timings travel through the Java shim's <c>FrameSink.onFrame</c> arguments, which are not public .NET API.
/// </summary>
/// <remarks>
/// Each frame that decodes ends in exactly one of <see cref="Completed"/> and <see cref="Skipped"/>; a frame that
/// fails to decode ends in neither (the listener's <c>onError</c> runs instead). A snapshot the shim sends no frame
/// for (a query listener on changes-only frames, for some of the snapshots the app isn't shown) reaches no method.
/// </remarks>
internal interface IFrameObserver
{
    void Arrived(in FrameArrival arrival);

    /// <summary>The frame was decoded and the snapshot callback has returned.</summary>
    void Completed();

    /// <summary>
    /// The frame was decoded and applied to the result the listener keeps, and the snapshot callback was not called:
    /// a changes-only frame marked "not raised", for a snapshot Firestore would not have raised to a listener
    /// registered the way the app asked.
    /// </summary>
    void Skipped();
}

/// <summary>
/// The .NET side of one listener: the shim's <c>FrameSink</c>. Its concurrency contract (removal safe from any thread,
/// first error stops, early errors deferred, release exactly once) lives in the platform-neutral
/// <see cref="ListenerGate"/>, which the core's tests cover directly; this class only adapts it to the shim.
/// </summary>
internal sealed class FrameReceiver : Java.Lang.Object, IFrameSink
{
    /// <summary>
    /// Decodes one frame. <paramref name="raised"/> says whether the listener is shown the snapshot: always true for
    /// a document listener and for full frames, false for a changes-only frame marked "not raised", whose result the
    /// decoder keeps for the next frame to build on.
    /// </summary>
    public delegate FirestoreSnapshot FrameDecoder(ReadOnlySpan<byte> frame, out bool raised);

    private readonly ListenerGate gate;

    // Used only inside the gate (but for Timed, which Listen reads before registering), which clears them through
    // Release once the listener has stopped. The decoder goes too: in changes mode it holds the listener's last
    // result (its QueryFrameState).
    private FrameDecoder? decode;
    private Action<FirestoreSnapshot>? onSnapshot;
    private IFrameObserver? observer;

    // The current direct buffer, touched only inside the gate. Its peer is kept so the Java object (and the native
    // memory) stays alive while .NET may read it.
    private Java.Nio.ByteBuffer? buffer;
    private nint address;
    private long capacity;

    public FrameReceiver(
        FrameDecoder decode, Action<FirestoreSnapshot> onSnapshot, Action<Exception> onError, IFrameObserver? observer)
    {
        this.decode = decode;
        this.onSnapshot = onSnapshot;
        this.observer = observer;
        gate = new ListenerGate(onError, Release, onDropped: DisposeOwnCause);
    }

    public bool Timed => observer is not null;

    public void Attach(IListenerRegistration registration) => gate.Attach(
        () =>
        {
            registration.Remove();
            registration.Dispose();
        },
        PostToMainThread);

    public void Stop() => gate.Stop();

    // Listen failed before anything was registered: close the gate (releasing any buffer) and drop this peer's global
    // reference now rather than at the next GC. Nothing on the Java side kept the sink, since registration threw.
    public void Abandon()
    {
        gate.Stop();
        Dispose();
    }

    public void OnBuffer(Java.Nio.ByteBuffer newBuffer)
    {
        if (!gate.Run((receiver: this, newBuffer), static state => state.receiver.ReplaceBuffer(state.newBuffer)))
            newBuffer.Dispose();
    }

    // In byte-array delivery the frame is a Java byte[], passed as an object so the binding doesn't copy it on entry;
    // DeliverInGate copies it into managed memory after the observer's arrival probe, then drops its reference.
    public void OnFrame(Java.Lang.Object? frame, int length) => Deliver(frame, length, arrival: null);

    public void OnTimedFrame(
        Java.Lang.Object? frame, int length, long startNanos, long startCpuNanos, long encodeNanos, long encodeCpuNanos) =>
        Deliver(frame, length, new FrameArrival(startNanos, startCpuNanos, encodeNanos, encodeCpuNanos, length, Stopwatch.GetTimestamp()));

    // Negative codes are the shim's own: it could not encode a snapshot (for example, one over 2 GB).
    // The cause is the Java exception itself (a FirebaseFirestoreException, or what the encoder threw), so it travels as
    // the inner exception. It costs a global reference only on the error path, once per listener. The shim reads its
    // type and code names, so describing it here makes no JNI calls. If the gate is already closed the error goes
    // nowhere, so its cause is released now where that is safe (see DisposeOwnCause). When Run does run, the gate is
    // open under its lock, so Fail always takes the error and the cause must stay alive as its inner exception, unless
    // Stop later drops it undelivered, which goes through DisposeOwnCause too.
    public void OnError(int code, string message, Java.Lang.Throwable? cause, string? causeType, string? codeName)
    {
        Exception error = code < 0
            ? new PeerlessFormatException($"The shim could not encode the snapshot: {message}", 0, cause)
            : new FirestoreListenException(
                (FirestoreListenErrorCode)code, message, cause, causeType,
                nativeErrorDomain: null, nativeErrorCode: codeName);
        if (!gate.Run((gate, error), static state => state.gate.Fail(state.error)))
            DisposeOwnCause(error);
    }

    // For an error that will never be delivered: drops its Java cause's global reference now, as OnBuffer does, but
    // only for an encoding failure from OnError (the only PeerlessFormatException with a Java inner exception). That
    // exception is a new one from this listener's own encoder, so no one else holds its peer. Any other cause is left
    // alone, because peers are shared by Java identity: Firestore hands one exception to every listener on a query,
    // and ART may throw one preallocated OutOfMemoryError on any thread, so another listener may already hold it as
    // its inner exception.
    private static void DisposeOwnCause(Exception error)
    {
        if (error is PeerlessFormatException { InnerException: Java.Lang.Throwable cause }
            && cause is not Java.Lang.OutOfMemoryError)
            cause.Dispose();
    }

    // The state goes through the gate by value and the lambda is static, so a frame allocates no closure or delegate.
    // A frame the gate turns away still has its Java array's reference dropped.
    private void Deliver(Java.Lang.Object? frame, int length, FrameArrival? arrival)
    {
        if (!gate.Run(
                new PendingFrame(this, frame, length, arrival),
                static pending => pending.Receiver.DeliverInGate(pending.Frame, pending.Length, pending.Arrival)))
            frame?.Dispose();
    }

    private readonly record struct PendingFrame(
        FrameReceiver Receiver, Java.Lang.Object? Frame, int Length, FrameArrival? Arrival);

    private void DeliverInGate(Java.Lang.Object? frame, int length, FrameArrival? arrival)
    {
        if (arrival is { } timing)
            observer?.Arrived(timing);

        // Only decoding is guarded: an exception thrown by the app's own callback is the app's exception, not a frame
        // failure. Any decode failure (a bad frame, or OutOfMemoryException on a huge one) fails the listener rather
        // than escaping into the Java callback, where it would crash the process.
        FirestoreSnapshot snapshot;
        bool raised;
        try
        {
            snapshot = Decode(frame, length, out raised);
        }
        catch (Exception exception)
        {
            gate.Fail(exception);
            return;
        }

        // A frame that is not raised has done its work by being decoded: the decoder now holds the result the next
        // frame builds on. Firestore would not have called a listener registered the way the app asked, so the app's
        // callback is not called either.
        if (!raised)
        {
            observer?.Skipped();
            return;
        }

        onSnapshot!(snapshot);
        observer?.Completed();
    }

    private unsafe FirestoreSnapshot Decode(Java.Lang.Object? frame, int length, out bool raised)
    {
        if (frame is not null)
        {
            // One array of the frame's size and one bulk copy (GetByteArrayRegion): JNIEnv.GetArray<byte> allocates
            // dozens of bytes per element under NativeAOT.
            byte[] bytes;
            try
            {
                bytes = new byte[JNIEnv.GetArrayLength(frame.Handle)];
                JNIEnv.CopyArray(frame.Handle, bytes);
            }
            finally
            {
                frame.Dispose();
            }

            if (length < 0 || length > bytes.Length)
                throw new PeerlessFormatException($"The shim delivered a {bytes.Length}-byte array for a {length}-byte frame.", 0);
            return decode!(bytes.AsSpan(0, length), out raised);
        }

        if (address == 0 || length < 0 || length > capacity)
            throw new PeerlessFormatException("The shim delivered a frame outside its buffer.", 0);
        return decode!(new ReadOnlySpan<byte>((void*)address, length), out raised);
    }

    // Inside the gate. A buffer .NET can't read fails the listener like any other bad frame, rather than throwing
    // into the Java callback.
    private void ReplaceBuffer(Java.Nio.ByteBuffer newBuffer)
    {
        nint newAddress = JNIEnv.GetDirectBufferAddress(newBuffer.Handle);
        if (newAddress == 0)
        {
            newBuffer.Dispose();
            gate.Fail(new PeerlessFormatException("The shim passed a buffer that is not direct.", 0));
            return;
        }

        buffer?.Dispose();
        buffer = newBuffer;
        address = newAddress;
        capacity = newBuffer.Capacity();
    }

    // The callbacks and the decoder too: the app may keep its handle long after disposing it, and that must not keep
    // what they captured alive, or the last result a changes-mode decoder holds. Nothing decodes afterwards, since the
    // gate turns every later frame away.
    private void Release()
    {
        decode = null;
        onSnapshot = null;
        observer = null;
        buffer?.Dispose();
        buffer = null;
        address = 0;
        capacity = 0;
    }

    // An error that arrived before Listen returned is delivered from here, after the app has its handle.
    private static void PostToMainThread(Action action) =>
        PostToLooper(Looper.MainLooper ?? throw new InvalidOperationException("No main looper."), action);

    // Internal, not private, only for tests: the main looper can't quit in a running app, so they pass a quit
    // HandlerThread's looper to reach the refused-post branch. Production always passes the main looper.
    internal static void PostToLooper(Looper looper, Action action)
    {
        using var handler = new Handler(looper);
        if (!handler.Post(action))
        {
            // The main looper is quitting, so the process is ending. The registration is already removed, and running
            // onError here instead would put it off the main thread, unlike every other callback, so the error is not
            // delivered: it stays held in the gate until Stop drops it, which frees an encoding failure's cause
            // through DisposeOwnCause. Post(Action) keeps its Java wrapper in a static table until it runs; it never
            // will, so release it.
            handler.RemoveCallbacks(action);
        }
    }
}
