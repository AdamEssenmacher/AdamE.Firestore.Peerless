package com.adame.firestore.peerless;

import android.os.Debug;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.google.firebase.firestore.DocumentChange;
import com.google.firebase.firestore.DocumentReference;
import com.google.firebase.firestore.DocumentSnapshot;
import com.google.firebase.firestore.EventListener;
import com.google.firebase.firestore.FirebaseFirestoreException;
import com.google.firebase.firestore.ListenerRegistration;
import com.google.firebase.firestore.MetadataChanges;
import com.google.firebase.firestore.Query;
import com.google.firebase.firestore.QuerySnapshot;
import com.google.firebase.firestore.SnapshotMetadata;

import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.util.List;
import java.util.concurrent.Executor;

/**
 * Registers Firestore listeners whose snapshots are encoded here, on the callback thread, and delivered to .NET as
 * frames: one per snapshot, except that a query listener in a changes mode sends none for some of the snapshots the
 * app isn't shown (see {@link #FRAMES_CHANGES}). Callbacks run where Firestore runs them by default (the main
 * thread), the same as an ordinary {@code addSnapshotListener}.
 */
public final class PeerlessListeners {
    /** Deliver each frame as a new {@code byte[]}, which .NET copies into a managed array. */
    public static final int DELIVERY_BYTE_ARRAY = 0;

    /** Deliver each frame in a reused direct buffer whose address .NET reads in place: no copy, no object per frame. */
    public static final int DELIVERY_DIRECT_BUFFER = 1;

    /** {@link FrameSink#onError} code for the shim's own failure to encode a snapshot (Firestore's codes are ≥ 0). */
    public static final int ERROR_ENCODING_FAILED = -1;

    /**
     * Encode every query snapshot in full, as format 1.0: what any decoder reads. The listener is registered with
     * exactly the metadata option it was given, and nothing is kept between snapshots. What the overloads without a
     * {@code frames} argument use, and what .NET asks for when the app has switched changes-only frames off.
     */
    public static final int FRAMES_FULL = 0;

    /**
     * Encode a query snapshot as only its changes since the listener's previous frame when that is safe, and in full
     * otherwise (docs/wire-format.md, "Version 1.1"). What .NET asks for by default for a query listener. Every frame
     * is format 1.1 and carries a sequence, and .NET must decode the listener's frames in order with the previous
     * result at hand.
     *
     * <p>The listener is registered with metadata changes whatever {@code includeMetadataChanges} says, because only
     * then is every document the SDK replaces handed to the encoder. {@code includeMetadataChanges} still says which
     * snapshots the app is shown: the encoder works out which of them the SDK would have raised to a listener
     * registered the way the app asked, and for the others either sends nothing or sends a frame marked as not
     * raised, which .NET applies to the result it keeps without calling the app.
     *
     * <p>After a snapshot whose change list was large (for documents changed in place: more than half of the result
     * changed; see {@code Encoder.large}), the next few that could have been changes-only frames are sent in full
     * without asking Firestore what changed: one at first, then two, then four each time it happens again. Those are
     * sent in full whatever they hold, a change of one document too. The first snapshot it does ask about whose list
     * isn't large ends that.
     */
    public static final int FRAMES_CHANGES = 1;

    /**
     * As {@link #FRAMES_CHANGES}, but never backing off: what changed is asked on every snapshot however much the
     * last ones changed, so tests get a changes-only frame wherever the encoder would consider one. Which snapshots
     * the app is shown, and the snapshots sent in full for their sizes alone, are the same.
     */
    public static final int FRAMES_CHANGES_ALWAYS = 2;

    private PeerlessListeners() {
    }

    @NonNull
    public static ListenerRegistration listen(@NonNull Query query, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges) {
        return listen(query, sink, delivery, timed, includeMetadataChanges, FRAMES_FULL);
    }

    /**
     * {@code frames} is one of the {@code FRAMES_} constants. {@code includeMetadataChanges} is what the app asked
     * for: with {@link #FRAMES_FULL} it is how the listener is registered, and in the changes modes it decides which
     * snapshots the app is shown.
     */
    @NonNull
    public static ListenerRegistration listen(@NonNull Query query, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges, int frames) {
        return listenQuery(query, sink, delivery, timed, includeMetadataChanges, frames, null);
    }

    /** Internal benchmark only. Post to the same main looper, recording when Firestore requests dispatch. */
    @NonNull
    public static ListenerRegistration listenScheduled(@NonNull Query query, @NonNull FrameSink sink,
                                                       int delivery, boolean includeMetadataChanges) {
        return listenScheduled(query, sink, delivery, includeMetadataChanges, FRAMES_FULL);
    }

