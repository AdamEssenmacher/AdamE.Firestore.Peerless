using System.Runtime.InteropServices;
using CoreFoundation;
using Firebase.CloudFirestore;

namespace AdamE.Firestore.Peerless.iOS;

/// <summary>
/// What the shim sends for each snapshot of a query listener (see docs/wire-format.md). Internal: the public query
/// overloads choose with <see cref="PeerlessListener.ResolveQueryFrames"/>, and tests and benchmarks ask for the one
/// they mean.
/// </summary>
internal enum QueryFrames
{
    /// <summary>
    /// Every snapshot is encoded in full (wire format 1.0), by a listener registered with exactly the metadata option
    /// the app asked for, and nothing is kept between snapshots. What a public query listener gets when the app has
    /// set the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch, or when its Firestore instance's settings
    /// report a callback queue other than the main queue.
    /// </summary>
    Full = Native.FramesFull,

    /// <summary>
    /// What a public query listener gets by default on an instance whose callback queue is the main queue (wire
    /// format 1.1). A snapshot is encoded as only its changes since the previous frame when that is safe, and in full
    /// otherwise; .NET rebuilds the complete result from the previous one. The shim registers with metadata changes
    /// whatever the app asked, and decides by Firestore's rule which snapshots the app is shown: for one it isn't,
    /// the shim sends nothing, or a frame marked "not raised" that .NET applies without calling the app.
    /// </summary>
    /// <remarks>
    /// <para>
    /// On iOS a changes-only frame is only ever a snapshot whose callback runs on the main thread, following a frame
    /// sent there too. The shim checks that for every frame, whatever was asked for here: a listener whose callbacks
    /// run off the main thread gets every snapshot in full, serial queue or not, because on a concurrent queue
    /// Firestore's snapshots can arrive out of order and the shim can't tell the two kinds of queue apart. To the
    /// shim a queue that targets the main queue runs them on the main thread and passes;
    /// <see cref="PeerlessListener.ResolveQueryFrames"/> doesn't choose this mode for such a queue.
    /// </para>
    /// <para>
    /// After a snapshot whose change list was large (for documents changed in place: more than half of the result
    /// changed), the shim sends the next few that could have been changes-only frames in full without asking
    /// Firestore what changed: one at first, then twice as many each time it happens again, up to 4. Those are sent
    /// in full whatever they hold, a change of one document too. The first snapshot it does ask about whose list
    /// isn't large ends that.
    /// </para>
    /// </remarks>
    Changes = Native.FramesChanges,

