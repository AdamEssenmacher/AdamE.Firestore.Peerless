using System.Buffers.Binary;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace AdamE.Firestore.Peerless;

/// <summary>
/// Decodes one Peerless frame (see <c>docs/wire-format.md</c>) into plain .NET values. The decoder is stateless and
/// thread-safe, and the result does not reference the input buffer, so the caller may reuse or free it afterwards.
/// </summary>
/// <remarks>
/// Every array item takes at least one byte, every map entry and every document at least two, so the minimum size of
/// everything the open containers still declare must fit in the bytes left in the section being read. A frame whose declared counts don't is rejected the
/// moment they stop fitting; otherwise each container is read straight into an array of its declared size. Memory
/// therefore stays proportional to the frame's size, however hostile its counts: about 48 bytes per frame byte at most,
/// whether the frame decodes or is rejected after a valid prefix (docs/wire-format.md).
/// <para>
/// One internal entry is not stateless: a query listener in changes mode decodes through a
/// <see cref="QueryFrameState"/>, which keeps its last result so a changes-only frame (kind 3) can be applied to it.
/// The public entries never read that kind. Applying one costs more than the frame's own bytes account for: an array
/// slot for each document of the result, and a small object for each kept document whose <c>isFromCache</c> changes.
/// Both are bounded by the result the state already holds plus what the frame carries, decoded or rejected ("Memory"
/// under version 1.1 in docs/wire-format.md).
/// </para>
/// </remarks>
public static class SnapshotDecoder
{
    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    [ThreadStatic]
    private static Scratch? cachedScratch;

    // Test-only: every key hashes to the same value on this thread, to drive the key cache's probe cap and the
    // duplicate check's sorting fallback, which a keyed hash otherwise leaves out of reach of crafted keys.
    [ThreadStatic]
    private static bool collideKeyHashesForTesting;

    // SipHash-1-3's key, random per process: a keyed hash, so whoever writes the data can't craft field names that
    // collide in the key cache or the duplicate check (FNV-1a, used before, has collisions that hold for any seed).
    private static readonly ulong HashKey0 = RandomKeyHalf();
    private static readonly ulong HashKey1 = RandomKeyHalf();

    internal static IDisposable CollideKeyHashesForTesting()
    {
        collideKeyHashesForTesting = true;
        return new CollisionScope();
    }