    /** Internal benchmark only. {@code frames} is one of the {@code FRAMES_} constants. */
    @NonNull
    public static ListenerRegistration listenScheduled(@NonNull Query query, @NonNull FrameSink sink,
                                                       int delivery, boolean includeMetadataChanges, int frames) {
        return listenQuery(query, sink, delivery, true, includeMetadataChanges, frames,
                new QueryDispatch(com.google.android.gms.tasks.TaskExecutors.MAIN_THREAD));
    }

    public static long dispatchStartNanos() {
        return QueryDispatch.startNanos();
    }

    // The encoder is complete, frames mode included, before addSnapshotListener can deliver anything: Firestore may
    // run the first callback before this method returns. Both overloads used here call back on the main thread, one
    // snapshot at a time and in order, which is what lets a changes-only frame build on the frame before it.
    private static ListenerRegistration listenQuery(Query query, FrameSink sink, int delivery, boolean timed,
                                                     boolean includeMetadataChanges, int frames,
                                                     @Nullable Executor executor) {
        Encoder encoder = BuildConfig.TRACE_RACE
                ? new DiagnosticEncoder(sink, delivery, timed, frames, includeMetadataChanges)
                : new Encoder(sink, delivery, timed, frames, includeMetadataChanges);
        MetadataChanges metadata = registration(includeMetadataChanges, frames);
        // The callback is the encoder's own method, so the unit tests run exactly what a listener runs.
        EventListener<QuerySnapshot> listener = new EventListener<QuerySnapshot>() {
            @Override
            public void onEvent(@Nullable QuerySnapshot snapshot, @Nullable FirebaseFirestoreException error) {
                encoder.onQueryEvent(snapshot, error);
            }
        };
        return executor == null ? query.addSnapshotListener(metadata, listener)
                : query.addSnapshotListener(executor, metadata, listener);
    }

    // How a query listener is registered with the SDK. A listener that sends full frames is registered the way the
    // app asked. One in a changes mode always listens with metadata changes: the SDK replaces a document when only
    // its pending state changes, and hands the new one only to such a listener. A local write whose data the SDK's
    // comparison calls equal to what was there (on Android, a NaN with another payload) changes nothing else, so an
    // encoder registered without them would never be given the document, and .NET would keep the old value.
    // Package-private for its unit tests.
    static MetadataChanges registration(boolean includeMetadataChanges, int frames) {
        return includeMetadataChanges || frames != FRAMES_FULL ? MetadataChanges.INCLUDE : MetadataChanges.EXCLUDE;
    }

    @NonNull
    public static ListenerRegistration listen(@NonNull DocumentReference document, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges) {
        MetadataChanges metadata = includeMetadataChanges ? MetadataChanges.INCLUDE : MetadataChanges.EXCLUDE;
        return document.addSnapshotListener(metadata, documentListener(sink, delivery, timed));
    }

    // Package-private for its unit tests: DocumentReference is final, so they can't stand in for one to catch the
    // listener that listen registers.
    static EventListener<DocumentSnapshot> documentListener(FrameSink sink, int delivery, boolean timed) {
        Encoder encoder = new Encoder(sink, delivery, timed);
        return new EventListener<DocumentSnapshot>() {
            @Override
            public void onEvent(@Nullable DocumentSnapshot snapshot, @Nullable FirebaseFirestoreException error) {
                long start = encoder.timed ? System.nanoTime() : 0;
                long cpu = encoder.timed ? Debug.threadCpuTimeNanos() : 0;
                if (snapshot == null) {
                    encoder.fail(error);
                    return;
                }
                try {
                    encoder.writer.writeDocumentSnapshot(snapshot);
                } catch (RuntimeException | AssertionError | OutOfMemoryError failure) {
                    // AssertionError: see onQueryEvent.
                    encoder.encodingFailed(failure);
                    return;
                }
                encoder.deliver(start, cpu);
            }
        };
    }

    // Keep the trace identity out of the ordinary encoder and the callback closure. The diagnostic
    // build captures it once at registration, even if the first callback precedes Listen returning.
    private static final class DiagnosticEncoder extends Encoder {
        @Nullable private final String identity;

        DiagnosticEncoder(FrameSink sink, int delivery, boolean timed, int frames, boolean appMetadata) {
            super(sink, delivery, timed, frames, appMetadata);
            identity = timed ? System.getProperty("peerless.race") : null;
        }

        @Override
        void trace(String stage) {
            if (identity != null)
                android.util.Log.i("PeerlessBench", identity + " ns=" + System.nanoTime() + " native " + stage);
        }
    }