    /// <summary>
    /// As <see cref="Changes"/>, but never backing off: the shim asks what changed on every snapshot however much the
    /// last ones changed, so tests get a changes-only frame wherever the shim would consider one. Which snapshots the
    /// app is shown, and the snapshots sent in full for their sizes alone, are the same.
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
/// <b>Query snapshots are built from what changed,</b> for a query listener on a Firestore instance whose callback
/// queue is the main queue. Its first snapshot is encoded and decoded in full. After it the shim sends only the
/// documents that changed since the previous snapshot (a changes-only frame), and .NET builds the new snapshot from
/// the previous one. Every snapshot is still the complete result, and one already handed to <c>onSnapshot</c> is
/// never modified. A document that did not change is the same <see cref="FirestoreDocument"/> object as in the
/// previous snapshot. Don't take a different object as proof of a change, though: when the snapshot's
/// <c>IsFromCache</c> changes every document is a new object, and the shim sends a snapshot in full, as new objects,
/// when that is cheaper or safer (after most of the result changed, for example). Until it is disposed or fails, such
/// a listener keeps the documents of its last result alive, whether or not the app still holds that snapshot.
/// </para>
/// <para>
/// To be handed every document Firestore replaces, such a listener is registered with Firestore with metadata
/// changes whatever <c>includeMetadataChanges</c> says. <c>onSnapshot</c> is still called for exactly the snapshots
/// Firestore raises to a listener registered the way the app asked. One effect shows outside Peerless: Firestore's
/// snapshots-in-sync event also fires for metadata-only updates of a query that has such a listener. Each of those
/// updates (a write's acknowledgement, a change of <c>IsFromCache</c>) also costs one native callback on the main
/// thread, even when <c>onSnapshot</c> is not called for it; when few enough documents were replaced, .NET also
/// decodes a frame that carries them.
/// </para>
/// <para>
/// Repeated batch writes of a large part of a big result, watched without metadata changes, cost more this way than
/// with full frames; the switch below brings full frames back.
/// </para>
/// <para>
/// If .NET can't apply a changes-only frame to the previous snapshot, the listener stops and <c>onError</c> receives
/// a <see cref="PeerlessFormatException"/> whose message names the switch below; listening again recovers.
/// </para>
/// <para>
/// <b>Full frames.</b> A query listener on an instance whose settings report a callback queue other than the main
/// queue (<c>firestore.Settings.DispatchQueue</c>; a queue that targets the main queue counts as another queue)
/// encodes and decodes the entire result on every callback, and is registered with exactly the metadata option the
/// app asked for. After <c>AppContext.SetSwitch("AdamE.Firestore.Peerless.FullQueryFrames", true)</c>, every query
/// listener registered does the same, as before changes-only frames existed. The switch and the queue are read each
/// time a query listener is registered, so listeners that already exist keep what they have. Document listeners
/// always encode and decode the full document.
/// </para>
/// <para>
/// Set the callback queue before first using the instance, and do not change that settings object afterwards:
/// Firestore keeps using the queue it started with, but its settings then report the new one. Snapshots are still
/// correct in that case, but a listener may be registered with metadata changes and still be sent full frames, or
/// miss out on changes-only frames.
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
/// it and everything they capture stay alive even if the app drops the returned object. So do the documents of its
/// last result, for a query listener whose snapshots are built from what changed. Dispose it.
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
/// <b>Firebase version.</b> The shim is compiled against one Firebase iOS SDK version (13.3.0 for this build). The
/// first <c>Listen</c> checks that the app's Firebase has that major version, and throws
/// <see cref="InvalidOperationException"/> if not. The Firebase 13 binding links Firestore statically into the app.
/// The bundle holding it then carries the app's version rather than Firestore's, so only FirebaseCore's
/// (<c>App.FirebaseVersion</c>) is checked, since the two ship together. When Firestore is loaded as its own framework,
/// the version in that framework's bundle is checked as well, and a bundle with no version is refused. A build whose
/// Firestore lacks a symbol the shim links against fails earlier, when the app is linked or loaded, before any check
/// can run.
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
    /// For tests only, and null in production: when set, what the two public query overloads ask the shim for,
    /// whatever <see cref="ResolveQueryFrames"/> would otherwise answer. It lets a test host run suites written
    /// against the public overloads over <see cref="QueryFrames.ChangesAlways"/>. Read each time a public query
    /// listener is registered.
    /// </summary>
    internal static QueryFrames? QueryFramesOverride { get; set; }

