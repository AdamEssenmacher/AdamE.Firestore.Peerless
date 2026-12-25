using System.Runtime.InteropServices;
using CoreFoundation;
using Firebase.CloudFirestore;

namespace AdamE.Firestore.Peerless.iOS;

/// <summary>
/// What the shim sends for each snapshot of a query listener. Internal: anything but <see cref="Full"/> is an
/// off-by-default prototype (see docs/wire-format.md, version 1.1), which no public API turns on.
/// </summary>
internal enum QueryFrames
{
    /// <summary>Every snapshot is encoded in full. What every public listener does.</summary>
    Full = Native.FramesFull,

    /// <summary>
    /// A snapshot is encoded as only its changes since the previous frame when that is safe, and in full otherwise.
    /// .NET rebuilds the complete result from the previous one. On iOS that is only ever a snapshot whose callback
    /// runs on the main thread, following a frame sent there too: a listener whose callbacks run off the main thread
    /// gets every snapshot in full, serial queue or not, because on a concurrent queue Firestore's snapshots can
    /// arrive out of order and the shim can't tell the two kinds of queue apart; a queue that targets the main queue
    /// runs them on the main thread and counts as the main queue. After a snapshot
    /// whose change list was large (for documents changed in place: more than half of the result changed), the shim
    /// sends the next few that could have been changes frames in full without asking Firestore what changed: one at
    /// first, then twice as many each time it happens again, up to 16. Those are sent in full whatever they hold, a
    /// change of one document too. The first snapshot it does ask about whose list isn't large ends that.
    /// </summary>
    Changes = Native.FramesChanges,

    /// <summary>
    /// As <see cref="Changes"/>, but asking what changed on every snapshot however much the last ones changed, so
    /// tests get a changes frame wherever one is safe.
    /// </summary>
    ChangesAlways = Native.FramesChangesAlways,
}