    // Package-private for its unit tests.
    static class Encoder {
        // Buffers above this size are shrunk once frames have been much smaller for a while, so one huge snapshot
        // doesn't pin its memory (the writer's array plus the direct buffer) for the rest of the listener's life. In a
        // changes mode it takes a small full frame to start with, because only that says the result has become small:
        // see deliver.
        static final int SHRINK_ABOVE = 1024 * 1024;
        static final int SHRINK_AFTER_FRAMES = 8;
        // The most snapshots in a row sent in full without asking the SDK what changed. While a result keeps changing
        // wholesale a larger maximum saves a little; once that stops, each snapshot still to be sent in full is a
        // whole result for what may be one document. By the measured price of each kind of frame, this maximum costs
        // the least over runs of 1 to 60 wholesale changes followed by 24 single-document ones.
        static final int MAX_BACKOFF = 4;
        // The longest change list that notRaisedCap allows whatever the size of the result.
        static final int MIN_NOT_RAISED_CAP = 32;
        // A back-off earned over a result of at most this many documents is forgotten when the result more than
        // doubles. Over so few, nearly every change is a large one, and each full frame costs next to nothing; it
        // must not make a result that has since grown pay for full frames.
        static final int SMALL_BASE = 32;

        final FrameWriter writer = new FrameWriter();
        final boolean timed;
        private final FrameSink sink;
        private final int delivery;
        private final int frames;
        // Whether the app asked for metadata changes. In a changes mode the listener is registered with them either
        // way, so this is all that says which snapshots the app is shown.
        private final boolean appMetadata;
        @Nullable
        private ByteBuffer direct;
        private int smallFrames;
        private int largestRecentFrame;

        // Changes mode only (never written with FRAMES_FULL), and callback thread only, like the writer. Those that
        // aren't private are read by the unit tests.
        // About the last frame sent: whether the next snapshot may be encoded against it, and how many documents its
        // result had. A callback that sends nothing because no document was replaced leaves both standing, so the
        // base is always the documents of the snapshot before the one being encoded.
        boolean baseValid;
        int baseCount;
        // Frames sent so far, which is the next frame's sequence. Wraps; the decoder compares modulo 2^32.
        int sent;
        // About the last snapshot the callback was given, whether or not anything was sent for it: the SDK's change
        // lists are against that snapshot, and so is its rule for which snapshots a listener is shown.
        private boolean seenFirst;
        private boolean prevPending;
        private boolean prevFromCache;
        // How many changes the list built for that snapshot had, if the snapshot had pending writes: the list with
        // metadata changes when that was built, else the one without when that was, else 0. 0 too when it had none.
        // It says about how long the list of the next snapshot is if that is the acknowledgement: see encodeQuery.
        private int prevPendingChanges;
        // FRAMES_CHANGES only. The SDK's change list costs about as much per change as encoding and decoding the
        // document, so when most of a result keeps changing, asking for it is the cost to avoid, and that has to be
        // decided before its size is known. quiet is how many snapshots that could have been changes-only frames are
        // still to be sent in full without asking; backoff is how many the last large list asked for, doubled by
        // the next large list and forgotten at the first one that isn't. A snapshot sent that way isn't looked at,
        // so one that changed little is sent in full all the same and ends nothing: only a list that was asked for
        // can. Nothing here runs out with time either. Only snapshots the app is shown take part: one it isn't
        // shown neither uses up a quiet snapshot nor starts, lengthens or ends a back-off (though it may make the
        // next full frame one that does: see baseLostToBackOff).
        int quiet;
        int backoff;
        // Set when a snapshot the app isn't shown cost the base because of the back-off: its list wasn't asked for,
        // so the documents it replaced couldn't be sent. The full frame that the next snapshot the app is shown
        // then has to be is the back-off's doing like any quiet one, and uses one up. Without this a listener whose
        // snapshots are the app's own writes and their acknowledgements would never stop backing off: each
        // acknowledgement gives the base up, and each write, sent in full for want of a base, would leave quiet as
        // it found it. Cleared by the next frame sent.
        private boolean baseLostToBackOff;
        // About the frame now in the writer, which becomes the base when it is sent, and what quiet and backoff
        // become then: a snapshot that isn't sent leaves both as they were.
        private int encodedCount;
        private boolean encodedChanges;
        private int encodedQuiet;
        private int encodedBackoff;

        Encoder(FrameSink sink, int delivery, boolean timed) {
            this(sink, delivery, timed, FRAMES_FULL, false);
        }

