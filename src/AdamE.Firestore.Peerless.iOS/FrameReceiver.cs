using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using CoreFoundation;
using ObjCRuntime;

namespace AdamE.Firestore.Peerless.iOS;

/// <summary>What the shim reported about one frame, for measurement. All on the shim's clocks.</summary>
/// <param name="StartNanos">When the Objective-C callback took the listener's lock, so any wait for it isn't counted (<see cref="PeerlessListener.NowNanoseconds"/>).</param>
/// <param name="StartCpuNanos">The callback thread's CPU time then.</param>
/// <param name="EncodeNanos">Wall time the Objective-C side spent encoding.</param>
/// <param name="EncodeCpuNanos">Thread CPU time the Objective-C side spent encoding.</param>
/// <param name="DataNanos">Of <paramref name="EncodeNanos"/>, the time inside Firestore's <c>snapshot.data</c>.</param>
/// <param name="Length">The frame's length in bytes.</param>
/// <param name="ArrivedNanos">On entry into .NET.</param>
internal readonly record struct FrameArrival(
    long StartNanos,
    long StartCpuNanos,
    long EncodeNanos,
    long EncodeCpuNanos,
    long DataNanos,
    int Length,
    long ArrivedNanos);

/// <summary>
/// Sees each frame on arrival (before decoding) and once it has been dealt with. Internal, for the benchmark.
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
/// The .NET end of one shim listener, and the <see cref="IDisposable"/> the app holds. Its concurrency contract
/// (removal safe from any thread, first error stops, early errors deferred until after attaching, release once) is
/// the platform-neutral <see cref="ListenerGate"/>, shared with Android and tested in the core; this class adapts it to
/// the shim's C API.
/// </summary>
/// <remarks>
/// <para>
/// Two layers, with one lock order (shim, then gate). The shim's per-listener lock (PeerlessShim.h) is held across
/// each native callback: it keeps a concurrent callback queue from sharing the frame writer, and its release callback,
/// which frees the <see cref="GCHandle"/>, runs only when no native callback can still read it. The gate, entered from
/// inside that callback, holds the .NET contract.
/// </para>
/// <para>
/// The gate's "remove the registration" is <c>adame_peerless_listener_remove</c>. <see cref="ListenerGate.Stop"/> calls
/// it after leaving the gate's lock, so it never holds the gate while waiting for the shim's. From inside a callback
/// (<see cref="ListenerGate.Fail"/>), the shim sees its own thread and doesn't wait. What the gate
/// releases is the decoder, the app's snapshot callback and the observer: the handle is the shim's to free.
/// </para>
/// </remarks>
internal sealed unsafe class FrameReceiver : IDisposable
{
    /// <summary>
    /// Decodes one frame. <paramref name="raised"/> says whether the listener is shown the snapshot: always true for
    /// a document listener and for full frames, false for a changes-only frame marked "not raised", whose result the
    /// decoder keeps for the next frame to build on.
    /// </summary>
    public delegate FirestoreSnapshot FrameDecoder(ReadOnlySpan<byte> frame, out bool raised);

    private readonly ListenerGate gate;

    // Used only inside the gate, which clears them through ReleaseCallbacks once the listener has stopped. The decoder
    // goes too: in changes mode it holds the listener's last result (its QueryFrameState).
    private FrameDecoder? decode;
    private Action<FirestoreSnapshot>? onSnapshot;
    private IFrameObserver? observer;

    // Internal, not private, only so the iOS test host can build a receiver no shim listener holds and drive its
    // native entry points and Attach directly.
    internal FrameReceiver(
        FrameDecoder decode,
        Action<FirestoreSnapshot> onSnapshot,
        Action<Exception> onError,
        IFrameObserver? observer)
    {
        this.decode = decode;
        this.onSnapshot = onSnapshot;
        this.observer = observer;
        gate = new ListenerGate(onError, ReleaseCallbacks);
    }