/// <summary>
/// Listens to Firestore queries and documents without creating a .NET peer per value or per snapshot. Build the
/// <see cref="Query"/> or <see cref="DocumentReference"/> with the ordinary binding; Peerless takes over from there.
/// </summary>
/// <remarks>
/// <para>
/// <b>Threads.</b> Callbacks arrive on Firestore's callback queue (<c>settings.DispatchQueue</c>, the main queue unless
/// the app chose another), one at a time per listener, even on a concurrent queue. Choose a serial queue: on a
/// concurrent one Firestore can deliver a listener's snapshots out of order, and the last one may not be the newest.
/// </para>
/// <para>
/// <b>Stopping.</b> Dispose the returned object to stop listening. It is safe from any thread. Once
/// <see cref="IDisposable.Dispose"/> returns, no <c>onSnapshot</c> or <c>onError</c> call starts, and one that was
/// already running has finished; to guarantee that, <c>Dispose</c> waits for a callback in flight on another thread.
/// The exception is <c>Dispose</c> called from inside a callback (on the callback thread), which returns at once: the
/// running callback is the last one.
/// </para>
/// <para>
/// <b>Because Dispose waits, three patterns deadlock:</b>
/// <list type="bullet">
/// <item>a callback that blocks waiting for a thread which is itself disposing this listener (for example,
/// <c>onSnapshot</c> doing <c>task.Wait()</c> on work that calls <c>Dispose</c>);</item>
/// <item>calling <c>Dispose</c> while holding a lock that the callback also takes;</item>
/// <item>specific to iOS, where an app can give Firestore a concurrent or non-main callback queue: two listeners whose
/// callbacks run at the same time on different threads and each dispose the other (A's callback disposes B while
/// B's callback disposes A). Each waits for the other's callback to finish. On the main queue, which runs one callback
/// at a time, this can't happen.</item>
/// </list>
/// Dispose from the callback thread, from inside the callback, or without holding the callback's locks; to stop one
/// listener from another's callback on a concurrent queue, hand the disposal to another queue.
/// </para>
/// <para>
/// <b>Listen can wait too.</b> It stores the registration under the listener's lock, so if Firestore starts delivering
/// the first callback on another thread before <c>Listen</c> returns, <c>Listen</c> waits for that callback to finish.
/// The deadlock patterns above apply to it in the same way. Listening from the main thread, with callbacks on the main
/// queue, it can't happen.
/// </para>
/// <para>
/// <b>Refused queries.</b> When Firestore refuses to listen (it raises for some invalid queries, and on a terminated
/// instance), <c>Listen</c> throws <see cref="InvalidOperationException"/> with Firestore's reason, and the
/// <c>NSException</c> Firestore raised as its <see cref="Exception.InnerException"/> (an <c>ObjCException</c>);
/// nothing stays registered.
/// </para>
/// <para>
/// <b>Registration timing.</b> A callback on another thread can run before the calling code assigns the returned
/// handle. An error that arrives before the native registration is attached is held, then posted to the main queue and
/// from there to Firestore's callback queue (if that queue can't be read, it runs on the main queue instead). So a
/// caller on the main thread, or on a serial callback queue, has its handle before that <c>onError</c> runs; a caller
/// on any other thread may not.
/// </para>
/// <para>
/// <b>Lifetime.</b> Until it is disposed or fails, a listener is rooted: the shim holds a GC handle to its callbacks, so
/// it and everything they capture stay alive even if the app drops the returned object. Dispose it.
/// </para>
/// <para>
/// <b>Errors.</b> <c>onError</c> receives a <see cref="FirestoreListenException"/> when Firestore reports a failure
/// (for example, permission denied), or a <see cref="PeerlessFormatException"/> when the shim could not encode a
/// snapshot or .NET could not decode it. Apart from the shim running out of memory (an <c>ObjCException</c> wrapping
/// <c>NSMallocException</c>), encoding failures are data-dependent: two keys of one map that differ only in lone
/// UTF-16 surrogates can't both be written (UTF-8 can't carry a lone surrogate), and an array or map nested at depth
/// 100 or more is refused (Firestore's own limit of 20 levels rules that out), so that snapshot fails. If decoding
/// fails some other way (for example, <see cref="OutOfMemoryException"/> on a very large snapshot),
/// <c>onError</c> receives that exception. Either way the listener has stopped and nothing more arrives. It is
/// required, so a failing listener can't go silent. The native error behind a Firestore or encoding failure is the
/// <see cref="Exception.InnerException"/>: an <c>NSErrorException</c> wrapping Firestore's <c>NSError</c> (domain,
/// code and <c>UserInfo</c> intact, including errors from outside Firestore's domain, which report
/// <see cref="FirestoreListenErrorCode.Unknown"/>), or an <c>ObjCException</c> wrapping what the encoder raised.
/// </para>
/// <para>
/// <b>Exceptions from your callbacks</b> are not caught: one thrown out of <c>onSnapshot</c> or <c>onError</c> can't
/// unwind into the Objective-C caller, so the runtime ends the process, as for any unhandled exception. Catch what you
/// can handle inside the callback.
/// </para>
/// <para>
/// Query and document listeners can opt in to metadata-only changes.
/// <c>ListenSource</c> is not supported.
/// </para>
/// <para>
/// <b>Firebase version.</b> The shim is compiled against one Firebase iOS SDK version (12.18.0 for this build). The
/// first <c>Listen</c> checks that the FirebaseFirestore framework the app loaded (its bundle version) and FirebaseCore
/// (<c>App.FirebaseVersion</c>) both have that major version, and throws <see cref="InvalidOperationException"/> if
/// not. When Firestore is statically linked into the app or into another framework, the bundle holding it carries
/// that binary's version rather than Firestore's, so only FirebaseCore's is checked, since the two ship together. A
/// FirebaseFirestore framework whose bundle has no version is refused. A build whose Firestore lacks a symbol the shim
/// links against fails earlier, when the app loads, before any check can run.
/// </para>
/// <para>
/// <b>Shim version.</b> Before that, the first <c>Listen</c> checks that the shim linked into the app speaks the C API
/// these bindings were written for (<c>ADAME_PEERLESS_ABI_VERSION</c>), and throws
/// <see cref="InvalidOperationException"/> if not, so a stale xcframework can't be called with the wrong arguments.
/// </para>
/// </remarks>
public static class PeerlessListener
{
    private static readonly Lazy<string?> ShimMismatch = new(CheckShim);