        Encoder(FrameSink sink, int delivery, boolean timed, int frames, boolean appMetadata) {
            if (delivery != DELIVERY_BYTE_ARRAY && delivery != DELIVERY_DIRECT_BUFFER)
                throw new IllegalArgumentException("Unknown delivery " + delivery);
            if (frames != FRAMES_FULL && frames != FRAMES_CHANGES && frames != FRAMES_CHANGES_ALWAYS)
                throw new IllegalArgumentException("Unknown frames " + frames);
            this.sink = sink;
            this.delivery = delivery;
            this.timed = timed;
            this.frames = frames;
            this.appMetadata = appMetadata;
        }

        // A query listener's whole callback. Package-private so the unit tests call it as Firestore does.
        void onQueryEvent(@Nullable QuerySnapshot snapshot, @Nullable FirebaseFirestoreException error) {
            if (BuildConfig.TRACE_RACE)
                trace("entry");
            long start = timed ? System.nanoTime() : 0;
            long cpu = timed ? Debug.threadCpuTimeNanos() : 0;
            // Taken, not read: any way out of this callback that doesn't send a frame leaves the next snapshot
            // without a base, so it is encoded in full. The one exception gives the base back itself: a snapshot
            // the app isn't shown, in which no document was replaced.
            boolean usable = takeBase();
            if (snapshot == null) {
                if (BuildConfig.TRACE_RACE)
                    trace("sdk-error");
                fail(error);
                return;
            }
            boolean encoded;
            try {
                if (BuildConfig.TRACE_RACE)
                    trace("encoding");
                encoded = encodeQuery(snapshot, usable);
            } catch (RuntimeException | AssertionError | OutOfMemoryError failure) {
                // The SDK asserts its own invariants while a document's fields are read too: getData() throws an
                // AssertionError for a value of a type this SDK version doesn't know, or a reference it can't parse.
                // Only the SDK and the writer run in here, never .NET's callback, so no error of the app's is caught.
                if (BuildConfig.TRACE_RACE)
                    trace("encode-error");
                encodingFailed(failure);
                return;
            }
            if (!encoded) {
                // A snapshot the app isn't shown, for which there is nothing to send either. No sequence is taken
                // and the sink isn't called, so .NET never learns of it; the back-off and the count toward shrinking
                // the buffers are as they were.
                if (BuildConfig.TRACE_RACE)
                    trace("not-sent");
                return;
            }
            if (BuildConfig.TRACE_RACE)
                trace("encoded");
            deliver(start, cpu);
        }

        // Only the diagnostic build's encoder says anything, and only that build calls this.
        void trace(String stage) {
        }

        // Whether the last frame sent can be the base of a changes-only frame, asked once at the start of each
        // callback. Asking clears it, and it is set again only by sending a frame, or by encodeQuery for a snapshot
        // the app isn't shown in which no document was replaced: after an SDK error, a snapshot that failed to
        // encode or a buffer that couldn't be allocated, .NET doesn't hold what a changes-only frame would build on.
        boolean takeBase() {
            boolean usable = baseValid;
            baseValid = false;
            return usable;
        }

