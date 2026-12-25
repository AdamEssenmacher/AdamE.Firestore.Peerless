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
 * Registers Firestore listeners whose snapshots are encoded here, on the callback thread, and delivered to .NET as one
 * frame per snapshot. Callbacks run where Firestore runs them by default (the main thread), the same as an ordinary
 * {@code addSnapshotListener}.
 */
public final class PeerlessListeners {
    /** Deliver each frame as a new {@code byte[]}, which .NET copies into a managed array. */
    public static final int DELIVERY_BYTE_ARRAY = 0;

    /** Deliver each frame in a reused direct buffer whose address .NET reads in place: no copy, no object per frame. */
    public static final int DELIVERY_DIRECT_BUFFER = 1;

    /** {@link FrameSink#onError} code for the shim's own failure to encode a snapshot (Firestore's codes are ≥ 0). */
    public static final int ERROR_ENCODING_FAILED = -1;

    /** Encode every query snapshot in full, as format 1.0: what any decoder reads. The default. */
    public static final int FRAMES_FULL = 0;

    /**
     * Internal prototype. Encode a query snapshot as only its changes since the previous frame when that is safe, and
     * in full otherwise. After a snapshot whose change list was large (for documents changed in place: more than half
     * of the result changed; see {@code Encoder.large}), the next few that could have been changes frames are sent in
     * full without asking Firestore what changed: one at first, then twice as many each time it happens again, up to
     * 16. Those are sent in full whatever they hold, a change of one document too. The first snapshot it does ask
     * about whose list isn't large ends that. In this mode every frame is format 1.1 and carries a sequence, and .NET
     * must decode the listener's frames in order with the previous result at hand.
     */
    public static final int FRAMES_CHANGES = 1;

    /**
     * As {@link #FRAMES_CHANGES}, but asking what changed on every snapshot however much the last ones changed, so
     * tests get a changes frame wherever one is safe.
     */
    public static final int FRAMES_CHANGES_ALWAYS = 2;

    private PeerlessListeners() {
    }

    @NonNull
    public static ListenerRegistration listen(@NonNull Query query, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges) {
        return listen(query, sink, delivery, timed, includeMetadataChanges, FRAMES_FULL);
    }