    /// <summary>
    /// What the two public query overloads ask the shim for, decided each time one registers a listener on
    /// <paramref name="query"/>: <see cref="QueryFramesOverride"/> when a test set it; else
    /// <see cref="QueryFrames.Full"/> when the app has set the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch
    /// to true, or when the settings of the query's Firestore instance report a callback queue other than the main
    /// queue; else <see cref="QueryFrames.Changes"/>. Internal so that a test, benchmark or harness that means "what
    /// an app gets" asks here and doesn't repeat the rule.
    /// </summary>
    /// <remarks>
    /// The queue is compared by identity, so a custom queue that only targets the main queue gets full frames too:
    /// nothing here can tell where a queue's blocks end up running. The answer chooses how the listener is
    /// registered and nothing more. What makes a changes-only frame safe is the shim's own check, for every frame,
    /// that the callback runs on the main thread.
    /// </remarks>
    internal static QueryFrames ResolveQueryFrames(Query query)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (QueryFramesOverride is { } forced)
            return forced;
        if (PeerlessSwitches.FullQueryFrames)
            return QueryFrames.Full;
        return CallbacksOnMainQueue(query) ? QueryFrames.Changes : QueryFrames.Full;
    }

    // Reads the queue the instance's settings report. That is a hint, and not always the queue its callbacks run on:
    // the callback queue is fixed once a query exists (making one starts Firestore's client), but Firestore keeps the
    // caller's own settings object, which the app can go on changing, and a settings assignment it refuses has already
    // replaced what the getter returns. The shim's check on every frame, that the callback runs on the main thread, is
    // what keeps changes-only frames safe. (On a concurrent queue it keeps every frame's content right but not exactly
    // which snapshots the app is shown: see PeerlessShim.h.) If the queue can't be read the listener gets full frames,
    // and the registration that follows reports whatever is wrong.
    private static bool CallbacksOnMainQueue(Query query)
    {
        try
        {
            using DispatchQueue queue = CallbackQueue(query.Firestore);
            return queue.Handle == DispatchQueue.MainQueue.Handle;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>Listens to a query. Dispose the result to stop listening.</summary>
    /// <remarks>
    /// On a Firestore instance whose callback queue is the main queue, each snapshot after the first is built from
    /// the previous snapshot and the documents that changed (see the class remarks, which also name the switch that
    /// restores full frames).
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError) =>
        Listen(query, onSnapshot, onError, observer: null, frames: ResolveQueryFrames(query));

    /// <summary>Listens to a query, optionally including metadata-only snapshots. Dispose to stop listening.</summary>
    /// <remarks>
    /// On a Firestore instance whose callback queue is the main queue, each snapshot after the first is built from
    /// the previous snapshot and the documents that changed, a metadata-only snapshot included (see the class
    /// remarks, which also name the switch that restores full frames). On an instance with a custom callback queue
    /// each callback encodes and decodes the entire query result, even when only metadata changed.
    /// <paramref name="includeMetadataChanges"/> decides which snapshots <c>onSnapshot</c> is called for, as it does
    /// for an ordinary Firestore listener.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen or the linked shim or Firebase SDK is incompatible.
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError, bool includeMetadataChanges) =>
        Listen(query, onSnapshot, onError, observer: null, includeMetadataChanges, frames: ResolveQueryFrames(query));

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

    // frames is the caller's own choice here and nothing overrides it: not the switch, the instance's queue or
    // QueryFramesOverride, which only the public overloads read (through ResolveQueryFrames). includeMetadataChanges is
    // always what the app asked for. In a changes mode the shim registers with metadata changes whatever it says, and
    // uses it to decide which snapshots the app is shown.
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
        // A full frame stands alone and is always one the app is shown, so nothing is kept between frames. A state
        // would never be written, and its counters would read as if no changes-only frame had ever been sent, so a
        // caller that passes one without asking for changes is told now.
        if (frames == QueryFrames.Full && state is not null)
            throw new ArgumentException("A query frame state is only used in changes mode; full frames keep nothing between frames.", nameof(state));
        EnsureCompatibleShim();

        FrameReceiver.FrameDecoder decode;
        QueryFrameState? frameState = null;
        if (frames == QueryFrames.Full)
        {
            decode = DecodeFullQuery;
        }
        else
        {
            // This listener's frames are decoded in order against its last result, which the state holds, and each
            // says whether the app is shown it. The state is claimed before the receiver exists, so one that already
            // has a listener is refused with nothing allocated or registered.
            frameState = state ?? new QueryFrameState();
            frameState.Claim();
            decode = frameState.Decode;
        }

        try
        {
            // Full mode calls the shim's original entry point, as it always has (FrameReceiver.Start). The changes
            // modes pass the app's own includeMetadataChanges beside the mode.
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
            DecodeDocument,
            snapshot => onSnapshot((FirestoreDocumentSnapshot)snapshot),
            onError,
            observer,
            isDocument: true,
            includeMetadataChanges);
    }

    // The decoders of frames that stand alone. Every one of them is a snapshot the app is shown.
    private static FirestoreSnapshot DecodeFullQuery(ReadOnlySpan<byte> frame, out bool raised)
    {
        raised = true;
        return SnapshotDecoder.DecodeQuery(frame);
    }

    private static FirestoreSnapshot DecodeDocument(ReadOnlySpan<byte> frame, out bool raised)
    {
        raised = true;
        return SnapshotDecoder.DecodeDocument(frame);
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