        // Leaves the snapshot's frame in the writer and answers true, or answers false when nothing is to be sent
        // for it. The frame is the snapshot's changes since the last frame sent when that is safe, the whole result
        // otherwise, and the whole result without looking for a while after most of one changed.
        //
        // In a changes mode the listener hears every snapshot of the query's view, and the app is shown the ones the
        // SDK would have raised to a listener registered the way the app asked. With metadata changes that is all of
        // them. Without, it is the first, and after it each snapshot whose change list without metadata changes
        // isn't empty: one in which a document was added, removed, or changed in what the SDK compares. What is left
        // out is a snapshot where only isFromCache changed, or only the pending state of documents whose data the
        // SDK calls equal. That is decided here and never by comparing values in .NET, because what the SDK calls
        // equal and what a decoded value calls equal differ in both directions.
        boolean encodeQuery(QuerySnapshot snapshot, boolean usable) {
            if (frames == FRAMES_FULL) {
                writer.writeQuery(snapshot);
                return true;
            }
            SnapshotMetadata metadata = snapshot.getMetadata();
            int size = snapshot.size();
            boolean pending = metadata.hasPendingWrites();
            boolean fromCache = metadata.isFromCache();
            // Noted before anything can fail, so the next snapshot is judged against this one whatever becomes of it.
            boolean first = !seenFirst;
            boolean wasPending = prevPending;
            boolean wasFromCache = prevFromCache;
            int written = prevPendingChanges;
            seenFirst = true;
            prevPending = pending;
            prevFromCache = fromCache;
            prevPendingChanges = 0;
            encodedQuiet = quiet;
            encodedBackoff = backoff;

            // A document's pending state changes only between snapshots of which one has pending writes, so with
            // none on either side every change in the list is one the SDK reports without metadata changes too.
            boolean settled = !pending && !wasPending;
            // Shown for certain. The view makes a snapshot only when a document changed or isFromCache did, so a
            // settled one with the same isFromCache has a change the app is told of.
            boolean shown = appMetadata || first || (settled && fromCache == wasFromCache);

            // Whether a changes-only frame may be considered at all, and whether the SDK is asked what changed.
            boolean possible = usable && !sizesSayFull(baseCount, size);
            if (usable && baseCount <= SMALL_BASE && size > 2L * baseCount) {
                encodedQuiet = 0;
                encodedBackoff = 0;
            }
            boolean backingOff = possible && quiet > 0;
            boolean asking = possible && !backingOff;

            // The acknowledgement of a large batch changes as many documents as the batch did, in their pending state
            // alone. When that is more than is sent for a snapshot the app isn't shown, the list a frame would be
            // made from would be built only to be thrown away. So after such a write the SDK is asked first for the
            // list without metadata changes, which for an acknowledgement is empty and costs next to nothing.
            // (written is above zero only after a snapshot with pending writes, and shown is false after one only for
            // an app that didn't ask for metadata changes. A result of another size than the base's has gained or lost
            // a document, which the app is always shown, so then there is nothing to find out first.)
            if (asking && !shown && size == baseCount && written > notRaisedCap(size)) {
                int told = countWithoutMetadata(snapshot);
                if (pending)
                    prevPendingChanges = Math.max(told, 0);
                // Not shown: nothing is sent and the base is given up, as it would be with the other list in hand.
                // This isn't the back-off's doing, so the back-off and what it lost are left as they were.
                if (told == 0)
                    return false;
                shown = true;
            }

            List<DocumentChange> changes = null;
            if (asking) {
                try {
                    changes = changesWithMetadata(snapshot);
                } catch (RuntimeException | AssertionError | OutOfMemoryError ignored) {
                    // The SDK asserts its own invariants while building the list, and the list of a large change is
                    // itself large; the full frame needs neither.
                }
            }

            if (changes == null) {
                // No list to send, so the only question is whether the app is shown this snapshot. The base, when
                // there is one, holds the documents of the snapshot before, so a result of another size has gained
                // or lost a document, which is always shown; that spares the list of a result that was sent in full
                // precisely because it changed so much. Otherwise the SDK is asked for the list it would have given
                // the app's own listener. That costs next to nothing for the changes the list leaves out, and for the
                // ones it has as much as any list, though all that is wanted of it is whether it is empty. So an app
                // without metadata changes that keeps writing more than notRaisedCap allows of one result pays, for
                // each write, for this list and then for a full frame, because the acknowledgement before it gave the
                // base up: more than a listener that sends full frames throughout. The SDK has no cheaper answer.
                if (!shown && !(usable && size != baseCount)) {
                    int told = countWithoutMetadata(snapshot);
                    if (pending)
                        prevPendingChanges = Math.max(told, 0);
                    if (told == 0) {
                        // With nothing pending on either side no document was replaced: only isFromCache changed,
                        // which the next frame's metadata brings, and the base is as good as it was. Otherwise
                        // documents were replaced that .NET has now not been given, so the next snapshot the app is
                        // shown goes in full. When that is the back-off's doing (the list wasn't asked for, which
                        // could have been sent or have shown that there was nothing to send), that full frame is to
                        // count as a quiet one.
                        if (settled)
                            baseValid = usable;
                        else if (backingOff)
                            baseLostToBackOff = true;
                        return false;
                    }
                }
                // Sent in full without the list having been looked at, which is the point of backing off: see quiet.
                // (baseLostToBackOff is only ever set with quiet above zero, and nothing changes quiet before the
                // frame that clears it.)
                if (backingOff || baseLostToBackOff)
                    encodedQuiet = quiet - 1;
                writer.writeQuery(snapshot, sent);
                noteEncoded(size, false);
                return true;
            }

            // The list is read to its end, even once it is known to contradict the snapshot, so that the back-off
            // is decided from all of it. On the way it is put through what a decoder will do with it, so a list a
            // decoder would refuse becomes a full frame here and not a failed listener there: the documents are
            // taken out of and put into a list that starts as long as the base, may never outgrow the larger of the
            // two results and must end as long as the new one. Read from SDK 27.3.0 none of these can fail (it
            // lists removals, then additions, then modifications, with indexes into the list as it stands), but an
            // app may run another version.
            int count = changes.size();
            if (pending)
                prevPendingChanges = count;
            int capacity = Math.max(baseCount, size);
            int length = baseCount;
            int removed = 0;
            int structural = 0;
            boolean consistent = true;
            for (int index = 0; index < count; index++) {
                DocumentChange change = changes.get(index);
                int oldIndex = change.getOldIndex();
                int newIndex = change.getNewIndex();
                boolean inPlace = oldIndex >= 0 && oldIndex == newIndex;
                if (oldIndex >= 0 && newIndex < 0)
                    removed++;
                // Everything but a document replaced where it is makes the decoder shift the list.
                if (!inPlace)
                    structural++;
                if (oldIndex < 0 && newIndex < 0) {
                    consistent = false;
                } else if (consistent) {
                    if (oldIndex >= length) {
                        consistent = false;
                    } else if (!inPlace) {
                        if (oldIndex >= 0)
                            length--;
                        if (newIndex >= 0) {
                            if (newIndex > length || length == capacity)
                                consistent = false;
                            else
                                length++;
                        }
                    }
                }
                // Every document of a result has its snapshot's isFromCache, and a snapshot has pending writes when
                // one of its documents does; a decoder refuses a frame that says otherwise.
                if (newIndex >= 0) {
                    SnapshotMetadata document = change.getDocument().getMetadata();
                    if (document.isFromCache() != fromCache || (document.hasPendingWrites() && !pending))
                        consistent = false;
                }
            }
            if (length != size)
                consistent = false;
            int carried = count - removed;
            // A decoder accepts any number of documents replaced where they are, each of which costs it one array
            // slot, but only so many changes that shift the list.
            boolean fits = structural <= FrameWriter.MAX_STRUCTURAL_CHANGES;

            if (!shown) {
                // A removal, an addition or a move is never a change of pending state alone, and nor is anything
                // when nothing is pending on either side. What is left is documents replaced where they are around
                // pending writes: the write itself, which the app is shown, or its acknowledgement, which it isn't
                // unless the data changed too. Only the SDK can tell those apart. (Asked second: the snapshot keeps
                // one list, and this one takes the place of the list in hand.)
                //
                // A list that contradicts its snapshot is believed in none of that. The question is settled as it is
                // without a list: by the sizes, and then by the SDK's own answer.
                boolean raised = consistent
                        ? structural > 0 || (count > 0 && (settled || countWithoutMetadata(snapshot) != 0))
                        : size != baseCount || countWithoutMetadata(snapshot) != 0;
                if (!raised) {
                    if (count == 0) {
                        // No document was replaced: only isFromCache changed. See the same case above. (An empty
                        // list here is a consistent one: for a result of another size it would have been raised.)
                        baseValid = usable;
                        return false;
                    }
                    // Too long to be worth sending (which is only found out here when the snapshot before gave no
                    // warning of it), or not to be trusted: nothing is sent and the base is given up.
                    if (count > notRaisedCap(size) || !consistent)
                        return false;
                    // The documents replaced, for .NET to put in the result it keeps without telling the app.
                    writer.writeQueryChanges(snapshot, changes, carried, sent, baseCount, true);
                    noteEncoded(size, true);
                    return true;
                }
            }

            if (frames == FRAMES_CHANGES) {
                encodedBackoff = large(count, carried, structural, size) ? nextBackoff(backoff) : 0;
                encodedQuiet = encodedBackoff;
            }
            // The list is paid for by now. For documents changed in place, a changes-only frame made from it was
            // measured to cost about what the full frame does even when it carries the whole result, so nothing is
            // gained by falling back. (Not measured: moves, or more than 50 documents added or removed.)
            if (fits && consistent) {
                writer.writeQueryChanges(snapshot, changes, carried, sent, baseCount, false);
                noteEncoded(size, true);
                return true;
            }
            writer.writeQuery(snapshot, sent);
            noteEncoded(size, false);
            return true;
        }