    /** Internal prototype. {@code frames} is one of the {@code FRAMES_} constants. */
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
    // run the first callback before this method returns.
    private static ListenerRegistration listenQuery(Query query, FrameSink sink, int delivery, boolean timed,
                                                     boolean includeMetadataChanges, int frames,
                                                     @Nullable Executor executor) {
        Encoder encoder = BuildConfig.TRACE_RACE
                ? new DiagnosticEncoder(sink, delivery, timed, frames)
                : new Encoder(sink, delivery, timed, frames);
        MetadataChanges metadata = includeMetadataChanges ? MetadataChanges.INCLUDE : MetadataChanges.EXCLUDE;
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

    @NonNull
    public static ListenerRegistration listen(@NonNull DocumentReference document, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges) {
        Encoder encoder = new Encoder(sink, delivery, timed);
        MetadataChanges metadata = includeMetadataChanges ? MetadataChanges.INCLUDE : MetadataChanges.EXCLUDE;
        return document.addSnapshotListener(metadata, new EventListener<DocumentSnapshot>() {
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
                } catch (RuntimeException | OutOfMemoryError failure) {
                    encoder.encodingFailed(failure);
                    return;
                }
                encoder.deliver(start, cpu);
            }
        });
    }

    // Keep the trace identity out of the ordinary encoder and the callback closure. The diagnostic
    // build captures it once at registration, even if the first callback precedes Listen returning.
    private static final class DiagnosticEncoder extends Encoder {
        @Nullable private final String identity;

        DiagnosticEncoder(FrameSink sink, int delivery, boolean timed, int frames) {
            super(sink, delivery, timed, frames);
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
        // doesn't pin its memory (the writer's array plus the direct buffer) for the rest of the listener's life.
        static final int SHRINK_ABOVE = 1024 * 1024;
        static final int SHRINK_AFTER_FRAMES = 8;
        // The most snapshots in a row sent in full without asking the SDK what changed.
        static final int MAX_BACKOFF = 16;

        final FrameWriter writer = new FrameWriter();
        final boolean timed;
        private final FrameSink sink;
        private final int delivery;
        private final int frames;
        @Nullable
        private ByteBuffer direct;
        private int smallFrames;
        private int largestRecentFrame;

        // Changes mode only (never written with FRAMES_FULL), and callback thread only, like the writer. Those that
        // aren't private are read by the unit tests.
        // About the last frame sent: whether the next snapshot may be encoded against it, how many documents its
        // result had, and whether its snapshot had pending writes.
        private boolean baseValid;
        int baseCount;
        boolean basePending;
        // Frames sent so far, which is the next frame's sequence. Wraps; the decoder compares modulo 2^32.
        int sent;
        // FRAMES_CHANGES only. The SDK's change list costs about as much per change as encoding and decoding the
        // document, so when most of a result keeps changing, asking for it is the cost to avoid, and that has to be
        // decided before its size is known. quiet is how many snapshots that could have been changes frames are
        // still to be sent in full without asking; backoff is how many the last large list asked for, doubled by
        // the next large list and forgotten at the first one that isn't. A snapshot sent that way isn't looked at,
        // so one that changed little is sent in full all the same and ends nothing: only a list that was asked for
        // can. Nothing here runs out with time either.
        int quiet;
        int backoff;
        // About the frame now in the writer, which becomes the base when it is sent, and what quiet and backoff
        // become then: a snapshot that isn't sent leaves both as they were.
        private int encodedCount;
        private boolean encodedPending;
        private boolean encodedChanges;
        private int encodedQuiet;
        private int encodedBackoff;

        Encoder(FrameSink sink, int delivery, boolean timed) {
            this(sink, delivery, timed, FRAMES_FULL);
        }

        Encoder(FrameSink sink, int delivery, boolean timed, int frames) {
            if (delivery != DELIVERY_BYTE_ARRAY && delivery != DELIVERY_DIRECT_BUFFER)
                throw new IllegalArgumentException("Unknown delivery " + delivery);
            if (frames != FRAMES_FULL && frames != FRAMES_CHANGES && frames != FRAMES_CHANGES_ALWAYS)
                throw new IllegalArgumentException("Unknown frames " + frames);
            this.sink = sink;
            this.delivery = delivery;
            this.timed = timed;
            this.frames = frames;
        }

        // A query listener's whole callback. Package-private so the unit tests call it as Firestore does.
        void onQueryEvent(@Nullable QuerySnapshot snapshot, @Nullable FirebaseFirestoreException error) {
            if (BuildConfig.TRACE_RACE)
                trace("entry");
            long start = timed ? System.nanoTime() : 0;
            long cpu = timed ? Debug.threadCpuTimeNanos() : 0;
            // Taken, not read: any way out of this callback that doesn't send a frame leaves the next snapshot
            // without a base, so it is encoded in full.
            boolean usable = takeBase();
            if (snapshot == null) {
                if (BuildConfig.TRACE_RACE)
                    trace("sdk-error");
                fail(error);
                return;
            }
            try {
                if (BuildConfig.TRACE_RACE)
                    trace("encoding");
                encodeQuery(snapshot, usable);
            } catch (RuntimeException | OutOfMemoryError failure) {
                if (BuildConfig.TRACE_RACE)
                    trace("encode-error");
                encodingFailed(failure);
                return;
            }
            if (BuildConfig.TRACE_RACE)
                trace("encoded");
            deliver(start, cpu);
        }

        // Only the diagnostic build's encoder says anything, and only that build calls this.
        void trace(String stage) {
        }

        // Whether the last frame sent can be the base of a changes frame, asked once at the start of each callback.
        // Asking clears it, and only sending a frame sets it again: after an SDK error, a snapshot that failed to
        // encode or a buffer that couldn't be allocated, .NET doesn't hold what a changes frame would build on.
        boolean takeBase() {
            boolean usable = baseValid;
            baseValid = false;
            return usable;
        }

        // Leaves the snapshot's frame in the writer: its changes since the last frame sent when that is safe, the
        // whole result otherwise, and the whole result without looking for a while after most of one changed.
        void encodeQuery(QuerySnapshot snapshot, boolean usable) {
            if (frames == FRAMES_FULL) {
                writer.writeQuery(snapshot);
                return;
            }
            SnapshotMetadata metadata = snapshot.getMetadata();
            int size = snapshot.size();
            boolean pending = metadata.hasPendingWrites();
            encodedQuiet = quiet;
            encodedBackoff = backoff;
            // An empty base is sent in full: the SDK would list every document as added, in time linear in the result.
            // Pending writes on either side are sent in full too. A changes frame gives every document its snapshot's
            // one metadata, with nothing pending. And the SDK's change list leaves out a document whose pending state
            // is all that changed, though the SDK has replaced it with one whose data may differ in bits it doesn't
            // compare (a NaN's payload). With nothing pending before or after, a document the list doesn't mention is
            // the one .NET already holds, with one exception this test doesn't close: a listener registered without
            // metadata changes gets no snapshot for a local write that changes only such bits, or for its
            // acknowledgement, so .NET keeps the old ones until the document changes or a full frame is sent
            // (docs/wire-format.md).
            if (usable && baseCount > 0 && !basePending && !pending) {
                List<DocumentChange> changes = null;
                if (quiet > 0) {
                    // Sent in full without asking for the list, which is the point: see quiet.
                    encodedQuiet = quiet - 1;
                } else {
                    try {
                        changes = snapshot.getDocumentChanges();
                    } catch (RuntimeException | AssertionError ignored) {
                        // The SDK asserts its own invariants while building the list; the full frame doesn't need it.
                    }
                }
                if (changes != null) {
                    int count = changes.size();
                    // A list longer than a decoder accepts can't be a changes frame. It is still read, so that its
                    // removals are counted for the back-off.
                    boolean fits = count <= FrameWriter.MAX_CHANGES;
                    int added = 0;
                    int removed = 0;
                    boolean consistent = true;
                    // Read to its end even once it is known to contradict the snapshot, so every removal is counted.
                    for (int index = 0; index < count; index++) {
                        DocumentChange change = changes.get(index);
                        int oldIndex = change.getOldIndex();
                        int newIndex = change.getNewIndex();
                        if (oldIndex < 0 && newIndex < 0)
                            consistent = false;
                        else if (oldIndex < 0)
                            added++;
                        else if (newIndex < 0)
                            removed++;
                        // The decoder gives every document of the result the snapshot's own metadata, and refuses
                        // a carried document that says otherwise. Read from SDK 26.0.2 this can't fail, but an app
                        // may run another version, and falling back here beats failing the listener there.
                        if (newIndex >= 0) {
                            SnapshotMetadata document = change.getDocument().getMetadata();
                            if (document.hasPendingWrites() || document.isFromCache() != metadata.isFromCache())
                                consistent = false;
                        }
                    }
                    int carried = count - removed;
                    if (frames == FRAMES_CHANGES) {
                        encodedBackoff = large(count, carried, size) ? nextBackoff(backoff) : 0;
                        encodedQuiet = encodedBackoff;
                    }
                    // The list is paid for by now. For documents changed in place, a changes frame made from it
                    // was measured to cost about what the full frame does even when it carries the whole result, so
                    // nothing is gained by falling back. (Not measured: documents that move, are added or removed.)
                    if (fits && consistent && baseCount + added - removed == size) {
                        writer.writeQueryChanges(snapshot, changes, carried, sent, baseCount);
                        noteEncoded(size, false, true);
                        return;
                    }
                }
            }
            writer.writeQuery(snapshot, sent);
            noteEncoded(size, pending, false);
        }

        // Whether a change list was costly enough to stop asking for a while: its entries and the documents it
        // carries together outnumber the result, which for documents changed in place is more than half of it. A
        // list of removals that leaves a small result counts too, because building the list was the cost. A list too
        // long to send is judged the same way: over a result many times its length, the full frames a back-off
        // sends would cost far more than the lists it saves. Plain ints, so tests can call it.
        static boolean large(int changes, int carried, int size) {
            return (long) changes + carried > size;
        }

        // How many snapshots to send in full without asking after one more large list: 1, 2, 4, 8, 16, 16, ...
        static int nextBackoff(int backoff) {
            return backoff == 0 ? 1 : Math.min(2 * backoff, MAX_BACKOFF);
        }

        // What the frame now in the writer holds: its result's size, whether its snapshot has pending writes, and
        // whether it is a changes frame. Package-private for tests, which fill the writer themselves.
        void noteEncoded(int count, boolean pending, boolean changes) {
            encodedCount = count;
            encodedPending = pending;
            encodedChanges = changes;
        }

        void deliver(long start, long cpuAtStart) {
            long encodeNanos = timed ? System.nanoTime() - start : 0;
            long encodeCpuNanos = timed ? Debug.threadCpuTimeNanos() - cpuAtStart : 0;
            int length = writer.length();
            // Read before the frame is sent: a callback .NET runs for it may bring the next snapshot through here.
            // A changes frame is usually far smaller than its result's full frame, so its size says nothing about
            // whether the buffers a full frame needs have gone idle; it neither counts toward shrinking them nor
            // restarts the count. The rare one that carries most of a result is as big as the full frame, and is
            // left out of the count like the rest.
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
                if (!changes)
                    shrinkIfIdle(length);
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
            if (!changes)
                shrinkIfIdle(length);
        }

        private void send(@Nullable byte[] frame, int length, long start, long cpu, long encodeNanos, long encodeCpuNanos) {
            // The frame becomes the base before .NET sees it, and none of this is written again after the sink
            // returns, so a snapshot delivered from inside .NET's callback is encoded against this frame.
            if (frames != FRAMES_FULL) {
                sent++;
                baseCount = encodedCount;
                basePending = encodedPending;
                baseValid = true;
                quiet = encodedQuiet;
                backoff = encodedBackoff;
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
