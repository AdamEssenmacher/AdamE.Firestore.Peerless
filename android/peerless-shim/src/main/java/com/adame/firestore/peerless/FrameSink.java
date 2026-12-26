package com.adame.firestore.peerless;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import java.nio.ByteBuffer;

/**
 * Receives encoded frames. .NET implements this once per listener; each frame costs exactly one call into .NET, on
 * the listener's thread (the main thread by default). A frame is one snapshot, but not every snapshot is a frame the
 * app is to hear of: a query listener in a changes mode sends no frame for some of the snapshots the app isn't
 * shown, and for others a frame marked as not raised, which .NET applies to the result it keeps without calling the
 * app (see {@link PeerlessListeners#FRAMES_CHANGES} and docs/wire-format.md).
 */
public interface FrameSink {
    /**
     * Direct delivery only: the listener's direct buffer was created or replaced (it grows to fit the largest frame).
     * Called before the {@link #onFrame} that first uses it, so .NET can resolve and cache its address once.
     */
    void onBuffer(@NonNull ByteBuffer buffer);

    /**
     * One encoded snapshot. For a query listener in a changes mode it may be one the app isn't shown, which the
     * frame itself says.
     *
     * @param frame  the frame as a {@code byte[]}, in byte-array delivery; {@code null} in direct delivery, where the
     *               frame is bytes {@code [0, length)} of the last buffer passed to {@link #onBuffer}. Typed as
     *               {@code Object} so the .NET binding passes it uncopied: for a {@code byte[]} parameter it would
     *               copy the array into managed memory before the receiver runs (out of reach of the benchmark's
     *               allocation probe) and copy it back after.
     * @param length the frame's length in bytes
     */
    void onFrame(@Nullable Object frame, int length);

    /**
     * {@link #onFrame} with timings, for the benchmark only: sent instead of it when the listener was registered with
     * {@code timed}, so production frames don't pay for the clock reads.
     *
     * @param startNanos     {@code System.nanoTime()} when the Firestore callback began (CLOCK_MONOTONIC)
     * @param startCpuNanos  {@code Debug.threadCpuTimeNanos()} when the Firestore callback began
     * @param encodeNanos    wall time spent encoding, in nanoseconds
     * @param encodeCpuNanos this thread's CPU time spent encoding, in nanoseconds
     */
    void onTimedFrame(@Nullable Object frame, int length, long startNanos, long startCpuNanos, long encodeNanos,
                      long encodeCpuNanos);

    /**
     * The listener failed; Firestore stops it. {@code code} is {@code FirebaseFirestoreException.Code.value()}, the
     * gRPC status number (not the enum's ordinal), or {@link PeerlessListeners#ERROR_ENCODING_FAILED}.
     * {@code cause} is the exception behind it: Firestore's {@code FirebaseFirestoreException}, or what the encoder
     * threw. It is {@code null} only when Firestore sent neither a snapshot nor an error. {@code causeType} is its
     * class name and {@code codeName} Firestore's {@code Code.name()} (null for an encoding failure); both are read here
     * so .NET needn't call back into Java, or depend on how the cause's type is mapped, to describe the error.
     */
    void onError(int code, @NonNull String message, @Nullable Throwable cause, @Nullable String causeType,
                 @Nullable String codeName);
}