    // callbackQueue returns the queue Firestore delivers target's callbacks on. It is called only when an early error
    // is posted, after the native listen has started the client (which fixes its settings). Only Start's stack holds
    // it, so a live listener doesn't keep target alive through it. frames is one of Native's Frames values and is
    // read for a query only: anything but full frames needs a decoder that keeps the listener's last result.
    // includeMetadataChanges is always what the app asked for: in a changes mode the shim registers with metadata
    // changes whatever it says, and uses it to decide which snapshots the app is shown.
    public static FrameReceiver Start(
        NSObject target,
        Func<DispatchQueue> callbackQueue,
        FrameDecoder decode,
        Action<FirestoreSnapshot> onSnapshot,
        Action<Exception> onError,
        IFrameObserver? observer,
        bool isDocument,
        bool includeMetadataChanges = false,
        int frames = Native.FramesFull)
    {
        var receiver = new FrameReceiver(decode, onSnapshot, onError, observer);
        GCHandle self = GCHandle.Alloc(receiver);
        nint context = GCHandle.ToIntPtr(self);
        int timed = observer is null ? 0 : 1; // production frames take no clock reads
        const int ErrorCapacity = 1024;
        byte* error = stackalloc byte[ErrorCapacity];
        error[0] = 0;
        nint raised = 0;
        // Full frames go through the entry point every released binding has called; only the changes modes use the
        // one that takes frames.
        nint created = isDocument
            ? Native.ListenDocument(target.Handle, context, &OnFrame, &OnError, timed, includeMetadataChanges ? 1 : 0,
                error, ErrorCapacity, &raised)
            : frames == Native.FramesFull
                ? Native.ListenQuery(target.Handle, context, &OnFrame, &OnError, timed, includeMetadataChanges ? 1 : 0,
                    error, ErrorCapacity, &raised)
                : Native.ListenQueryFrames(target.Handle, context, &OnFrame, &OnError, timed,
                    includeMetadataChanges ? 1 : 0, frames, error, ErrorCapacity, &raised);
        GC.KeepAlive(target);
        if (created == 0)
        {
            // Nothing was registered and the shim kept no reference to the context. A raised NSException comes back
            // retained, and the peer takes over that reference.
            self.Free();
            string reason = Encoding.UTF8.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(error));
            NSException? exception = raised == 0 ? null : Runtime.GetNSObject<NSException>(raised, owns: true);
            throw new InvalidOperationException(
                $"Firestore refused to listen to this {target.GetType().Name}: {(reason.Length == 0 ? "no reason given" : reason)}",
                exception is null ? null : new ObjCException(exception));
        }