        // The two things asked of the SDK about a snapshot. Each builds a list, and a snapshot keeps only the last
        // one it built. Separate methods so the unit tests can count the calls and make them fail.

        // Every document the SDK replaced since the snapshot before, in the order and with the indexes a decoder
        // applies. A document whose pending state alone changed is in it, as modified where it is.
        List<DocumentChange> changesWithMetadata(QuerySnapshot snapshot) {
            return snapshot.getDocumentChanges(MetadataChanges.INCLUDE);
        }

        // The list a listener registered without metadata changes gets. The SDK passes over a change of pending
        // state alone before doing any work for it, so asking is nearly free when the list comes out empty. When it
        // doesn't, it costs as much per change as the other list.
        List<DocumentChange> changesWithoutMetadata(QuerySnapshot snapshot) {
            return snapshot.getDocumentChanges(MetadataChanges.EXCLUDE);
        }

        // How many changes a listener registered without metadata changes would be given with this snapshot. The SDK
        // raises the snapshot to such a listener, once it has had its first, unless that is 0. If the SDK can't say
        // (it asserts its own invariants while building this list too, and may run out of memory for it) the answer
        // is -1, and the app is shown the snapshot: its content is right either way, and a snapshot too many is
        // better than a change the app never hears of.
        private int countWithoutMetadata(QuerySnapshot snapshot) {
            try {
                return changesWithoutMetadata(snapshot).size();
            } catch (RuntimeException | AssertionError | OutOfMemoryError ignored) {
                return -1;
            }
        }

