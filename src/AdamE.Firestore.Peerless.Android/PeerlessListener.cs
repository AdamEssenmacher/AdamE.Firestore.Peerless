using AdamE.Firestore.Peerless.Android.Shim;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Android;

/// <summary>
/// How a frame travels from the Java shim into .NET. Internal: the direct buffer is the only delivery apps should use;
/// the byte array exists for the benchmark's comparison (see results/android/FINDINGS.md).
/// </summary>
internal enum FrameDelivery
{
    /// <summary>The shim writes each frame into a reused direct buffer and .NET reads it in place.</summary>
    DirectBuffer = PeerlessListeners.DeliveryDirectBuffer,

    /// <summary>Each frame arrives as a new Java <c>byte[]</c>, copied into a managed array (and back).</summary>
    ByteArray = PeerlessListeners.DeliveryByteArray,
}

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
    /// set the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch.
    /// </summary>
    Full = PeerlessListeners.FramesFull,

    /// <summary>
    /// What a public query listener gets by default (wire format 1.1). A snapshot is encoded as only its changes
    /// since the previous frame when that is safe, and in full otherwise; .NET rebuilds the complete result from the
    /// previous one. The shim registers with metadata changes whatever the app asked, and decides by Firestore's rule
    /// which snapshots the app is shown: for one it isn't, the shim sends nothing, or a frame marked "not raised"
    /// that .NET applies without calling the app. After a snapshot whose change list was large (for documents changed
    /// in place: more than half of the result changed), the shim sends the next few that could have been
    /// changes-only frames in full without asking Firestore what changed: one at first, then two, then four each time
    /// it happens again. Those are sent in full whatever they hold, a change of one document too. The first snapshot
    /// it does ask about whose list isn't large ends that.
    /// </summary>
    Changes = PeerlessListeners.FramesChanges,

    /// <summary>
    /// As <see cref="Changes"/>, but never backing off: the shim asks what changed on every snapshot however much the
    /// last ones changed, so tests get a changes-only frame wherever the shim would consider one. Which snapshots the
    /// app is shown, and the snapshots sent in full for their sizes alone, are the same.
    /// </summary>
    ChangesAlways = PeerlessListeners.FramesChangesAlways,
}