    /// <summary>
    /// What the two public query overloads ask the shim for. Internal, and <see cref="QueryFrames.Full"/> unless a
    /// test changes it, so the existing device suites can run over changes-only frames without a public switch. While
    /// it is anything else, those overloads no longer encode and decode the entire result on every callback.
    /// </summary>
    internal static QueryFrames DefaultQueryFrames { get; set; } = QueryFrames.Full;

    /// <summary>Listens to a query. Dispose the result to stop listening.</summary>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError) =>
        Listen(query, onSnapshot, onError, observer: null, frames: DefaultQueryFrames);

    /// <summary>Listens to a query, optionally including metadata-only snapshots. Dispose to stop listening.</summary>
    /// <remarks>Each callback encodes and decodes the entire query result, even when only metadata changed.</remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError, bool includeMetadataChanges) =>
        Listen(query, onSnapshot, onError, observer: null, includeMetadataChanges, frames: DefaultQueryFrames);

    /// <summary>Listens to one document. Dispose the result to stop listening.</summary>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        DocumentReference document, Action<FirestoreDocumentSnapshot> onSnapshot, Action<Exception> onError) =>
        Listen(document, onSnapshot, onError, observer: null);

    /// <summary>Listens to a document, optionally including metadata-only snapshots. Dispose to stop listening.</summary>
    /// <remarks>Each callback encodes and decodes the full document, even when only metadata changed.</remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        DocumentReference document, Action<FirestoreDocumentSnapshot> onSnapshot, Action<Exception> onError,
        bool includeMetadataChanges) =>
        Listen(document, onSnapshot, onError, observer: null, includeMetadataChanges);

    internal static IDisposable Listen(
        Query query,
        Action<FirestoreQuerySnapshot> onSnapshot,
        Action<Exception> onError,
        IFrameObserver? observer,
        bool includeMetadataChanges = false,
        QueryFrames frames = QueryFrames.Full,
        QueryFrameState? state = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(onSnapshot);
        ArgumentNullException.ThrowIfNull(onError);
        // The arguments and the shim are checked before a state is claimed, so a call refused here leaves it free.
        if (frames is not (QueryFrames.Full or QueryFrames.Changes or QueryFrames.ChangesAlways))
            throw new ArgumentOutOfRangeException(nameof(frames), frames, "Unknown query frames.");
        // Full frames are what every public listener gets: each stands alone, so nothing is kept between frames. A
        // state would never be written, and its counters would read as if no changes-only frame had ever been sent, so
        // a caller that passes one without asking for changes is told now.
        if (frames == QueryFrames.Full && state is not null)
            throw new ArgumentException("A query frame state is only used in changes mode; full frames keep nothing between frames.", nameof(state));
        EnsureCompatibleShim();

        FrameReceiver.FrameDecoder decode;
        QueryFrameState? frameState = null;
        if (frames == QueryFrames.Full)
        {
            decode = static frame => SnapshotDecoder.DecodeQuery(frame);
        }
        else
        {
            // This listener's frames are decoded in order against its last result, which the state holds. The state is
            // claimed before the receiver exists, so one that already has a listener is refused with nothing allocated
            // or registered.
            frameState = state ?? new QueryFrameState();
            frameState.Claim();
            decode = frameState.Decode;
        }

        try
        {
            // Full mode calls the shim's original entry point, as it always has (FrameReceiver.Start).
            return FrameReceiver.Start(
                query,
                CallbackQueue(query),
                decode,
                snapshot => onSnapshot((FirestoreQuerySnapshot)snapshot),
                onError,
                observer,
                isDocument: false,
                includeMetadataChanges,
                (int)frames);
        }
        catch
        {
            // No listener came of it: either the shim registered nothing, or Start stopped the receiver when attaching
            // it failed. So the state goes back to the caller: a retry with it must get Firestore's answer again, not
            // "already belongs to a listener". (If a frame did arrive before attaching failed, the state has a result
            // and stays claimed.)
            frameState?.Unclaim();
            throw;
        }
    }

    internal static IDisposable Listen(
        DocumentReference document,
        Action<FirestoreDocumentSnapshot> onSnapshot,
        Action<Exception> onError,
        IFrameObserver? observer,
        bool includeMetadataChanges = false)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(onSnapshot);
        ArgumentNullException.ThrowIfNull(onError);
        EnsureCompatibleShim();
        return FrameReceiver.Start(
            document,
            CallbackQueue(document),
            static frame => SnapshotDecoder.DecodeDocument(frame),
            snapshot => onSnapshot((FirestoreDocumentSnapshot)snapshot),
            onError,
            observer,
            isDocument: true,
            includeMetadataChanges);
    }

    // Built in their own methods, not as lambdas inside Listen: there they would share a closure with onSnapshot's
    // wrapper and keep the target alive for the listener's whole life.
    private static Func<DispatchQueue> CallbackQueue(Query query) => () => CallbackQueue(query.Firestore);

    private static Func<DispatchQueue> CallbackQueue(DocumentReference document) =>
        () => CallbackQueue(document.Firestore);

    // -settings returns a copy; dispose its peer rather than leave it to the finalizer.
    private static DispatchQueue CallbackQueue(Firebase.CloudFirestore.Firestore firestore)
    {
        using FirestoreSettings settings = firestore.Settings;
        return settings.DispatchQueue;
    }

    /// <summary>The Firebase iOS SDK version the shim was compiled against.</summary>
    internal static unsafe string CompiledFirebaseVersion =>
        Marshal.PtrToStringUTF8((nint)Native.CompiledFirebaseVersion()) ?? "unknown";

    /// <summary>
    /// The FirebaseFirestore framework version the app loaded, "" if its bundle doesn't say, or
    /// <see cref="FirebaseVersionCheck.StaticallyLinkedFirestore"/> if Firestore is statically linked into the app or
    /// another framework (the bundle holding it then carries that binary's version, not Firestore's).
    /// </summary>
    internal static unsafe string RuntimeFirestoreVersion =>
        Marshal.PtrToStringUTF8((nint)Native.RuntimeFirestoreVersion()) ?? string.Empty;

    /// <summary>The shim's monotonic clock in nanoseconds, the clock <see cref="FrameArrival"/> uses.</summary>
    internal static long NowNanoseconds() => (long)Native.NowNanos();

    /// <summary>The calling thread's CPU time in nanoseconds, the clock <see cref="FrameArrival"/> uses.</summary>
    internal static long ThreadCpuNanoseconds() => (long)Native.ThreadCpuNanos();

    private static void EnsureCompatibleShim()
    {
        if (ShimMismatch.Value is { } mismatch)
            throw new InvalidOperationException(mismatch);
    }

    // The C API first: the Firebase checks and every listener call assume it matches. (The version getters and clocks
    // can be called earlier, but their void-to-scalar signatures are never to change.)
    private static string? CheckShim() => CheckAbiVersion() ?? CheckFirebaseVersion();

    private static string? CheckAbiVersion()
    {
        int linked;
        try
        {
            linked = Native.ShimAbiVersion();
        }
        catch (EntryPointNotFoundException)
        {
            // A shim from before the version existed. Normally unreachable: the iOS SDK links every __Internal P/Invoke
            // symbol into the app, on NativeAOT and Mono alike, so such a shim fails the app's link, naming the symbol.
            // Kept for builds that resolve symbols at run time.
            return $"The PeerlessShim linked into the app predates C API versioning; these bindings need version "
                + $"{Native.AbiVersion}. Rebuild the shim (ios/build-shim.sh) or update the package.";
        }

        return linked == Native.AbiVersion
            ? null
            : $"The PeerlessShim linked into the app has C API version {linked}, but these bindings need version "
                + $"{Native.AbiVersion}. Rebuild the shim (ios/build-shim.sh) or use matching packages.";
    }

    // The decision lives in the core library (FirebaseVersionCheck) so it can be tested without a simulator.
    private static string? CheckFirebaseVersion() =>
        FirebaseVersionCheck.Check(CompiledFirebaseVersion, RuntimeFirestoreVersion, Firebase.Core.App.FirebaseVersion);
}