        // The most changes a frame may list for a snapshot the app isn't shown, over a result of this many documents.
        // The app never sees such a frame; what it buys is a base for the next snapshot. With it, a batch written here
        // and its acknowledgement cost three change lists (two for the write, one for the acknowledgement) and two
        // frames that carry the batch. Without it they cost one list and a full frame. A list costs about as much per
        // change as encoding and decoding the document, so past a quarter of the result giving the base up is the
        // cheaper of the two. Plain int, so tests can call it.
        static int notRaisedCap(int size) {
            return Math.max(MIN_NOT_RAISED_CAP, size / 4);
        }

        // Whether the sizes of the base and of the new result alone say the snapshot is sent in full, before the
        // SDK is asked for anything. Against an empty base the SDK would list every document as added, in time
        // linear in the result. An emptied result is a full frame with nothing in it. A result less than half or
        // more than twice the size of the base has a list of removals or additions that is certainly large (see
        // large), so the full frame is the cheaper one. And sizes further apart than the structural changes a
        // decoder accepts need at least that many, so the list could never be sent. Plain ints, so tests can call it.
        static boolean sizesSayFull(int baseCount, int size) {
            return baseCount == 0 || size == 0 || 2L * size < baseCount || size > 2L * baseCount
                    || Math.abs((long) size - baseCount) > FrameWriter.MAX_STRUCTURAL_CHANGES;
        }

        // Whether a change list was costly enough to stop asking for a while: its entries and the documents it
        // carries together outnumber the result, which for documents changed in place is more than half of it. A
        // list of removals that leaves a small result counts too, because building the list was the cost. Plain
        // ints, so tests can call it.
        static boolean large(int changes, int carried, int size) {
            return (long) changes + carried > size;
        }

        // The same for a list whose structural changes (removals, additions and moves) were counted. One with more
        // of them than a decoder accepts is paid for and then sent in full, so it is large as well when those
        // changes are more than a quarter of the result. Over a result many times that, the full frames a back-off
        // sends would cost far more than the lists it saves.
        static boolean large(int changes, int carried, int structural, int size) {
            return large(changes, carried, size)
                    || (structural > FrameWriter.MAX_STRUCTURAL_CHANGES && 4L * structural > size);
        }

        // How many snapshots to send in full without asking after one more large list: 1, 2, 4, 4, ...
        static int nextBackoff(int backoff) {
            return backoff == 0 ? 1 : Math.min(2 * backoff, MAX_BACKOFF);
        }

        // What the frame now in the writer holds: its result's size, and whether it is a changes-only frame.
        // Package-private for tests, which fill the writer themselves.
        void noteEncoded(int count, boolean changes) {
            encodedCount = count;
            encodedChanges = changes;
        }

        void deliver(long start, long cpuAtStart) {
            long encodeNanos = timed ? System.nanoTime() - start : 0;
            long encodeCpuNanos = timed ? Debug.threadCpuTimeNanos() - cpuAtStart : 0;
            int length = writer.length();
            // Read before the frame is sent: a callback .NET runs for it may bring the next snapshot through here.
            boolean changes = encodedChanges;
            if (delivery == DELIVERY_BYTE_ARRAY) {
                byte[] copy;
                try {
                    copy = writer.toByteArray();
                } catch (OutOfMemoryError failure) {
                    encodingFailed(failure);
                    return;
                }
                send(copy, length, start, cpuAtStart, encodeNanos, encodeCpuNanos);
                countTowardShrinking(changes, length);
                return;
            }

            ByteBuffer buffer = direct;
            if (buffer == null || buffer.capacity() < length) {
                try {
                    buffer = allocateDirect(capacityFor(length));
                } catch (RuntimeException | OutOfMemoryError failure) {
                    encodingFailed(failure);
                    return;
                }
                direct = buffer;
                sink.onBuffer(buffer);
            }
            buffer.clear();
            buffer.put(writer.buffer(), 0, length);
            send(null, length, start, cpuAtStart, encodeNanos, encodeCpuNanos);
            countTowardShrinking(changes, length);
        }

