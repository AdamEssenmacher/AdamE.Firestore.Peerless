package com.adame.firestore.peerless;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.google.firebase.Timestamp;
import com.google.firebase.firestore.Blob;
import com.google.firebase.firestore.DocumentChange;
import com.google.firebase.firestore.DocumentReference;
import com.google.firebase.firestore.DocumentSnapshot;
import com.google.firebase.firestore.GeoPoint;
import com.google.firebase.firestore.QuerySnapshot;
import com.google.firebase.firestore.SnapshotMetadata;

import java.util.List;
import java.util.Map;

/**
 * Encodes Firestore snapshots into Peerless wire format frames (docs/wire-format.md). One writer is reused for
 * every snapshot of a listener: {@link #reset()} keeps the buffer, so steady-state encoding allocates nothing here.
 * Not thread-safe; a listener's callbacks are serialized on its executor.
 *
 * <p>A document listener, and a query listener that sends full frames only, gets version 1.0 frames. A query
 * listener in changes mode, which is what .NET asks for by default, gets 1.1 frames: each carries a sequence, and a
 * snapshot may be sent as only its changes since the previous frame.
 */
public final class FrameWriter {
    static final byte MAJOR_VERSION = 1;
    static final byte MINOR_VERSION = 0;

    /** The minor version of every frame from a listener in changes mode, full frames included. */
    static final byte MINOR_CHANGES = 1;

    static final byte KIND_QUERY = 1;
    static final byte KIND_DOCUMENT = 2;

    /** A query snapshot as its changes since the listener's previous frame, for a decoder that holds that frame. */
    static final byte KIND_QUERY_CHANGES = 3;

    static final byte SECTION_METADATA = 1;
    static final byte SECTION_DOCUMENTS = 2;

    /**
     * In a changes-only frame, the sequence, the flags and the change list; in a full frame of changes mode, the
     * sequence alone.
     */
    static final byte SECTION_CHANGES = 3;

    /**
     * In a changes-only frame's flags: the snapshot is one the app isn't shown. The decoder applies the frame to the
     * result it keeps and calls nobody. No other bit has a meaning, and a decoder refuses a frame that sets one.
     */
    static final byte CHANGES_NOT_RAISED = 0x01;

    static final byte CHANGE_ADDED = 0;
    static final byte CHANGE_MODIFIED = 1;
    static final byte CHANGE_REMOVED = 2;

    static final byte TAG_NULL = 0;
    static final byte TAG_FALSE = 1;
    static final byte TAG_TRUE = 2;
    static final byte TAG_INTEGER = 3;
    static final byte TAG_DOUBLE = 4;
    static final byte TAG_STRING = 5;
    static final byte TAG_BYTES = 6;
    static final byte TAG_TIMESTAMP = 7;
    static final byte TAG_GEO_POINT = 8;
    static final byte TAG_REFERENCE = 9;
    static final byte TAG_ARRAY = 10;
    static final byte TAG_MAP = 11;
    static final byte TAG_UNSUPPORTED = 12;

    /** An array or map value at this depth or deeper is refused, as decoders refuse it (docs/wire-format.md). */
    static final int MAX_DEPTH = 100;

    /** The largest frame a writer produces: about the largest array a JVM allocates. */
    public static final int MAX_FRAME_LENGTH = Integer.MAX_VALUE - 8;

    /**
     * A changes-only frame with more structural changes than this (removals, additions, and modifications that move
     * their document) is refused by decoders; such a snapshot is sent in full instead. A document replaced where it
     * is doesn't count, and a frame may hold any number of those.
     */
    public static final int MAX_STRUCTURAL_CHANGES = 1024;

    private final int maxLength;
    private byte[] buffer;
    private int length;
    private int sectionStart = -1;

    public FrameWriter() {
        this(16 * 1024);
    }

    public FrameWriter(int initialCapacity) {
        this(initialCapacity, MAX_FRAME_LENGTH);
    }

    // A lower cap, for tests of what happens at the cap.
    FrameWriter(int initialCapacity, int maxLength) {
        this.maxLength = Math.min(maxLength, MAX_FRAME_LENGTH);
        buffer = new byte[Math.max(1, Math.min(Math.max(64, initialCapacity), this.maxLength))];
    }

    /** Encodes a whole query snapshot: every document, in query order. */
    public void writeQuery(@NonNull QuerySnapshot snapshot) {
        reset();
        writeHeader(KIND_QUERY);
        writeQuerySections(snapshot);
    }

