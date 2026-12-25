namespace AdamE.Firestore.Peerless;

/// <summary>
/// What one query listener in changes mode keeps between frames (see <c>docs/wire-format.md</c>, version 1.1): its
/// last result, which a changes-only frame is applied to, and the sequence number of the frame it expects next. An
/// internal, off-by-default prototype; nothing public reaches it.
/// </summary>
/// <remarks>
/// Not thread-safe: a listener decodes one frame at a time. Only <see cref="SnapshotDecoder"/> writes it, as the last
/// step of a decode that succeeded, so a rejected frame leaves it exactly as it was and the snapshot a callback
/// receives is always the one the next frame builds on. It holds the listener's last result, so whatever holds the
/// state keeps that result alive.
/// </remarks>
internal sealed class QueryFrameState
{
    private static long totalChangesFrames;
    private int claimed;

    /// <summary>
    /// Changes-only frames applied by every state in this process, so a run that only goes through the public API can
    /// still show that such frames were used.
    /// </summary>
    public static long TotalChangesFrames => Interlocked.Read(ref totalChangesFrames);

    /// <summary>
    /// The last result, or null before the first full frame. It is the array the last snapshot wraps, so it is never
    /// written again: the next frame builds its own.
    /// </summary>
    public FirestoreDocument[]? Documents { get; private set; }

    /// <summary>
    /// Set when every document of <see cref="Documents"/> is known to carry exactly this metadata, which lets the
    /// next changes-only frame with the same metadata skip looking at each one.
    /// </summary>
    public FirestoreSnapshotMetadata? Uniform { get; private set; }

    /// <summary>The sequence number expected next: one more (modulo 2³²) than the last applied frame's.</summary>
    public uint Applied { get; private set; }

    /// <summary>Full query frames applied.</summary>
    public long FullFrames { get; private set; }

    /// <summary>Changes-only frames applied.</summary>
    public long ChangesFrames { get; private set; }

    /// <summary>Documents that changes-only frames added to the result.</summary>
    public long Added { get; private set; }

    /// <summary>Documents that changes-only frames removed from the result.</summary>
    public long Removed { get; private set; }

    /// <summary>Modified documents that changes-only frames put at a different index.</summary>
    public long Moved { get; private set; }

    /// <summary>Modified documents that changes-only frames replaced where they were.</summary>
    public long Replaced { get; private set; }

    /// <summary>
    /// Documents kept from the previous result but given the new snapshot's metadata: a new document object around
    /// the same fields.
    /// </summary>
    public long Rewrapped { get; private set; }

    /// <summary>
    /// Marks the state as belonging to a listener. A state follows one encoder's frames, so a second listener using
    /// it would fail on its first frame; this fails at registration instead.
    /// </summary>
    /// <exception cref="InvalidOperationException">The state was already given to a listener.</exception>
    public void Claim()
    {
        if (Interlocked.Exchange(ref claimed, 1) != 0)
            throw new InvalidOperationException("This query frame state already belongs to a listener; each listener needs its own.");
    }

    /// <summary>
    /// Gives the state back when the listener it was claimed for was never registered (Firestore refused to listen),
    /// so the caller can try again with it. A state that has applied a frame stays claimed: it follows an encoder
    /// that is gone, and no other encoder's frames fit it.
    /// </summary>
    /// <remarks>Only for a listener that has stopped, so nothing can be decoding through the state.</remarks>
    public void Unclaim()
    {
        if (Documents is null)
            Volatile.Write(ref claimed, 0);
    }

    /// <summary>Decodes the listener's next frame, full or changes-only, and remembers its result.</summary>
    /// <exception cref="PeerlessFormatException">
    /// The frame is malformed, out of sequence or does not fit the last result. The state is unchanged.
    /// </exception>
    public FirestoreQuerySnapshot Decode(ReadOnlySpan<byte> frame) => SnapshotDecoder.DecodeQuery(frame, this);

    // A full frame replaces the result whatever came before, which is how a listener that lost a frame gets back in
    // step. Its documents carry whatever flags the frame gave each of them, so nothing is known to be uniform.
    internal void CommitFull(FirestoreDocument[] documents, uint sequence)
    {
        Documents = documents;
        Uniform = null;
        Applied = sequence + 1;
        FullFrames++;
    }

    internal void CommitChanges(
        FirestoreDocument[] documents, FirestoreSnapshotMetadata uniform, uint sequence,
        int added, int removed, int moved, int replaced, int rewrapped)
    {
        Documents = documents;
        Uniform = uniform;
        Applied = sequence + 1;
        ChangesFrames++;
        Added += added;
        Removed += removed;
        Moved += moved;
        Replaced += replaced;
        Rewrapped += rewrapped;
        Interlocked.Increment(ref totalChangesFrames);
    }
}