        receiver.Attach(() => Native.Remove(created, &OnRelease), callbackQueue);
        return receiver;
    }

    // Start's last step, once the shim has a registration; internal so the iOS test host can run it without
    // Firestore. A first callback on another queue may already have failed: Attach then removes it and posts the
    // error.
    internal void Attach(Action remove, Func<DispatchQueue> callbackQueue)
    {
        try
        {
            gate.Attach(remove, EarlyErrorPost(callbackQueue));
        }
        catch
        {
            // Attach records the remover before anything in it can throw, so Stop removes the registration exactly
            // once, through the gate, even when Attach already removed it. The shim's release then frees the handle.
            // A held early error stays held until its posted delivery takes it, so if Attach throws (removing, or
            // posting) this Stop drops it undelivered and this exception replaces it. iOS passes no onDropped: the
            // error wraps NSObject peers and holds no JNI reference to free early.
            gate.Stop();
            throw;
        }
    }

    /// <summary>Stops the listener (see <see cref="PeerlessListener"/>'s remarks). Idempotent; safe from any thread.</summary>
    public void Dispose() => gate.Stop();

    // The entry points Start hands the shim, for the iOS test host to call as the shim would. Test-only.
    internal static delegate* unmanaged<nint, byte*, nuint, FrameTiming*, void> OnFrameEntry => &OnFrame;

    internal static delegate* unmanaged<nint, int, byte*, nint, void> OnErrorEntry => &OnError;

    [UnmanagedCallersOnly]
    private static void OnFrame(nint context, byte* data, nuint length, FrameTiming* timing)
    {
        if (GCHandle.FromIntPtr(context).Target is FrameReceiver receiver)
            receiver.Deliver((nint)data, length, timing);
    }

    private const string FirestoreErrorDomain = "FIRFirestoreErrorDomain";

    [UnmanagedCallersOnly]
    private static void OnError(nint context, int code, byte* message, nint native)
    {
        if (GCHandle.FromIntPtr(context).Target is not FrameReceiver receiver)
            return;
        string text = message is null
            ? "Firestore reported an error."
            : Encoding.UTF8.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(message));
        // Borrowed for this call: the peer retains it, so it outlives the call. Wrapping is best effort: nothing may
        // unwind out of this callback into Objective-C, and the error must be delivered even if the object can't be
        // given a peer (GetNSObject throws for a class whose binding lacks the handle constructor).
        Exception? inner = null;
        NSError? nsError = null;
        string? domain = null;
        string? nativeCode = null;
        string? nativeMessage = null;
        try
        {
            switch (Runtime.GetNSObject(native))
            {
                case NSError error:
                    nsError = error;
                    inner = new NSErrorException(error);
                    break;
                case NSException exception:
                    inner = new ObjCException(exception);
                    break;
            }
        }
        catch (Exception)
        {
            (inner, nsError) = (null, null);
        }

        // Separately, so a failed read here keeps the inner exception.
        if (nsError is not null)
        {
            try
            {
                domain = nsError.Domain;
                nativeCode = NativeCode(nsError);
                nativeMessage = nsError.LocalizedDescription;
            }
            catch (Exception)
            {
                (domain, nativeCode, nativeMessage) = (null, null, null);
            }
        }

        _ = receiver.gate.Run(() => receiver.gate.Fail(code == Native.EncodeFailed
            ? new PeerlessFormatException($"The shim could not encode the snapshot: {text}", 0, inner)
            : new FirestoreListenException(
                (FirestoreListenErrorCode)code,
                text,
                inner,
                nsError is null ? null : nameof(NSError),
                domain,
                nativeCode,
                nativeMessage)));
    }

    // As Plugin.Firebase reports native Auth codes: the enum name for a Firestore code it knows, else the number (a
    // newer code, or another domain's).
    private static string NativeCode(NSError error)
    {
        long value = (long)error.Code;
        return error.Domain == FirestoreErrorDomain
            && value is >= int.MinValue and <= int.MaxValue
            && Enum.IsDefined((FirestoreListenErrorCode)(int)value)
                ? ((FirestoreListenErrorCode)(int)value).ToString()
                : value.ToString(CultureInfo.InvariantCulture);
    }

    // Called by the shim exactly once, when no native callback can still use the context.
    [UnmanagedCallersOnly]
    private static void OnRelease(nint context)
    {
        GCHandle handle = GCHandle.FromIntPtr(context);
        if (handle.IsAllocated)
            handle.Free();
    }

    private void Deliver(nint data, nuint length, FrameTiming* timing)
    {
        // The shim supplies timing whenever this listener requests it (observer set), and NULL otherwise. It points at
        // the shim's stack and is read-only, so it is copied here, before anything can defer or write through it.
        // The state goes through the gate by value and the lambda is static, so a frame allocates no closure or
        // delegate.
        FrameTiming? frameTiming = timing is null ? null : *timing;
        _ = gate.Run(
            new PendingFrame(this, data, length, frameTiming),
            static frame => frame.Receiver.Deliver(frame.Data, frame.Length, frame.Timing));
    }

    private readonly record struct PendingFrame(FrameReceiver Receiver, nint Data, nuint Length, FrameTiming? Timing);

    private void Deliver(nint data, nuint length, FrameTiming? frameTiming)
    {
        // Completed or Skipped is reported only for a frame whose Arrived was, so the observer never pairs one frame's
        // arrival with another's end.
        bool arrived = false;
        if (observer is not null && frameTiming is { } timing)
        {
            observer.Arrived(new FrameArrival(
                (long)timing.StartNanos,
                (long)timing.StartCpuNanos,
                (long)timing.EncodeNanos,
                (long)timing.EncodeCpuNanos,
                (long)timing.DataNanos,
                length > int.MaxValue ? -1 : (int)length,
                PeerlessListener.NowNanoseconds()));
            arrived = true;
        }

        // Only decoding is guarded: an exception thrown by the app's own callback is the app's exception, not a frame
        // failure. Any decode failure (a bad frame, or OutOfMemoryException on a huge one) fails the listener rather
        // than escaping into the native callback, where it would end the process.
        FirestoreSnapshot snapshot;
        bool raised;
        try
        {
            if (length > int.MaxValue)
                throw new PeerlessFormatException("The shim delivered a frame over 2 GB.", 0);
            snapshot = decode!(new ReadOnlySpan<byte>((void*)data, (int)length), out raised);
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
            if (arrived)
                observer!.Skipped();
            return;
        }

        onSnapshot!(snapshot);
        if (arrived)
            observer!.Completed();
    }

    // The callbacks and the decoder too: the app may keep its handle long after disposing it, and that must not keep
    // what they captured alive, or the last result a changes-mode decoder holds. Nothing decodes afterwards, since the
    // gate turns every later frame away.
    private void ReleaseCallbacks()
    {
        decode = null;
        onSnapshot = null;
        observer = null;
    }

    // Its own method, not a lambda inside Start: there it would share a closure with the remove lambda, which the gate
    // keeps, and keep target alive through callbackQueue.
    private static Action<Action> EarlyErrorPost(Func<DispatchQueue> callbackQueue) =>
        action => PostEarlyError(callbackQueue, action);

    // An error that arrived before Listen returned. It goes through the main queue first, so a caller on the main
    // thread (or on a serial callback queue) has assigned its handle before onError runs, and then on to Firestore's
    // callback queue, where the app expects its callbacks. If that queue can't be read, the error is delivered on the
    // main queue rather than lost: onError is how a failed listener is noticed.
    private static void PostEarlyError(Func<DispatchQueue> resolveCallbackQueue, Action action)
    {
        DispatchQueue main = DispatchQueue.MainQueue;
        DispatchQueue callbackQueue;
        try
        {
            callbackQueue = resolveCallbackQueue();
        }
        catch (Exception)
        {
            callbackQueue = main;
        }

        if (callbackQueue.Handle == main.Handle)
            main.DispatchAsync(action);
        else
            main.DispatchAsync(() => callbackQueue.DispatchAsync(action));
    }
}