    /**
     * Encodes a whole query snapshot for a listener in changes mode: the same sections under a 1.1 header, then the
     * frame's sequence, which is how many frames the listener sent before this one.
     */
    public void writeQuery(@NonNull QuerySnapshot snapshot, int sequence) {
        reset();
        writeHeader(KIND_QUERY, MINOR_CHANGES);
        writeQuerySections(snapshot);
        writeSequenceSection(sequence);
    }

    private void writeQuerySections(QuerySnapshot snapshot) {
        writeMetadataSection(snapshot.getMetadata());
        List<DocumentSnapshot> documents = snapshot.getDocuments();
        beginSection(SECTION_DOCUMENTS);
        writeVarint(documents.size());
        for (int index = 0; index < documents.size(); index++)
            writeDocument(documents.get(index));
        endSection();
    }

    /**
     * Encodes a query snapshot as its changes since the listener's previous frame: the snapshot's own metadata, only
     * the added and modified documents, in change order and each with its own pending writes, then where each change
     * takes a document from and puts it. The decoder rebuilds the whole result from the previous one, and a document
     * the frame doesn't carry keeps the fields and the pending writes it had there. So the caller must know that
     * frame was sent and held {@code baseCount} documents, and the list must name every document the SDK replaced
     * since, including one whose pending state alone changed.
     *
     * @param changes   {@code snapshot.getDocumentChanges(MetadataChanges.INCLUDE)}
     * @param carried   how many of the changes are not removals: the documents this frame carries
     * @param sequence  how many frames the listener sent before this one
     * @param baseCount the size of the previous frame's result
     * @param notRaised whether the snapshot is one the app isn't shown, which the decoder applies and tells nobody of
     */
    public void writeQueryChanges(@NonNull QuerySnapshot snapshot, @NonNull List<DocumentChange> changes, int carried,
                                  int sequence, int baseCount, boolean notRaised) {
        reset();
        writeHeader(KIND_QUERY_CHANGES, MINOR_CHANGES);
        writeMetadataSection(snapshot.getMetadata());
        beginSection(SECTION_DOCUMENTS);
        writeVarint(carried);
        for (int index = 0; index < changes.size(); index++) {
            DocumentChange change = changes.get(index);
            if (change.getNewIndex() >= 0)
                writeDocument(change.getDocument());
        }
        endSection();
        beginSection(SECTION_CHANGES);
        writeChangesPrefix(sequence, notRaised, baseCount, snapshot.size(), changes.size());
        for (int index = 0; index < changes.size(); index++) {
            DocumentChange change = changes.get(index);
            writeChange(change.getOldIndex(), change.getNewIndex());
        }
        endSection();
    }

    /** Encodes a document snapshot, which may be of a document that does not exist. */
    public void writeDocumentSnapshot(@NonNull DocumentSnapshot snapshot) {
        reset();
        writeHeader(KIND_DOCUMENT);
        writeMetadataSection(snapshot.getMetadata());
        beginSection(SECTION_DOCUMENTS);
        writeVarint(1);
        writeDocument(snapshot);
        endSection();
    }

    private void writeMetadataSection(SnapshotMetadata metadata) {
        writeMetadataSection(metadata.isFromCache(), metadata.hasPendingWrites());
    }

    // getData() uses the SDK's default ServerTimestampBehavior (NONE), the same as an ordinary app.
    private void writeDocument(DocumentSnapshot document) {
        SnapshotMetadata metadata = document.getMetadata();
        writeDocument(document.getReference().getPath(), document.exists(), metadata.isFromCache(),
                metadata.hasPendingWrites(), document.exists() ? document.getData() : null);
    }

    // ---- Building blocks, public so tests can build frames from plain Java values. ----

    public void reset() {
        length = 0;
        sectionStart = -1;
    }

    public void writeHeader(byte kind) {
        writeHeader(kind, MINOR_VERSION);
    }

    public void writeHeader(byte kind, byte minor) {
        ensure(8);
        buffer[length++] = 'P';
        buffer[length++] = 'L';
        buffer[length++] = 'S';
        buffer[length++] = 'F';
        buffer[length++] = MAJOR_VERSION;
        buffer[length++] = minor;
        buffer[length++] = kind;
        buffer[length++] = 0;
    }

    public void writeMetadataSection(boolean fromCache, boolean hasPendingWrites) {
        beginSection(SECTION_METADATA);
        writeByte((fromCache ? 0x01 : 0) | (hasPendingWrites ? 0x02 : 0));
        endSection();
    }

    /**
     * The section that ends a full frame of changes mode. The sequence is fixed-width because it wraps past
     * Integer.MAX_VALUE, and a varint can't be negative.
     */
    public void writeSequenceSection(int sequence) {
        beginSection(SECTION_CHANGES);
        writeInt(sequence);
        endSection();
    }