    private static ulong RandomKeyHalf()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);
        return BinaryPrimitives.ReadUInt64LittleEndian(bytes);
    }

    // SipHash-1-3 (one compression round per 8-byte word, three finalization rounds, as Rust and Python use for hash
    // tables). Internal so the tests can check it against the reference vectors.
    internal static ulong SipHash13(ReadOnlySpan<byte> bytes, ulong key0, ulong key1)
    {
        ulong v0 = 0x736f6d6570736575UL ^ key0;
        ulong v1 = 0x646f72616e646f6dUL ^ key1;
        ulong v2 = 0x6c7967656e657261UL ^ key0;
        ulong v3 = 0x7465646279746573UL ^ key1;

        int whole = bytes.Length & ~7;
        for (int offset = 0; offset < whole; offset += 8)
        {
            ulong word = BinaryPrimitives.ReadUInt64LittleEndian(bytes.Slice(offset, 8));
            v3 ^= word;
            Round(ref v0, ref v1, ref v2, ref v3);
            v0 ^= word;
        }

        ulong last = (ulong)bytes.Length << 56;
        ReadOnlySpan<byte> tail = bytes[whole..];
        for (int index = 0; index < tail.Length; index++)
            last |= (ulong)tail[index] << (8 * index);
        v3 ^= last;
        Round(ref v0, ref v1, ref v2, ref v3);
        v0 ^= last;

        v2 ^= 0xff;
        Round(ref v0, ref v1, ref v2, ref v3);
        Round(ref v0, ref v1, ref v2, ref v3);
        Round(ref v0, ref v1, ref v2, ref v3);
        return v0 ^ v1 ^ v2 ^ v3;

        static void Round(ref ulong v0, ref ulong v1, ref ulong v2, ref ulong v3)
        {
            v0 += v1; v1 = BitOperations.RotateLeft(v1, 13); v1 ^= v0; v0 = BitOperations.RotateLeft(v0, 32);
            v2 += v3; v3 = BitOperations.RotateLeft(v3, 16); v3 ^= v2;
            v0 += v3; v3 = BitOperations.RotateLeft(v3, 21); v3 ^= v0;
            v2 += v1; v1 = BitOperations.RotateLeft(v1, 17); v1 ^= v2; v2 = BitOperations.RotateLeft(v2, 32);
        }
    }

    // SipHash-1-3 folded to 32 bits: every bit still depends on the key, and the low bits pick the cache slot.
    private static uint KeyHash(ReadOnlySpan<byte> bytes)
    {
        ulong hash = SipHash13(bytes, HashKey0, HashKey1);
        return (uint)hash ^ (uint)(hash >> 32);
    }

    private sealed class CollisionScope : IDisposable
    {
        public void Dispose() => collideKeyHashesForTesting = false;
    }

    // What the message of every rejected changes-only frame starts and ends with, around what was wrong with it. Such
    // a rejection stops a listener that an app registered through the ordinary API, so the message says what the app
    // can do: the state is as it was, but the encoder has moved on, and only a new listener starts from a full frame.
    internal const string ChangesFrameRejectedPrefix =
        "A changes-only frame could not be applied to the result the listener kept: ";

    internal const string ChangesFrameRejectedSuffix =
        " Listening again recovers. To have query listeners use full frames only, set the AppContext switch "
        + PeerlessSwitches.FullQueryFramesName + " to true.";

    /// <summary>Decodes a query or document snapshot frame.</summary>
    /// <exception cref="PeerlessFormatException">The frame is malformed or uses an unsupported version.</exception>
    public static FirestoreSnapshot Decode(ReadOnlySpan<byte> frame) => Decode(frame, state: null, out _);

    /// <summary>
    /// As <see cref="DecodeQuery(ReadOnlySpan{byte}, QueryFrameState, out bool)"/>, without saying whether the
    /// listener is to be shown the snapshot, which no listener may go without knowing. Kept only until the platform
    /// receivers call that overload, and deleted with their change (see the one-argument
    /// <see cref="QueryFrameState.Decode(ReadOnlySpan{byte})"/>).
    /// </summary>
    /// <exception cref="PeerlessFormatException">
    /// The frame is malformed, is not a query frame, is out of sequence or does not fit the last result.
    /// </exception>
    internal static FirestoreQuerySnapshot DecodeQuery(ReadOnlySpan<byte> frame, QueryFrameState state) =>
        DecodeQuery(frame, state, out _);

    /// <summary>
    /// Decodes the next frame of a query listener in changes mode: a query snapshot frame carrying its sequence
    /// number, or a changes-only frame, which is applied to the result <paramref name="state"/> kept from the frame
    /// before. The state is written only once the whole frame has been accepted. Also says whether the listener is to
    /// be shown the snapshot: <paramref name="raised"/> is false only for a changes-only frame whose "not raised" flag
    /// is set. Its result is kept in <paramref name="state"/> like any other, and the listener's callback is not
    /// called.
    /// </summary>
    /// <exception cref="PeerlessFormatException">
    /// The frame is malformed, is not a query frame, is out of sequence or does not fit the last result.
    /// </exception>
    internal static FirestoreQuerySnapshot DecodeQuery(ReadOnlySpan<byte> frame, QueryFrameState state, out bool raised)
    {
        ArgumentNullException.ThrowIfNull(state);
        return (FirestoreQuerySnapshot)Decode(frame, state, out raised);
    }

    private static FirestoreSnapshot Decode(ReadOnlySpan<byte> frame, QueryFrameState? state, out bool raised)
    {
        // Taken, not shared: a decode never sees another decode's scratch, even if one somehow nested on this thread.
        Scratch scratch = cachedScratch ?? new Scratch();
        cachedScratch = null;
        scratch.CollideKeyHashes = collideKeyHashesForTesting;
        try
        {
            var reader = new FrameReader(frame, scratch, state);
            FirestoreSnapshot snapshot = reader.ReadFrame();
            raised = !reader.NotRaised;
            return snapshot;
        }
        finally
        {
            if (scratch.Reset())
                cachedScratch = scratch;
        }
    }

    /// <summary>Decodes a query snapshot frame.</summary>
    /// <exception cref="PeerlessFormatException">The frame is malformed or is not a query snapshot.</exception>
    public static FirestoreQuerySnapshot DecodeQuery(ReadOnlySpan<byte> frame) =>
        (HasOtherKind(frame, Wire.FrameKind.Query) ? null : Decode(frame) as FirestoreQuerySnapshot)
        ?? throw new PeerlessFormatException("The frame is not a query snapshot.", Wire.HeaderLength - 2);

    /// <summary>Decodes a document snapshot frame.</summary>
    /// <exception cref="PeerlessFormatException">The frame is malformed or is not a document snapshot.</exception>
    public static FirestoreDocumentSnapshot DecodeDocument(ReadOnlySpan<byte> frame) =>
        (HasOtherKind(frame, Wire.FrameKind.Document) ? null : Decode(frame) as FirestoreDocumentSnapshot)
        ?? throw new PeerlessFormatException("The frame is not a document snapshot.", Wire.HeaderLength - 2);

    // Whether the header is valid but names the other supported kind, so the frame is refused without decoding it.
    // Any other header goes through Decode, which reports what is wrong with it.
    private static bool HasOtherKind(ReadOnlySpan<byte> frame, byte expected) =>
        frame.Length >= Wire.HeaderLength && frame[..4].SequenceEqual(Wire.Magic) && frame[4] == Wire.MajorVersion
        && frame[6] != expected && frame[6] is Wire.FrameKind.Query or Wire.FrameKind.Document;

    // Strict: invalid UTF-8 (including overlong forms such as modified UTF-8's C0 80, and encoded surrogates) throws
    // DecoderFallbackException, which the reader turns into a PeerlessFormatException.
    private static string Utf8(ReadOnlySpan<byte> bytes) => bytes.IsEmpty ? string.Empty : StrictUtf8.GetString(bytes);

    private ref struct FrameReader(ReadOnlySpan<byte> frame, Scratch scratch, QueryFrameState? state)
    {
        private readonly ReadOnlySpan<byte> frame = frame;
        private readonly Scratch scratch = scratch;

        // Null at the stateless entries. With one, this is a query listener in changes mode: section 3 is read, and
        // kind 3 is accepted and applied to the state's last result.
        private readonly QueryFrameState? state = state;
        private int position;
        private int limit = frame.Length;
        private bool inSection; // Whether limit is a section's end rather than the frame's (Take's message depends on it).

        // The minimum unread bytes the items declared but not yet started still need, across all open containers: one
        // per array item, two per map entry (a key length and a value tag) or document (a path length and its flags).
        private long reserved;

        // For a listener in changes mode, where the first document with each isFromCache value starts (-1 if none), and
        // how many documents have pending writes. A changes-only frame's carried documents must all have section 1's
        // isFromCache, and section 1 may come after section 2, so that comparison waits until both are read. A full
        // frame's documents may carry anything, and the state is told what they did carry.
        private int cachedDocumentAt = -1;
        private int liveDocumentAt = -1;
        private int pendingDocuments;

        // Set once the header says this is a changes-only frame being read for a listener: every rejection from then
        // on carries the notice that tells the app what to do about it.
        private bool changesFrame;

        /// <summary>After <see cref="ReadFrame"/>: whether the frame was a changes-only frame marked "not raised".</summary>
        public bool NotRaised { get; private set; }

        public FirestoreSnapshot ReadFrame()
        {
            if (frame.Length < Wire.HeaderLength || !frame[..4].SequenceEqual(Wire.Magic))
                throw Fail("The frame does not start with the Peerless header.");
            if (frame[4] != Wire.MajorVersion)
                throw Fail($"Wire format major version {frame[4]} is not supported (expected {Wire.MajorVersion}).", 4);

            byte kind = frame[6];
            if (state is null)
            {
                if (kind is not (Wire.FrameKind.Query or Wire.FrameKind.Document))
                    throw Fail($"Frame kind {kind} is not supported.", 6);
            }
            else if (kind is not (Wire.FrameKind.Query or Wire.FrameKind.QueryChanges))
            {
                throw Fail(kind == Wire.FrameKind.Document ? "The frame is not a query snapshot." : $"Frame kind {kind} is not supported.", 6);
            }

            changesFrame = state is not null && kind == Wire.FrameKind.QueryChanges;
            position = Wire.HeaderLength;
            FirestoreSnapshotMetadata? metadata = null;
            FirestoreDocument[]? documents = null;
            int metadataStart = 0;
            uint? sequence = null;
            int sequenceStart = 0;
            int changesStart = -1;
            int changesEnd = 0;
            Span<ulong> sectionsSeen = stackalloc ulong[4]; // one bit per section ID, known or not
            while (position < frame.Length)
            {
                limit = frame.Length; // Section headers are bounded by the frame, section content by its section.
                inSection = false;
                int sectionStart = position;
                byte id = ReadByte();
                ref ulong word = ref sectionsSeen[id >> 6];
                ulong bit = 1UL << (id & 63);
                if ((word & bit) != 0)
                    throw Fail($"Section {id} appears twice.", sectionStart);
                word |= bit;

                uint declared = ReadUInt32();
                if (declared > (uint)(frame.Length - position))
                    throw Fail("A section runs past the end of the frame.", sectionStart);

                int length = (int)declared;
                int contentStart = position;
                limit = contentStart + length;
                inSection = true;
                switch (id)
                {
                    case Wire.Section.Metadata:
                        metadataStart = contentStart;
                        metadata = ReadMetadata();
                        break;
                    case Wire.Section.Documents:
                        documents = ReadDocuments(kind);
                        break;
                    case Wire.Section.Changes when state is not null && kind == Wire.FrameKind.QueryChanges:
                        // Applied after the loop: it needs the metadata and the documents, which may come later.
                        changesStart = contentStart;
                        changesEnd = limit;
                        position = limit;
                        break;
                    case Wire.Section.Changes when state is not null:
                        // A full frame's section 3 is its sequence number and nothing else; the check below rejects
                        // a longer section, and ReadUInt32 a shorter one.
                        sequenceStart = contentStart;
                        sequence = ReadUInt32();
                        break;
                    default:
                        position = limit; // A section from a newer minor version.
                        break;
                }

                // Content can't run past the section (Take stops it), so this only catches content that ends early.
                if (position != limit)
                    throw Fail($"Section {id} declared {length} bytes but its content used only {position - contentStart}.", sectionStart);
                Debug.Assert(reserved == 0, "A section reader left bytes reserved for the next section.");
            }

            if (metadata is not { } snapshotMetadata)
                throw Fail("The frame has no metadata section.");
            if (documents is null)
                throw Fail("The frame has no documents section.");

            if (kind == Wire.FrameKind.Document)
                return new FirestoreDocumentSnapshot(snapshotMetadata, documents[0]);
            if (state is null)
                return FirestoreQuerySnapshot.Owning(snapshotMetadata, documents);

            if (kind == Wire.FrameKind.QueryChanges)
            {
                if (changesStart < 0)
                    throw Fail("The frame has no changes section.");
                return ApplyChanges(state, snapshotMetadata, documents, metadataStart, changesStart, changesEnd);
            }

            if (sequence is not { } number)
                throw Fail("The frame has no sequence section.");

            // Compared as a signed distance, so the count may wrap around 2^32. A full frame ahead of the expected one
            // is accepted (a frame was lost, and this one brings the listener back in step); one behind is a replay.
            if ((int)(number - state.Applied) < 0)
                throw Fail($"Frame {number} is older than the frame expected next, {state.Applied}.", sequenceStart);

            // What the next changes-only frame needs to know about these documents without looking at each: the
            // isFromCache they share, if they do, and how many have pending writes. A full frame is held to no rule
            // about either; whatever its documents say is where the count starts. With no documents at all, they
            // share whatever the snapshot says.
            bool? uniformFromCache = cachedDocumentAt < 0
                ? liveDocumentAt < 0 ? snapshotMetadata.IsFromCache : false
                : liveDocumentAt < 0 ? true : null;

            // The commit comes last, so a frame that fails anywhere above leaves the state as it was.
            FirestoreQuerySnapshot snapshot = FirestoreQuerySnapshot.Owning(snapshotMetadata, documents);
            state.CommitFull(documents, uniformFromCache, pendingDocuments, number);
            return snapshot;
        }

        // Rebuilds the complete result from the previous one and a changes-only frame. `carried` is section 2: the
        // added and modified documents, in the order the changes use them.
        //
        // What a frame can make this allocate is bounded before anything is allocated: the working list is as long as
        // the larger of the previous result and the new one, and the new one can't be larger than the previous result
        // plus the documents the frame really carries. Nothing is allocated per declared change. The previous
        // result's array belongs to the snapshot the app already has, so it is only read.
        private FirestoreQuerySnapshot ApplyChanges(
            QueryFrameState state, FirestoreSnapshotMetadata metadata, FirestoreDocument[] carried,
            int metadataStart, int changesStart, int changesEnd)
        {
            if (state.Documents is not { } previous)
                throw Fail("A changes-only frame arrived before any full query frame.", 6);

            // Every document of a query result has the snapshot's isFromCache, so a carried document that says
            // otherwise is refused. Its pending writes are its own: the snapshot has them when any document does,
            // which is checked once the changes have been applied.
            int contradicting = metadata.IsFromCache ? liveDocumentAt : cachedDocumentAt;
            if (contradicting >= 0)
                throw Fail("A changes-only frame carries a document whose isFromCache differs from the snapshot's.", contradicting);

            position = changesStart;
            limit = changesEnd;
            inSection = true;

            int start = position;
            uint sequence = ReadUInt32();
            if (sequence != state.Applied)
                throw Fail($"Changes-only frame {sequence} does not follow the last applied frame; frame {state.Applied} is expected.", start);

            // A bit this decoder doesn't know could mean anything about how to apply the frame or whom to tell, so it
            // is refused rather than ignored (unlike the flags of sections 1 and 2, which only describe data).
            start = position;
            byte flags = ReadByte();
            if ((flags & ~Wire.ChangesFlags.NotRaised) != 0)
                throw Fail($"A changes-only frame's flags are 0x{flags:X2}; only bit 0 has a meaning.", start);
            bool notRaised = (flags & Wire.ChangesFlags.NotRaised) != 0;

            // The list bounds these two and the indexes below, not the bytes left in the section, so they are read as
            // plain varints and checked against the list.
            start = position;
            int baseCount = ReadVarint();
            if (baseCount != previous.Length)
                throw Fail($"The changes are against a result of {baseCount} documents, but the previous result has {previous.Length}.", start);

            start = position;
            int newCount = ReadVarint();
            if (newCount > (long)previous.Length + carried.Length)
                throw Fail($"A result of {newCount} documents can't come from {previous.Length} documents and {carried.Length} carried ones.", start);

            // A change takes at least three bytes (its type and two indexes), which is all that bounds their number:
            // nothing is allocated for a declared change, and one that replaces a document where it is costs one
            // array slot. The changes that can shift the whole list are counted, and capped, as they are applied.
            int changeCount = ReadCount(minimumBytesEach: 3);

            int capacity = Math.Max(previous.Length, newCount);
            var work = new FirestoreDocument[capacity];
            Array.Copy(previous, work, previous.Length);
            int length = previous.Length;
            int used = 0;
            int pending = state.PendingDocuments;
            int added = 0, removed = 0, moved = 0, replaced = 0;
            for (int change = 0; change < changeCount; change++)
            {
                start = position;
                byte type = ReadByte();
                int oldIndex = ReadVarint() - 1; // Stored +1, so -1 is "none".
                int newIndex = ReadVarint() - 1;
                if (type > Wire.ChangeType.Removed)
                    throw Fail($"Change type {type} is not supported.", start);
                if ((type == Wire.ChangeType.Added) != (oldIndex < 0) || (type == Wire.ChangeType.Removed) != (newIndex < 0))
                    throw Fail("A change's indexes don't fit its type: only an added document has no old index, and only a removed one no new index.", start);
                if (oldIndex >= length)
                    throw Fail($"A change's old index {oldIndex} is past the end of a result of {length} documents.", start);

                // Everything but a replacement in place moves array slots, up to the whole list twice.
                if (oldIndex != newIndex && added + removed + moved == Wire.MaxStructuralChanges)
                {
                    throw Fail(
                        $"A changes-only frame removes, adds or moves more than {Wire.MaxStructuralChanges} documents, the format's limit.", start);
                }

                if (type == Wire.ChangeType.Removed)
                {
                    if (work[oldIndex].Metadata.HasPendingWrites)
                        pending--;
                    RemoveAt(work, oldIndex, ref length);
                    removed++;
                    continue;
                }

                if (used == carried.Length)
                    throw Fail($"The changes need more than the {carried.Length} documents the frame carries.", start);
                FirestoreDocument document = carried[used++];
                if (type == Wire.ChangeType.Modified)
                {
                    // A modification that names another document's place means the two sides disagree about the result.
                    // The paths are compared as they arrived, char for char: two that only read the same are two
                    // documents to Firestore.
                    FirestoreDocument old = work[oldIndex];
                    if (!string.Equals(old.Path, document.Path, StringComparison.Ordinal))
                        throw Fail($"A change modifies \"{document.Path}\", but the document at index {oldIndex} is \"{StartOf(old.Path)}\".", start);
                    if (old.Metadata.HasPendingWrites)
                        pending--;
                    if (oldIndex == newIndex)
                    {
                        if (document.Metadata.HasPendingWrites)
                            pending++;
                        work[oldIndex] = document;
                        replaced++;
                        continue;
                    }

                    RemoveAt(work, oldIndex, ref length);
                    moved++;
                }
                else
                {
                    added++;
                }

                if (newIndex > length)
                    throw Fail($"A change's new index {newIndex} is past the end of a result of {length} documents.", start);

                // Both SDKs list removals before additions, so a list that follows them never outgrows the larger of
                // the two results. One that would is refused rather than given more room.
                if (length == capacity)
                    throw Fail($"A change adds a document to a result that already holds {capacity}, the most this frame's counts allow.", start);
                if (document.Metadata.HasPendingWrites)
                    pending++;
                Array.Copy(work, newIndex, work, newIndex + 1, length - newIndex);
                work[newIndex] = document;
                length++;
            }

            if (position != limit)
            {
                throw Fail(
                    $"Section {Wire.Section.Changes} declared {changesEnd - changesStart} bytes but its content used only {position - changesStart}.",
                    changesStart - 5);
            }

            if (used != carried.Length)
                throw Fail($"The frame carries {carried.Length} documents but its changes use only {used}.", changesStart);
            if (length != newCount)
                throw Fail($"The changes leave {length} documents, but the frame declares a result of {newCount}.", changesStart);

            // A snapshot has pending writes exactly when one of its documents does. The documents the frame doesn't
            // carry kept theirs, so the count says whether the two sides still hold the same result: an encoder
            // that keeps no result can't check this itself, and a frame that fails it is not one to build on.
            if (metadata.HasPendingWrites != (pending > 0))
            {
                throw Fail(
                    metadata.HasPendingWrites
                        ? "A changes-only frame's snapshot has pending writes, but no document of its result has any."
                        : $"A changes-only frame's snapshot has no pending writes, but {pending} documents of its result have some.",
                    metadataStart);
            }

            if (capacity != newCount)
                work = work.AsSpan(0, newCount).ToArray(); // The result shrank; the snapshot owns an array of its exact size.

            // Documents kept from the previous result keep their path, their fields and their own pending writes, and
            // take the snapshot's isFromCache, since a document that did not change is not in the frame to say so
            // itself. One that already has it stays the very same object. When the previous result is known to carry
            // this isFromCache throughout (every result of a changes-only frame does), there is nothing to look at.
            bool fromCache = metadata.IsFromCache;
            int rewrapped = 0;
            if (state.UniformFromCache != fromCache)
            {
                for (int index = 0; index < work.Length; index++)
                {
                    FirestoreDocument document = work[index];
                    if (document.Metadata.IsFromCache != fromCache)
                    {
                        work[index] = new FirestoreDocument(
                            document.Path, true, document.Metadata with { IsFromCache = fromCache }, document.Fields, validated: true);
                        rewrapped++;
                    }
                }
            }

            // The commit comes last, so a frame that fails anywhere above leaves the state as it was. A frame that is
            // not raised is committed like any other: the next frame's changes are against this result.
            FirestoreQuerySnapshot snapshot = FirestoreQuerySnapshot.Owning(metadata, work);
            state.CommitChanges(work, fromCache, pending, sequence, !notRaised, added, removed, moved, replaced, rewrapped);
            NotRaised = notRaised;
            return snapshot;

            static void RemoveAt(FirestoreDocument[] work, int index, ref int length)
            {
                length--;
                Array.Copy(work, index + 1, work, index, length - index);
            }

            // A path from the previous result, as a message quotes it. It is the one thing a rejection reads that
            // didn't come in the frame being rejected, so the frame's size doesn't bound it; quoted whole, a small
            // frame could make the decoder allocate as much again as the longest path it holds.
            static string StartOf(string path)
            {
                const int most = 256;
                if (path.Length <= most)
                    return path;
                int length = char.IsHighSurrogate(path[most - 1]) ? most - 1 : most; // Don't cut a character in two.
                return string.Concat(path.AsSpan(0, length), "...");
            }
        }

        private FirestoreSnapshotMetadata ReadMetadata()
        {
            byte flags = ReadByte();
            return new FirestoreSnapshotMetadata(
                (flags & Wire.MetadataFlags.FromCache) != 0,
                (flags & Wire.MetadataFlags.HasPendingWrites) != 0);
        }

        // Only one level of documents, so its count is allocated exactly: at most 4 bytes of array per frame byte. The
        // documents still to come stay reserved, so a fields map can't claim their bytes too.
        private FirestoreDocument[] ReadDocuments(byte kind)
        {
            int start = position;
            int count = ReadCount(minimumBytesEach: 2);
            if (kind == Wire.FrameKind.Document && count != 1)
                throw Fail($"A document snapshot frame must hold exactly one document, not {count}.", start);
            reserved += 2L * count; // Nothing else is reserved yet, and ReadCount already checked that these fit.
            var documents = new FirestoreDocument[count];
            for (int index = 0; index < count; index++)
            {
                reserved -= 2;
                start = position;
                string path = ReadString();
                if (!FirestoreDocument.IsValidPath(path))
                    throw Fail($"\"{path}\" is not a document path: it is empty, has an empty segment or has an odd number of segments.", start);

                byte flags = ReadByte();
                bool exists = (flags & Wire.DocumentFlags.Exists) != 0;
                if (!exists && kind != Wire.FrameKind.Document)
                    throw Fail("A query snapshot holds a document that does not exist.", start);

                var metadata = new FirestoreSnapshotMetadata(
                    (flags & Wire.DocumentFlags.FromCache) != 0,
                    (flags & Wire.DocumentFlags.HasPendingWrites) != 0);
                if (state is not null)
                {
                    // What a listener in changes mode keeps track of (see the fields these are).
                    if (metadata.HasPendingWrites)
                        pendingDocuments++;
                    if (metadata.IsFromCache)
                    {
                        if (cachedDocumentAt < 0)
                            cachedDocumentAt = start;
                    }
                    else if (liveDocumentAt < 0)
                    {
                        liveDocumentAt = start;
                    }
                }

                FirestoreMap fields = exists ? ReadMapBody(depth: 1) : FirestoreMap.Empty;
                documents[index] = new FirestoreDocument(path, exists, metadata, fields, validated: true);
            }

            return documents;
        }

        private FirestoreValue ReadValue(int depth)
        {
            int start = position;
            byte tag = ReadByte();
            switch (tag)
            {
                case Wire.Tag.Null:
                    return FirestoreValue.Null;
                case Wire.Tag.False:
                    return FirestoreValue.FromBoolean(false);
                case Wire.Tag.True:
                    return FirestoreValue.FromBoolean(true);
                case Wire.Tag.Integer:
                    return FirestoreValue.FromInteger(BinaryPrimitives.ReadInt64LittleEndian(Take(8)));
                case Wire.Tag.Double:
                    return FirestoreValue.FromDouble(BinaryPrimitives.ReadDoubleLittleEndian(Take(8)));
                case Wire.Tag.String:
                    return FirestoreValue.FromString(ReadString());
                case Wire.Tag.Bytes:
                    return FirestoreValue.OwningBytes(Take(ReadLength()).ToArray());
                case Wire.Tag.Timestamp:
                {
                    long seconds = BinaryPrimitives.ReadInt64LittleEndian(Take(8));
                    int nanoseconds = BinaryPrimitives.ReadInt32LittleEndian(Take(4));
                    if (!FirestoreTimestamp.IsValid(seconds, nanoseconds))
                        throw Fail($"Timestamp {seconds}s+{nanoseconds}ns is outside Firestore's range (years 0001 to 9999).", start);
                    return FirestoreValue.ValidatedTimestamp(seconds, nanoseconds);
                }

                case Wire.Tag.GeoPoint:
                {
                    double latitude = BinaryPrimitives.ReadDoubleLittleEndian(Take(8));
                    double longitude = BinaryPrimitives.ReadDoubleLittleEndian(Take(8));
                    if (!FirestoreGeoPoint.IsValid(latitude, longitude))
                    {
                        throw Fail(string.Create(CultureInfo.InvariantCulture,
                            $"Geo point ({latitude}, {longitude}) is outside [-90, 90] x [-180, 180] or NaN."), start);
                    }

                    return FirestoreValue.ValidatedGeoPoint(latitude, longitude);
                }

                case Wire.Tag.Reference:
                {
                    string path = ReadString();
                    if (!FirestoreDocument.IsValidPath(path))
                        throw Fail($"Reference \"{path}\" is not a document path: it is empty, has an empty segment or has an odd number of segments.", start);
                    return FirestoreValue.ValidatedReference(path);
                }
                case Wire.Tag.Array:
                {
                    CheckDepth(depth, start);
                    int count = ReadCount(minimumBytesEach: 1);
                    if (count == 0)
                        return FirestoreValue.FromArray(FirestoreArray.Empty);

                    Reserve(count, start);
                    var items = new FirestoreValue[count];
                    for (int index = 0; index < count; index++)
                    {
                        reserved--;
                        items[index] = ReadValue(depth + 1);
                    }

                    return FirestoreValue.FromArray(FirestoreArray.Owning(items));
                }

                case Wire.Tag.Map:
                    CheckDepth(depth, start);
                    return FirestoreValue.FromMap(ReadMapBody(depth + 1));
                case Wire.Tag.Unsupported:
                    return FirestoreValue.Unsupported(ReadString());
                default:
                    throw Fail($"Value tag {tag} is not supported.", start);
            }
        }

        private FirestoreMap ReadMapBody(int depth)
        {
            int start = position;
            int count = ReadCount(minimumBytesEach: 2);
            if (count == 0)
                return FirestoreMap.Empty;

            // Key hashes (already computed by the key cache) go on a scratch stack for the duplicate check.
            int hashBottom = scratch.HashTop;
            Reserve(2L * count, start);
            var names = new string[count];
            var values = new FirestoreValue[count];
            for (int index = 0; index < count; index++)
            {
                reserved -= 2;
                names[index] = ReadKey();
                values[index] = ReadValue(depth);
            }

            if (scratch.HasDuplicateKey(names, hashBottom, out string? duplicate))
                throw Fail($"The map key \"{duplicate}\" appears twice.", start);
            scratch.PopHashes(hashBottom);
            return FirestoreMap.Owning(names, values);
        }

        // An array item takes at least one byte (its tag), a map entry at least two (a key length and a tag) and a document
        // at least two (a path length and its flags), so in a frame that can decode, the minimum size of everything still
        // declared always fits in the bytes left in the section. A frame
        // whose declared counts don't is rejected here, before anything is allocated for them.
        private void Reserve(long bytes, int start)
        {
            CheckFits(bytes, start);
            reserved += bytes;
        }

        private readonly void CheckFits(long bytes, int start)
        {
            if (reserved + bytes > limit - position)
            {
                throw Fail(string.Create(CultureInfo.InvariantCulture,
                    $"Declared counts need at least {reserved + bytes:N0} more bytes, but only {limit - position:N0} are left in the section."), start);
            }
        }

        // A string's, key's or bytes value's length, which must fit beside what the open containers still reserve, so
        // a value can't claim (and be allocated for) bytes that the items declared after it need.
        private int ReadLength()
        {
            int start = position;
            int length = ReadCount(minimumBytesEach: 1);
            CheckFits(length, start);
            return length;
        }

        private readonly void CheckDepth(int depth, int start)
        {
            if (depth >= Wire.MaxDepth)
                throw Fail(
                    $"An array or map is nested at depth {depth}; the format's limit is {Wire.MaxDepth - 1}.", start);
        }

        // Field names repeat across every document of a snapshot, so they are decoded once per frame.
        private string ReadKey()
        {
            int start = position;
            ReadOnlySpan<byte> bytes = Take(ReadLength());
            try
            {
                return scratch.Key(bytes);
            }
            catch (DecoderFallbackException)
            {
                throw Fail("A map key is not valid UTF-8.", start);
            }
        }

        private string ReadString()
        {
            int start = position;
            ReadOnlySpan<byte> bytes = Take(ReadLength());
            try
            {
                return Utf8(bytes);
            }
            catch (DecoderFallbackException)
            {
                throw Fail("A string is not valid UTF-8.", start);
            }
        }

        // A count can never exceed the bytes left in the section, which stops a corrupt count from forcing a huge allocation.
        private int ReadCount(int minimumBytesEach)
        {
            int start = position;
            int value = ReadVarint();
            if ((uint)value > (uint)(limit - position) / (uint)minimumBytesEach)
                throw Fail($"Length {value} runs past the end of the section.", start);
            return value;
        }

        // A varint in its only accepted shape. On its own it says nothing about how much data follows, so only a
        // number that something else bounds (an index or a size checked against a list) is read without ReadCount.
        private int ReadVarint()
        {
            int start = position;
            uint value = 0;
            for (int index = 0; ; index++)
            {
                byte next = ReadByte();

                // The fifth byte holds bits 28-30 of a value no larger than 2^31-1, so it is at most 0x07 and ends
                // the varint; anything above that is an over-long or out-of-range encoding.
                if (index == 4 && next > 0x07)
                    throw Fail("A varint is longer than 5 bytes or larger than 2^31-1.", start);
                value |= (uint)(next & 0x7F) << (7 * index);
                if ((next & 0x80) == 0)
                {
                    if (index > 0 && next == 0)
                        throw Fail("A varint is not in its shortest form.", start);
                    break;
                }
            }

            // At most 2^31-1: a fifth byte above 0x07 was refused.
            return (int)value;
        }

        private uint ReadUInt32() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));

        private byte ReadByte() => Take(1)[0];

        private ReadOnlySpan<byte> Take(int count)
        {
            if (count > limit - position)
            {
                throw Fail(!inSection
                    ? "The frame ends in the middle of a value."
                    : string.Create(CultureInfo.InvariantCulture, $"A value runs past the end of its section, which ends at byte {limit}."));
            }

            ReadOnlySpan<byte> taken = frame.Slice(position, count);
            position += count;
            return taken;
        }

        private readonly PeerlessFormatException Fail(string message) => Fail(message, position);

        private readonly PeerlessFormatException Fail(string message, int offset) =>
            new(changesFrame ? ChangesFrameRejectedPrefix + message + ChangesFrameRejectedSuffix : message, offset);
    }

    /// <summary>
    /// Per-thread working memory for one decode: the field-name cache, the key hashes and the duplicate-key table.
    /// Kept between decodes while it stays small, so after a thread's first decode the only allocation here is a copy
    /// of each new field name's bytes, once per frame. Normally about 5 KB; a thread that decoded a map with thousands
    /// of keys keeps tables of up to <see cref="MaxRetainedTable"/> entries each (about 128 KB), and a larger one is dropped.
    /// </summary>
    private sealed class Scratch
    {
        private const int InitialStack = 64;
        private const int MaxRetainedTable = 16 * 1024; // larger hash/duplicate tables (a huge map) are left for the GC
        private const int KeyCacheSize = 256;
        private const int KeyCacheLimit = KeyCacheSize / 2;
        private const int MaxProbes = 8;

        // The key hash is keyed per process (see SipHash13), so crafted keys can't target the cache or the duplicate
        // table. MaxProbes here and the probe limit and sort fallback in HasDuplicateKey still bound the worst case.

        /// <summary>Test-only (see <see cref="CollideKeyHashesForTesting"/>); set at the start of each decode.</summary>
        public bool CollideKeyHashes { get; set; }

        private readonly byte[]?[] cachedBytes = new byte[KeyCacheSize][];
        private readonly string?[] cachedKeys = new string[KeyCacheSize];
        private int cachedCount;

        private uint[] hashes = new uint[InitialStack];
        private int[] seen = [];

        public int HashTop { get; private set; }

        public void PopHashes(int bottom) => HashTop = bottom;

        // Uses the hashes the key cache computed while reading the keys (pushed from hashBottom, one per key): small maps
        // compare pairwise, larger ones go through an open-addressing table of key indexes kept with the scratch. A key
        // that probes past 4 * log2(table size) slots (keys crafted to collide; random hashes stay well under it) switches
        // the whole map to an O(n log n) sort of the key indexes, so the check never goes quadratic.
        public bool HasDuplicateKey(string[] names, int hashBottom, out string? duplicate)
        {
            ReadOnlySpan<uint> keyHashes = hashes.AsSpan(hashBottom, names.Length);
            duplicate = null;
            if (names.Length <= 8)
            {
                for (int left = 1; left < names.Length; left++)
                {
                    for (int right = 0; right < left; right++)
                    {
                        if (keyHashes[left] == keyHashes[right] && string.Equals(names[left], names[right], StringComparison.Ordinal))
                        {
                            duplicate = names[left];
                            return true;
                        }
                    }
                }

                return false;
            }

            // Capped at 2^30 so the size stays a positive int: a section holds fewer than 2^30 entries at two bytes each,
            // so the table never fills and still has room for the sort's index list.
            int size = (int)Math.Min(BitOperations.RoundUpToPowerOf2((uint)names.Length * 2), 1u << 30);
            if (seen.Length < size)
                seen = new int[size];
            int mask = size - 1;
            int maxProbes = 4 * BitOperations.Log2((uint)size);
            try
            {
                for (int index = 0; index < names.Length; index++)
                {
                    int slot = (int)keyHashes[index] & mask;
                    int probes = 0;
                    while (seen[slot] is var occupied and > 0)
                    {
                        int other = occupied - 1;
                        if (keyHashes[other] == keyHashes[index] && string.Equals(names[other], names[index], StringComparison.Ordinal))
                        {
                            duplicate = names[index];
                            return true;
                        }

                        if (++probes == maxProbes)
                            return HasDuplicateKeyBySorting(names, hashBottom, out duplicate);

                        slot = (slot + 1) & mask;
                    }

                    seen[slot] = index + 1;
                }

                return false;
            }
            finally
            {
                Array.Clear(seen, 0, size);
            }
        }

        // Reuse the table as a sortable list of indexes. Collisions cannot force quadratic probing, and sorting
        // the indexes preserves the decoded map's key order and its correspondence with the values. Equal keys have
        // equal hashes, so ordering by hash first still puts duplicates next to each other while most comparisons
        // stay integer ones.
        private bool HasDuplicateKeyBySorting(string[] names, int hashBottom, out string? duplicate)
        {
            Span<int> indexes = seen.AsSpan(0, names.Length);
            for (int index = 0; index < indexes.Length; index++)
                indexes[index] = index;

            indexes.Sort(new KeyIndexComparer(names, hashes, hashBottom));
            for (int index = 1; index < indexes.Length; index++)
            {
                string key = names[indexes[index]];
                if (string.Equals(key, names[indexes[index - 1]], StringComparison.Ordinal))
                {
                    duplicate = key;
                    return true;
                }
            }

            duplicate = null;
            return false;
        }

        private readonly struct KeyIndexComparer(string[] names, uint[] hashes, int hashBottom) : IComparer<int>
        {
            public int Compare(int left, int right)
            {
                int byHash = hashes[hashBottom + left].CompareTo(hashes[hashBottom + right]);
                return byHash != 0 ? byHash : string.CompareOrdinal(names[left], names[right]);
            }
        }

        // Field names, decoded once per frame. The probe length is capped, so even keys crafted to collide cost a
        // bounded number of comparisons each; past the cap a key is simply decoded without caching.
        public string Key(ReadOnlySpan<byte> bytes)
        {
            uint hash = CollideKeyHashes ? 0 : KeyHash(bytes);

            if (HashTop == hashes.Length)
                Array.Resize(ref hashes, hashes.Length * 2);
            hashes[HashTop++] = hash;

            if (bytes.IsEmpty)
                return string.Empty;

            for (int probe = 0; probe < MaxProbes; probe++)
            {
                int slot = (int)((hash + (uint)probe) & (KeyCacheSize - 1));
                if (cachedBytes[slot] is not { } existing)
                {
                    string text = Utf8(bytes);
                    if (cachedCount < KeyCacheLimit)
                    {
                        cachedBytes[slot] = bytes.ToArray();
                        cachedKeys[slot] = text;
                        cachedCount++;
                    }

                    return text;
                }

                if (bytes.SequenceEqual(existing))
                    return cachedKeys[slot] ?? string.Empty;
            }

            return Utf8(bytes);
        }

        // Clears what the last decode left (so no strings or values outlive it) and says whether to keep this scratch.
        public bool Reset()
        {
            HashTop = 0;
            if (cachedCount > 0)
            {
                Array.Clear(cachedBytes);
                Array.Clear(cachedKeys);
                cachedCount = 0;
            }

            return hashes.Length <= MaxRetainedTable && seen.Length <= MaxRetainedTable;
        }
    }
}