        // A changes-only frame is usually far smaller than its result's full frame, so its size alone doesn't say that
        // the buffers a full frame needs have gone idle: it starts no run of small frames. A small full frame does say
        // so, because it is the whole result, and the changes-only frames after it carry the run on (as many small ones
        // as it takes, or one that needs the buffers and ends it). So a result that has become small gives its buffers
        // up once one full frame has shown it to be. One that shrinks by changes-only frames alone keeps them until a
        // full frame is sent.
        private void countTowardShrinking(boolean changes, int length) {
            if (!changes || smallFrames > 0)
                shrinkIfIdle(length);
        }

        private void send(@Nullable byte[] frame, int length, long start, long cpu, long encodeNanos, long encodeCpuNanos) {
            // The frame becomes the base before .NET sees it, and none of this is written again after the sink
            // returns, so a snapshot delivered from inside .NET's callback is encoded against this frame.
            if (frames != FRAMES_FULL) {
                sent++;
                baseCount = encodedCount;
                baseValid = true;
                quiet = encodedQuiet;
                backoff = encodedBackoff;
                baseLostToBackOff = false;
            }
            if (timed)
                sink.onTimedFrame(frame, length, start, cpu, encodeNanos, encodeCpuNanos);
            else
                sink.onFrame(frame, length);
        }

        // After SHRINK_AFTER_FRAMES frames in a row that each used under a quarter of a buffer above SHRINK_ABOVE,
        // the writer's array is cut to fit the largest of them and the direct buffer is replaced at once by one of the
        // same fitting size, handed to .NET, which releases its reference to the old one then (not at the next frame,
        // which may never come). The frame has already been delivered, so a failed allocation here must not escape:
        // whatever couldn't be replaced stays in use, and the next run of small frames tries again.
        private void shrinkIfIdle(int length) {
            int capacity = Math.max(writer.capacity(), direct == null ? 0 : direct.capacity());
            if (capacity <= SHRINK_ABOVE || length >= capacity / 4) {
                smallFrames = 0;
                largestRecentFrame = 0;
                return;
            }
            largestRecentFrame = Math.max(largestRecentFrame, length);
            if (++smallFrames < SHRINK_AFTER_FRAMES)
                return;
            int fitting = capacityFor(largestRecentFrame);
            smallFrames = 0;
            largestRecentFrame = 0;
            ByteBuffer smaller = null;
            try {
                shrinkWriter(fitting);
                if (direct != null && direct.capacity() > SHRINK_ABOVE)
                    smaller = allocateDirect(fitting);
            } catch (RuntimeException | OutOfMemoryError failure) {
                return;
            }
            if (smaller != null) {
                direct = smaller;
                sink.onBuffer(smaller);
            }
        }

        // The two allocations a shrink makes, overridden by tests to fail.
        void shrinkWriter(int capacity) {
            writer.shrinkTo(capacity);
        }

        ByteBuffer allocateDirect(int capacity) {
            return ByteBuffer.allocateDirect(capacity).order(ByteOrder.LITTLE_ENDIAN);
        }

        // The next power of two, at least 64 KB, without overflowing: above 2^30 it is exactly the frame's size.
        static int capacityFor(int length) {
            return length > (1 << 30)
                    ? length
                    : Math.max(64 * 1024, Integer.highestOneBit(Math.max(1, length - 1)) << 1);
        }

        // .NET stops the listener when it hears this. Exceptions thrown by .NET callbacks are not caught here: like an
        // exception from an ordinary Firestore listener, they propagate and crash the process.
        void encodingFailed(Throwable failure) {
            writer.reset();
            String message = failure.getMessage();
            sink.onError(ERROR_ENCODING_FAILED, failure.getClass().getSimpleName() + (message == null ? "" : ": " + message),
                    failure, typeName(failure), null);
        }

        void fail(@Nullable FirebaseFirestoreException error) {
            if (error == null) {
                sink.onError(FirebaseFirestoreException.Code.UNKNOWN.value(), "Firestore sent neither a snapshot nor an error.", null,
                        null, null);
            } else {
                String message = error.getMessage();
                sink.onError(error.getCode().value(), message == null ? error.getCode().name() : message, error,
                        typeName(error), error.getCode().name());
            }
        }

        // The canonical name, as Plugin.Firebase reports native Auth exceptions. A class without one (anonymous or local) gets
        // its binary name here, where Plugin.Firebase falls back to the .NET type name.
        private static String typeName(Throwable throwable) {
            String canonical = throwable.getClass().getCanonicalName();
            return canonical != null ? canonical : throwable.getClass().getName();
        }
    }
}