    /**
     * The start of a changes section's content, written inside the section; {@code changeCount} changes follow. After
     * the sequence comes the flags byte, whose one bit says the snapshot isn't shown to the app.
     */
    public void writeChangesPrefix(int sequence, boolean notRaised, int baseCount, int newCount, int changeCount) {
        writeInt(sequence);
        writeByte(notRaised ? CHANGES_NOT_RAISED : 0);
        writeVarint(baseCount);
        writeVarint(newCount);
        writeVarint(changeCount);
    }

    /**
     * One change, with indexes as the SDK's {@code DocumentChange} gives them: a negative index means none. No old
     * index is an added document, no new index a removed one, and both a modified one (which may also have moved).
     * The frame stores each index plus one, with 0 for none.
     */
    public void writeChange(int oldIndex, int newIndex) {
        if (oldIndex < 0 && newIndex < 0)
            throw new IllegalArgumentException("A change needs an old index, a new index or both.");
        writeByte(oldIndex < 0 ? CHANGE_ADDED : newIndex < 0 ? CHANGE_REMOVED : CHANGE_MODIFIED);
        writeVarint(oldIndex < 0 ? 0 : oldIndex + 1);
        writeVarint(newIndex < 0 ? 0 : newIndex + 1);
    }

    /** Starts a section; its u32 length is filled in by {@link #endSection()}. */
    public void beginSection(byte id) {
        if (sectionStart >= 0)
            throw new IllegalStateException("Sections do not nest.");
        writeByte(id);
        ensure(4);
        sectionStart = length;
        length += 4;
    }

    public void endSection() {
        if (sectionStart < 0)
            throw new IllegalStateException("No section is open.");
        int size = length - sectionStart - 4;
        buffer[sectionStart] = (byte) size;
        buffer[sectionStart + 1] = (byte) (size >>> 8);
        buffer[sectionStart + 2] = (byte) (size >>> 16);
        buffer[sectionStart + 3] = (byte) (size >>> 24);
        sectionStart = -1;
    }

    public void writeDocument(@NonNull String path, boolean exists, boolean fromCache, boolean hasPendingWrites,
                              @Nullable Map<String, Object> data) {
        writeString(path);
        writeByte((exists ? 0x01 : 0) | (fromCache ? 0x02 : 0) | (hasPendingWrites ? 0x04 : 0));
        if (!exists)
            return;
        if (data == null) {
            writeVarint(0);
            return;
        }
        writeMapBody(data, 1);
    }

    /**
     * Writes a map's entries. Lone UTF-16 surrogates are written as U+FFFD, so two keys that differ only there would
     * become the same key in the frame, which decoders reject. When any key of the map held a lone surrogate, the keys
     * are checked for that and the snapshot fails with {@link KeyCollisionException} instead of producing such a frame.
     * Maps without one pay nothing for the check. The map's values are at depth 1, as a document's fields are.
     */
    public void writeMapBody(@NonNull Map<String, ?> map) {
        writeMapBody(map, 1);
    }

    // Depth as the format counts it (docs/wire-format.md): a document's field values are at depth 1, and the items of
    // an array or map value at depth d are at depth d + 1. An array or map value at depth 100 or more is refused, as
    // the decoder refuses it; scalars may sit at any depth. The check also keeps very deep data from overflowing the
    // stack, which would throw an Error the listener doesn't catch. `depth` here is the depth of the map's values.
    private void writeMapBody(Map<String, ?> map, int depth) {
        writeVarint(map.size());
        boolean lossy = false;
        for (Map.Entry<String, ?> entry : map.entrySet()) {
            lossy |= writeString(entry.getKey());
            writeValue(entry.getValue(), depth);
        }
        if (lossy)
            rejectCollidingKeys(map);
    }

    private static void rejectCollidingKeys(Map<String, ?> map) {
        java.util.HashSet<String> written = new java.util.HashSet<>();
        for (String key : map.keySet()) {
            String asWritten = withLoneSurrogatesReplaced(key);
            if (!written.add(asWritten))
                throw new KeyCollisionException("Two keys in one map differ only in lone UTF-16 surrogates, which UTF-8 "
                        + "can't carry; both would be written as \"" + asWritten + "\".");
        }
    }

    // The key as the frame carries it: each lone surrogate as U+FFFD.
    static String withLoneSurrogatesReplaced(String value) {
        StringBuilder text = new StringBuilder(value.length());
        for (int index = 0; index < value.length(); index++) {
            char c = value.charAt(index);
            if (Character.isHighSurrogate(c) && index + 1 < value.length() && Character.isLowSurrogate(value.charAt(index + 1))) {
                text.append(c).append(value.charAt(++index));
            } else {
                text.append(Character.isSurrogate(c) ? '\uFFFD' : c);
            }
        }
        return text.toString();
    }