/// <summary>
/// Listens to Firestore queries and documents without creating a .NET peer per value. Build the
/// <see cref="Query"/> or <see cref="DocumentReference"/> with the ordinary bindings; Peerless takes over from there.
/// </summary>
/// <remarks>
/// <para>
/// <b>Threads.</b> Callbacks arrive on the thread Firestore uses by default, the main thread, one at a time. Encoding
/// and decoding run there too, before <c>onSnapshot</c>.
/// </para>
/// <para>
/// <b>Query snapshots are built from what changed.</b> A query listener's first snapshot is encoded and decoded in
/// full. After it the shim sends only the documents that changed since the previous snapshot (a changes-only
/// frame), and .NET builds the new snapshot from the previous one. Every snapshot is still the complete result, and
/// one already handed to <c>onSnapshot</c> is never modified. A document that did not change is the same
/// <see cref="FirestoreDocument"/> object as in the previous snapshot. Don't take a different object as proof of a
/// change, though: when the snapshot's <c>IsFromCache</c> changes every document is a new object, and the shim
/// sends a snapshot in full, as new objects, when that is cheaper or safer (after most of the result changed, for
/// example). Until it is disposed or fails, such a listener keeps the documents of its last result alive, whether or
/// not the app still holds that snapshot.
/// </para>
/// <para>
/// To be handed every document Firestore replaces, such a listener is registered with Firestore with metadata
/// changes whatever <c>includeMetadataChanges</c> says. <c>onSnapshot</c> is still called for exactly the snapshots
/// Firestore raises to a listener registered the way the app asked. One effect shows outside Peerless: Firestore's
/// snapshots-in-sync event also fires for metadata-only updates of a query that has a Peerless listener. Each
/// metadata-only update of the query (a write's acknowledgement, a change of <c>IsFromCache</c>) also costs one
/// native callback on the main thread, even when <c>onSnapshot</c> is not called for it; when few enough documents
/// were replaced (up to 32, or a quarter of the result if that is more), .NET usually decodes a frame that carries
/// them as well.
/// </para>
/// <para>
/// If .NET can't apply a changes-only frame to the previous snapshot, the listener stops and <c>onError</c> receives
/// a <see cref="PeerlessFormatException"/> whose message names the switch below; listening again recovers.
/// </para>
/// <para>
/// <b>Full frames.</b> After
/// <c>AppContext.SetSwitch("AdamE.Firestore.Peerless.FullQueryFrames", true)</c>, every query listener registered
/// encodes and decodes the entire result on every callback and is registered with exactly the metadata option the
/// app asked for, as before changes-only frames existed. The switch is read each time a query listener is
/// registered, so listeners that already exist keep what they have. Document listeners always encode and decode the
/// full document.
/// </para>
/// <para>
/// Repeated batch writes that each change a large part of a big result cost more with changes-only frames than with
/// full frames when the listener does not include metadata changes (measured on a Pixel 9 Pro XL: 1.3 times as much
/// when each batch wrote a quarter of 1,000 documents), and this switch is the remedy.
/// </para>
/// <para>
/// <b>Stopping.</b> Dispose the returned object to stop listening. It is safe from any thread. Once
/// <see cref="IDisposable.Dispose"/> returns, no <c>onSnapshot</c> or <c>onError</c> call starts, and one that was
/// already running has finished; to guarantee that, <c>Dispose</c> waits for a callback in flight on another thread.
/// The exception is <c>Dispose</c> called from inside a callback (on the callback thread), which returns at once: the
/// running callback is the last one.
/// </para>
/// <para>
/// <b>Because Dispose waits, two patterns deadlock:</b> a callback that blocks waiting for a thread which is itself
/// disposing this listener (for example, <c>onSnapshot</c> doing <c>task.Wait()</c> on work that calls
/// <c>Dispose</c>), and calling <c>Dispose</c> while holding a lock that the callback also takes. Dispose from the
/// callback thread, from inside the callback, or without holding the callback's locks.
/// </para>
/// <para>
/// <b>Refused queries.</b> When Firestore refuses to listen (it throws for some invalid queries, and on a terminated
/// instance), <c>Listen</c> throws <see cref="InvalidOperationException"/> with Firestore's reason; nothing stays
/// registered. The Java exception is its <see cref="Exception.InnerException"/>.
/// </para>
/// <para>
/// <b>Listen can wait too.</b> <c>Listen</c> records the native registration under the same lock a running callback
/// holds, so if the first callback is already running (possible when <c>Listen</c> is called off the main thread),
/// <c>Listen</c> waits for it to finish. Calling <c>Listen</c> while holding a lock that <c>onSnapshot</c> also takes
/// can therefore deadlock, just as <c>Dispose</c> can.
/// </para>
/// <para>
/// <b>Calling Listen off the main thread.</b> Firestore may then deliver the first callback before <c>Listen</c>
/// returns, so a callback can't count on the returned handle being assigned yet. An error that arrives that early is
/// held until <c>Listen</c> has the native registration, then posted to the main thread. That can still run before the
/// calling thread has stored the returned handle, so the same caveat applies to <c>onError</c>: don't reach the handle
/// through a variable that <c>Listen</c>'s return value is assigned to (call <c>Listen</c> on the main thread, where no
/// callback can run before it returns, if a callback needs it). If the app is shutting down and its main looper is
/// quitting, that early error is not delivered.
/// </para>
/// <para>
/// <b>Errors.</b> <c>onError</c> receives a <see cref="FirestoreListenException"/> when Firestore reports a failure
/// (for example, permission denied), or a <see cref="PeerlessFormatException"/> when the shim could not encode a
/// snapshot or .NET could not decode it. One encoding failure is data-dependent: two keys of one map that differ only
/// in lone UTF-16 surrogates can't both be written (UTF-8 can't carry a lone surrogate), so that snapshot fails. (So
/// would an array or map nested 100 deep, which Firestore's own 20-level limit rules out.) Another is a very large
/// result: while its buffers grow, encoding can briefly need around five times the result's encoded size in the app's
/// Java heap (a rough estimate), and an <c>OutOfMemoryError</c> caught during encoding arrives inside the
/// <see cref="PeerlessFormatException"/>. If decoding fails some
/// other way (for example, <see cref="OutOfMemoryException"/> on a very large snapshot), <c>onError</c> receives that
/// exception. Either way the listener has stopped and nothing more arrives. It is
/// required, so a failing listener can't go silent. The Java exception behind a Firestore or encoding failure is the
/// <see cref="Exception.InnerException"/> (for Firestore, its <c>FirebaseFirestoreException</c>).
/// </para>
/// <para>
/// <b>Exceptions from your callbacks</b> are not caught: like an exception in an ordinary Firestore listener, one
/// thrown out of <c>onSnapshot</c> or <c>onError</c> reaches the Java callback and crashes the process.
/// </para>
/// <para>
/// Query and document listeners can opt in to metadata-only changes.
/// <c>ListenSource</c>, executors and activity-scoped listeners are not supported.
/// </para>
/// </remarks>
public static class PeerlessListener
{
    /// <summary>
    /// For tests only, and null in production: when set, what the two public query overloads ask the shim for,
    /// whatever <see cref="ResolveQueryFrames"/> would otherwise answer. It lets a test host run suites written
    /// against the public overloads over <see cref="QueryFrames.ChangesAlways"/>. Read each time a public query
    /// listener is registered.
    /// </summary>
    internal static QueryFrames? QueryFramesOverride { get; set; }

