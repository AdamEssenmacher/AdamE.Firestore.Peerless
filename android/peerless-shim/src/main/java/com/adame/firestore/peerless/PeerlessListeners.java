package com.adame.firestore.peerless;

import android.os.Debug;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.google.firebase.firestore.DocumentReference;
import com.google.firebase.firestore.DocumentSnapshot;
import com.google.firebase.firestore.EventListener;
import com.google.firebase.firestore.FirebaseFirestoreException;
import com.google.firebase.firestore.ListenerRegistration;
import com.google.firebase.firestore.MetadataChanges;
import com.google.firebase.firestore.Query;
import com.google.firebase.firestore.QuerySnapshot;

import java.nio.ByteBuffer;
import java.nio.ByteOrder;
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

    private PeerlessListeners() {
    }

    @NonNull
    public static ListenerRegistration listen(@NonNull Query query, @NonNull FrameSink sink, int delivery,
                                              boolean timed, boolean includeMetadataChanges) {
        return listenQuery(query, sink, delivery, timed, includeMetadataChanges, null);
    }

    /** Internal benchmark only. Post to the same main looper, recording when Firestore requests dispatch. */
    @NonNull
    public static ListenerRegistration listenScheduled(@NonNull Query query, @NonNull FrameSink sink,
                                                       int delivery, boolean includeMetadataChanges) {
        return listenQuery(query, sink, delivery, true, includeMetadataChanges,
                new QueryDispatch(com.google.android.gms.tasks.TaskExecutors.MAIN_THREAD));
    }

    public static long dispatchStartNanos() {
        return QueryDispatch.startNanos();
    }

    private static ListenerRegistration listenQuery(Query query, FrameSink sink, int delivery, boolean timed,
                                                     boolean includeMetadataChanges, @Nullable Executor executor) {
        Encoder encoder = BuildConfig.TRACE_RACE
                ? new DiagnosticEncoder(sink, delivery, timed)
                : new Encoder(sink, delivery, timed);
        MetadataChanges metadata = includeMetadataChanges ? MetadataChanges.INCLUDE : MetadataChanges.EXCLUDE;
        EventListener<QuerySnapshot> listener = new EventListener<QuerySnapshot>() {
            @Override
            public void onEvent(@Nullable QuerySnapshot snapshot, @Nullable FirebaseFirestoreException error) {
                if (BuildConfig.TRACE_RACE)
                    ((DiagnosticEncoder) encoder).trace("entry");
                long start = encoder.timed ? System.nanoTime() : 0;
                long cpu = encoder.timed ? Debug.threadCpuTimeNanos() : 0;
                if (snapshot == null) {
                    if (BuildConfig.TRACE_RACE)
                        ((DiagnosticEncoder) encoder).trace("sdk-error");
                    encoder.fail(error);
                    return;
                }
                try {
                    if (BuildConfig.TRACE_RACE)
                        ((DiagnosticEncoder) encoder).trace("encoding");
                    encoder.writer.writeQuery(snapshot);
                } catch (RuntimeException | OutOfMemoryError failure) {
                    if (BuildConfig.TRACE_RACE)
                        ((DiagnosticEncoder) encoder).trace("encode-error");
                    encoder.encodingFailed(failure);
                    return;
                }
                if (BuildConfig.TRACE_RACE)
                    ((DiagnosticEncoder) encoder).trace("encoded");
                encoder.deliver(start, cpu);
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

        DiagnosticEncoder(FrameSink sink, int delivery, boolean timed) {
            super(sink, delivery, timed);
            identity = timed ? System.getProperty("peerless.race") : null;
        }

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

        final FrameWriter writer = new FrameWriter();
        final boolean timed;
        private final FrameSink sink;
        private final int delivery;
        @Nullable
        private ByteBuffer direct;
        private int smallFrames;
        private int largestRecentFrame;

        Encoder(FrameSink sink, int delivery, boolean timed) {
            if (delivery != DELIVERY_BYTE_ARRAY && delivery != DELIVERY_DIRECT_BUFFER)
                throw new IllegalArgumentException("Unknown delivery " + delivery);
            this.sink = sink;
            this.delivery = delivery;
            this.timed = timed;
        }

        void deliver(long start, long cpuAtStart) {
            long encodeNanos = timed ? System.nanoTime() - start : 0;
            long encodeCpuNanos = timed ? Debug.threadCpuTimeNanos() - cpuAtStart : 0;
            int length = writer.length();
            if (delivery == DELIVERY_BYTE_ARRAY) {
                byte[] copy;
                try {
                    copy = writer.toByteArray();
                } catch (OutOfMemoryError failure) {
                    encodingFailed(failure);
                    return;
                }
                send(copy, length, start, cpuAtStart, encodeNanos, encodeCpuNanos);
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
            shrinkIfIdle(length);
        }

        private void send(@Nullable byte[] frame, int length, long start, long cpu, long encodeNanos, long encodeCpuNanos) {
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