    /**
     * Writes any value {@code DocumentSnapshot.getData()} can return. Integers and doubles keep their kinds; anything
     * unrecognised becomes an explicit unsupported value carrying its class name, never a guess. The value is at
     * depth 1, as a document's field is; nesting past the format's limit throws {@link NestingTooDeepException}.
     */
    public void writeValue(@Nullable Object value) {
        writeValue(value, 1);
    }

    private void writeValue(@Nullable Object value, int depth) {
        if (value == null) {
            writeByte(TAG_NULL);
        } else if (value instanceof Boolean) {
            writeByte((Boolean) value ? TAG_TRUE : TAG_FALSE);
        } else if (value instanceof Long) {
            writeByte(TAG_INTEGER);
            writeLong((Long) value);
        } else if (value instanceof Double) {
            writeByte(TAG_DOUBLE);
            writeLong(Double.doubleToRawLongBits((Double) value));
        } else if (value instanceof String) {
            writeByte(TAG_STRING);
            writeString((String) value);
        } else if (value instanceof Map) {
            refuseDeep(depth);
            writeByte(TAG_MAP);
            @SuppressWarnings("unchecked") Map<String, ?> map = (Map<String, ?>) value;
            writeMapBody(map, depth + 1);
        } else if (value instanceof List) {
            refuseDeep(depth);
            List<?> list = (List<?>) value;
            writeByte(TAG_ARRAY);
            writeVarint(list.size());
            for (int index = 0; index < list.size(); index++)
                writeValue(list.get(index), depth + 1);
        } else if (value instanceof Timestamp) {
            Timestamp timestamp = (Timestamp) value;
            writeByte(TAG_TIMESTAMP);
            writeLong(timestamp.getSeconds());
            writeInt(timestamp.getNanoseconds());
        } else if (value instanceof DocumentReference) {
            writeReference(((DocumentReference) value).getPath());
        } else if (value instanceof GeoPoint) {
            GeoPoint point = (GeoPoint) value;
            writeByte(TAG_GEO_POINT);
            writeLong(Double.doubleToRawLongBits(point.getLatitude()));
            writeLong(Double.doubleToRawLongBits(point.getLongitude()));
        } else if (value instanceof Blob && ((Blob) value).getSubType() == 0) { // bytes carry no BSON subtype
            byte[] bytes = ((Blob) value).toBytes();
            writeByte(TAG_BYTES);
            writeVarint(bytes.length);
            ensure(bytes.length);
            System.arraycopy(bytes, 0, buffer, length, bytes.length);
            length += bytes.length;
        } else {
            writeUnsupported(value.getClass().getName());
        }
    }

    private static void refuseDeep(int depth) {
        if (depth >= MAX_DEPTH)
            throw new NestingTooDeepException("Peerless refuses an array or map nested at depth " + depth
                    + " (the format's limit is " + (MAX_DEPTH - 1) + ").");
    }

    /**
     * A reference is written as its path within its database. The database ID is not carried: Firestore's
     * {@code DocumentReference.getPath()} doesn't include it, and adding it would need a new value tag, which is a
     * major format change. A reference into another database of the same project therefore decodes as a path in
     * the listener's own database. See docs/wire-format.md.
     */
    public void writeReference(@NonNull String path) {
        writeByte(TAG_REFERENCE);
        writeString(path);
    }

    public void writeUnsupported(@NonNull String typeName) {
        writeByte(TAG_UNSUPPORTED);
        writeString(typeName);
    }