    /// <summary>
    /// What the two public query overloads ask the shim for, decided each time one registers a listener:
    /// <see cref="QueryFramesOverride"/> when a test set it; else <see cref="QueryFrames.Full"/> when the app has set
    /// the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch to true; else <see cref="QueryFrames.Changes"/>.
    /// Internal so that a test, benchmark or harness that means "what an app gets" asks here and doesn't repeat the
    /// rule.
    /// </summary>
    internal static QueryFrames ResolveQueryFrames() =>
        QueryFramesOverride ?? (PeerlessSwitches.FullQueryFrames ? QueryFrames.Full : QueryFrames.Changes);

    /// <summary>Listens to a query. Dispose the result to stop listening.</summary>
    /// <remarks>
    /// After the first snapshot, each one is built from the previous snapshot and the documents that changed (see the
    /// class remarks, which also name the switch that restores full frames).
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen (for example, the Firestore instance was terminated). The message is Firestore's
    /// reason, the Java exception is the inner exception, and nothing stays registered.
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError) =>
        Listen(query, onSnapshot, onError, FrameDelivery.DirectBuffer, observer: null, frames: ResolveQueryFrames());

    /// <summary>Listens to one document. Dispose the result to stop listening.</summary>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen (for example, the Firestore instance was terminated). The message is Firestore's
    /// reason, the Java exception is the inner exception, and nothing stays registered.
    /// </exception>
    public static IDisposable Listen(
        DocumentReference document, Action<FirestoreDocumentSnapshot> onSnapshot, Action<Exception> onError) =>
        Listen(document, onSnapshot, onError, FrameDelivery.DirectBuffer, observer: null);

    /// <summary>Listens to a query, optionally including metadata-only snapshots. Dispose to stop listening.</summary>
    /// <remarks>
    /// After the first snapshot, each one is built from the previous snapshot and the documents that changed, a
    /// metadata-only snapshot included (see the class remarks, which also name the switch that restores full
    /// frames). <paramref name="includeMetadataChanges"/> decides which snapshots <c>onSnapshot</c> is called for, as
    /// it does for an ordinary Firestore listener.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen (for example, the Firestore instance was terminated).
    /// </exception>
    public static IDisposable Listen(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError, bool includeMetadataChanges) =>
        Listen(query, onSnapshot, onError, FrameDelivery.DirectBuffer, observer: null, includeMetadataChanges,
            frames: ResolveQueryFrames());

    /// <summary>Listens to a document, optionally including metadata-only snapshots. Dispose to stop listening.</summary>
    /// <remarks>Each callback encodes and decodes the full document, even when only metadata changed.</remarks>
    /// <exception cref="InvalidOperationException">
    /// Firestore refused to listen (for example, the Firestore instance was terminated).
    /// </exception>
    public static IDisposable Listen(
        DocumentReference document, Action<FirestoreDocumentSnapshot> onSnapshot, Action<Exception> onError,
        bool includeMetadataChanges) =>
        Listen(document, onSnapshot, onError, FrameDelivery.DirectBuffer, observer: null, includeMetadataChanges);

    // frames is the caller's own choice here and nothing overrides it: neither the switch nor QueryFramesOverride,
    // which only the public overloads read (through ResolveQueryFrames). includeMetadataChanges is always what the app
    // asked for. In a changes mode the shim registers with metadata changes whatever it says, and uses it to decide
    // which snapshots the app is shown.
    internal static IDisposable Listen(
        Query query,
        Action<FirestoreQuerySnapshot> onSnapshot,
        Action<Exception> onError,
        FrameDelivery delivery,
        IFrameObserver? observer,
        bool includeMetadataChanges = false, bool timeDispatch = false,
        QueryFrames frames = QueryFrames.Full, QueryFrameState? state = null)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(onSnapshot);
        ArgumentNullException.ThrowIfNull(onError);
        FrameReceiver.FrameDecoder decode;
        QueryFrameState? frameState = null;
        if (frames == QueryFrames.Full)
        {
            // Each frame stands alone and is always one the app is shown, so nothing is kept between frames. A state
            // would never be written, and its counters would read as if no changes-only frame had ever been sent, so a
            // caller that passes one without asking for changes is told now.
            if (state is not null)
                throw new ArgumentException("A query frame state is only used in changes mode; full frames keep nothing between frames.", nameof(state));
            decode = DecodeFullQuery;
        }
        else if (frames is QueryFrames.Changes or QueryFrames.ChangesAlways)
        {
            // This listener's frames are decoded in order against its last result, which the state holds, and each
            // says whether the app is shown it. The state is claimed before the receiver exists, so one that already
            // has a listener is refused with nothing allocated or registered.
            frameState = state ?? new QueryFrameState();
            frameState.Claim();
            decode = frameState.Decode;
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(frames), frames, "Unknown query frames.");
        }

        try
        {
            var receiver = new FrameReceiver(
                decode,
                snapshot => onSnapshot((FirestoreQuerySnapshot)snapshot),
                onError,
                observer);
            // Full mode calls the shim's original overloads, as it always has. The changes modes pass the app's own
            // includeMetadataChanges beside the mode.
            return Register(receiver, () => (frames, timeDispatch && receiver.Timed) switch
            {
                (QueryFrames.Full, true) =>
                    PeerlessListeners.ListenScheduled(query, receiver, (int)delivery, includeMetadataChanges),
                (QueryFrames.Full, false) =>
                    PeerlessListeners.Listen(query, receiver, (int)delivery, receiver.Timed, includeMetadataChanges),
                (_, true) =>
                    PeerlessListeners.ListenScheduled(query, receiver, (int)delivery, includeMetadataChanges, (int)frames),
                (_, false) =>
                    PeerlessListeners.Listen(query, receiver, (int)delivery, receiver.Timed, includeMetadataChanges, (int)frames),
            });
        }
        catch
        {
            // No listener came of it, and Register has already stopped the receiver, so the state goes back to the
            // caller: a retry with it must get Firestore's answer again, not "already belongs to a listener". (If a
            // frame did arrive before registration failed, the state has a result and stays claimed.)
            frameState?.Unclaim();
            throw;
        }
    }

    internal static IDisposable Listen(
        DocumentReference document,
        Action<FirestoreDocumentSnapshot> onSnapshot,
        Action<Exception> onError,
        FrameDelivery delivery,
        IFrameObserver? observer,
        bool includeMetadataChanges = false)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(onSnapshot);
        ArgumentNullException.ThrowIfNull(onError);
        var receiver = new FrameReceiver(
            DecodeDocument,
            snapshot => onSnapshot((FirestoreDocumentSnapshot)snapshot),
            onError,
            observer);
        return Register(receiver, () => PeerlessListeners.Listen(document, receiver, (int)delivery, receiver.Timed, includeMetadataChanges));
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

    // If addSnapshotListener itself throws, nothing was registered and Java kept no reference to the receiver: it is
    // stopped and its peer released, so nothing stays allocated or registered. Only Firestore's refusals,
    // IllegalStateException (a terminated instance, a limitToLast query without orderBy), become the
    // InvalidOperationException the iOS listener throws; anything else is rethrown as it is. Once it has succeeded,
    // Java holds the receiver, so a later failure stops the receiver (which removes the registration once) but never
    // disposes its peer under Java.
    private static Registration Register(FrameReceiver receiver, Func<IListenerRegistration> listen)
    {
        IListenerRegistration registration;
        try
        {
            registration = listen();
        }
        catch (Java.Lang.IllegalStateException exception)
        {
            receiver.Abandon();
            throw new InvalidOperationException(exception.Message ?? "Firestore refused to listen.", exception);
        }
        catch
        {
            receiver.Abandon();
            throw;
        }

        try
        {
            receiver.Attach(registration);
            return new Registration(receiver);
        }
        catch
        {
            // Attach records the remover before anything in it can throw, so Stop removes the registration exactly
            // once, through the gate, even when Attach already removed it.
            receiver.Stop();
            throw;
        }
    }

    private sealed class Registration(FrameReceiver receiver) : IDisposable
    {
        public void Dispose() => receiver.Stop();
    }
}