    /**
     * UTF-8, length-prefixed. A lone surrogate becomes U+FFFD, as in .NET (Java's own encoder writes '?').
     *
     * @return whether a lone surrogate was replaced, so the string isn't exactly what the frame now carries
     */
    public boolean writeString(@NonNull String value) {
        int chars = value.length();
        long bytes = 0; // up to 3 per char: can pass Integer.MAX_VALUE for a huge string
        boolean ascii = true;
        boolean replaced = false;
        for (int index = 0; index < chars; index++) {
            char c = value.charAt(index);
            if (c < 0x80) {
                bytes += 1;
            } else {
                ascii = false;
                if (c < 0x800) {
                    bytes += 2;
                } else if (Character.isHighSurrogate(c) && index + 1 < chars
                        && Character.isLowSurrogate(value.charAt(index + 1))) {
                    bytes += 4;
                    index++;
                } else {
                    bytes += 3; // BMP character, or a lone surrogate written as U+FFFD.
                    replaced |= Character.isSurrogate(c);
                }
            }
        }

        if (bytes > maxLength)
            throw new FrameTooLargeException("A string of " + bytes + " UTF-8 bytes can't fit in a frame.");
        writeVarint((int) bytes);
        ensure((int) bytes);
        byte[] out = buffer;
        int position = length;
        if (ascii) {
            for (int index = 0; index < chars; index++)
                out[position++] = (byte) value.charAt(index);
        } else {
            for (int index = 0; index < chars; index++) {
                int c = value.charAt(index);
                if (c < 0x80) {
                    out[position++] = (byte) c;
                } else if (c < 0x800) {
                    out[position++] = (byte) (0xC0 | (c >> 6));
                    out[position++] = (byte) (0x80 | (c & 0x3F));
                } else if (Character.isSurrogate((char) c)) {
                    if (Character.isHighSurrogate((char) c) && index + 1 < chars
                            && Character.isLowSurrogate(value.charAt(index + 1))) {
                        int code = Character.toCodePoint((char) c, value.charAt(++index));
                        out[position++] = (byte) (0xF0 | (code >> 18));
                        out[position++] = (byte) (0x80 | ((code >> 12) & 0x3F));
                        out[position++] = (byte) (0x80 | ((code >> 6) & 0x3F));
                        out[position++] = (byte) (0x80 | (code & 0x3F));
                    } else {
                        out[position++] = (byte) 0xEF; // U+FFFD
                        out[position++] = (byte) 0xBF;
                        out[position++] = (byte) 0xBD;
                    }
                } else {
                    out[position++] = (byte) (0xE0 | (c >> 12));
                    out[position++] = (byte) (0x80 | ((c >> 6) & 0x3F));
                    out[position++] = (byte) (0x80 | (c & 0x3F));
                }
            }
        }
        length = position;
        return replaced;
    }

    public void writeVarint(int value) {
        if (value < 0)
            throw new IllegalArgumentException("A varint cannot be negative.");
        ensure(5);
        while (value >= 0x80) {
            buffer[length++] = (byte) (value | 0x80);
            value >>>= 7;
        }
        buffer[length++] = (byte) value;
    }

    public void writeByte(int value) {
        ensure(1);
        buffer[length++] = (byte) value;
    }

    public void writeInt(int value) {
        ensure(4);
        buffer[length++] = (byte) value;
        buffer[length++] = (byte) (value >>> 8);
        buffer[length++] = (byte) (value >>> 16);
        buffer[length++] = (byte) (value >>> 24);
    }

    public void writeLong(long value) {
        ensure(8);
        for (int shift = 0; shift < 64; shift += 8)
            buffer[length++] = (byte) (value >>> shift);
    }

    /** The encoded frame occupies {@code buffer()[0 .. length())}. The array is reused by the next frame. */
    @NonNull
    public byte[] buffer() {
        return buffer;
    }

    public int length() {
        return length;
    }

    /** The writer's current buffer size. */
    public int capacity() {
        return buffer.length;
    }

    /** Replaces the buffer with a smaller one of at least {@code capacity} bytes (between frames: drops the content). */
    public void shrinkTo(int capacity) {
        int target = Math.max(64, Math.min(capacity, maxLength));
        if (target < buffer.length) {
            buffer = new byte[target];
            reset();
        }
    }

    /** A copy of the encoded frame. */
    @NonNull
    public byte[] toByteArray() {
        byte[] copy = new byte[length];
        System.arraycopy(buffer, 0, copy, 0, length);
        return copy;
    }

    private void ensure(int extra) {
        long needed = (long) length + extra;
        if (needed <= buffer.length)
            return;
        if (needed > maxLength)
            throw new FrameTooLargeException("The frame would be larger than " + maxLength + " bytes.");
        long capacity = buffer.length;
        while (capacity < needed)
            capacity *= 2; // long: can't overflow before passing maxLength
        byte[] grown = new byte[(int) Math.min(capacity, maxLength)];
        System.arraycopy(buffer, 0, grown, 0, length);
        buffer = grown;
    }

    /** The snapshot doesn't fit in one frame. */
    public static final class FrameTooLargeException extends IllegalStateException {
        FrameTooLargeException(String message) {
            super(message);
        }
    }

    /** Two keys of one map would be written identically (they differ only in lone surrogates). */
    public static final class KeyCollisionException extends IllegalStateException {
        KeyCollisionException(String message) {
            super(message);
        }
    }

    /** An array or map is nested deeper than the format allows. */
    public static final class NestingTooDeepException extends IllegalStateException {
        NestingTooDeepException(String message) {
            super(message);
        }
    }
}
