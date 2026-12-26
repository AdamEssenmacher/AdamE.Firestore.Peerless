namespace AdamE.Firestore.Peerless;

/// <summary>
/// What one query listener in changes mode keeps between frames (see <c>docs/wire-format.md</c>, version 1.1): its
/// last result, which a changes-only frame is applied to, and the sequence number of the frame it expects next.
/// Internal: a query listener on Android, and one on iOS whose callbacks run on the main queue, has one unless the app
/// asked for full frames.
/// </summary>
/// <remarks>
/// Not thread-safe: a listener decodes one frame at a time. Only <see cref="SnapshotDecoder"/> writes it, as the last
/// step of a decode that succeeded, so a rejected frame leaves it exactly as it was. The result it holds is the one
/// the next frame builds on, whether or not the listener's callback was shown it: a frame that is not raised still
/// replaces the result. It holds the listener's last result, so whatever holds the state keeps that result alive.
/// </remarks>
internal sealed class QueryFrameState
{
    private static long totalChangesFrames;
    private static long totalNotRaisedFrames;
    private int claimed;

    /// <summary>
    /// Changes-only frames applied by every state in this process, raised or not, so a run that only goes through the
    /// public API can still show that such frames were used.
    /// </summary>
    public static long TotalChangesFrames => Interlocked.Read(ref totalChangesFrames);

    /// <summary>Of <see cref="TotalChangesFrames"/>, the frames that were applied without being raised.</summary>
    public static long TotalNotRaisedFrames => Interlocked.Read(ref totalNotRaisedFrames);

    /// <summary>
    /// The last result, or null before the first full frame. It is the array the last snapshot wraps, so it is never
    /// written again: the next frame builds its own.
    /// </summary>
    public FirestoreDocument[]? Documents { get; private set; }

    /// <summary>
    /// Set when every document of <see cref="Documents"/> is known to carry exactly this <c>isFromCache</c>, which lets
    /// the next changes-only frame whose snapshot has the same one skip looking at each document.
    /// </summary>
    public bool? UniformFromCache { get; private set; }

    /// <summary>
    /// How many documents of <see cref="Documents"/> have pending writes. A changes-only frame adjusts it for the
    /// documents it removes, replaces and adds, so the decoder knows whether any document of the new result has
    /// pending writes without looking at the ones the frame does not carry.
    /// </summary>
    public int PendingDocuments { get; private set; }

    /// <summary>The sequence number expected next: one more (modulo 2³²) than the last applied frame's.</summary>
    public uint Applied { get; private set; }

    /// <summary>Full query frames applied.</summary>
    public long FullFrames { get; private set; }

    /// <summary>Changes-only frames applied, raised or not.</summary>
    public long ChangesFrames { get; private set; }

    /// <summary>
    /// Of <see cref="ChangesFrames"/>, the frames that were applied without being raised: the result changed, and the
    /// listener's callback was not to be called.
    /// </summary>
    public long NotRaisedFrames { get; private set; }

    /// <summary>Documents that changes-only frames added to the result.</summary>
    public long Added { get; private set; }

    /// <summary>Documents that changes-only frames removed from the result.</summary>
    public long Removed { get; private set; }

    /// <summary>Modified documents that changes-only frames put at a different index.</summary>
    public long Moved { get; private set; }

    /// <summary>Modified documents that changes-only frames replaced where they were.</summary>
    public long Replaced { get; private set; }

    /// <summary>
    /// Documents kept from the previous result but given the new snapshot's <c>isFromCache</c>: a new document object
    /// around the same path and fields, with the pending writes it had.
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

    /// <summary>
    /// Decodes the listener's next frame as the other overload does, without saying whether the listener is to be
    /// shown it. No listener may go by this one: a frame that is not raised must not reach the app's callback, and
    /// this entry cannot tell its caller which frames those are. It is here only so that the platform receivers
    /// written before frames could be "not raised" still build, and it is deleted in the change that moves them to
    /// the other overload, so that a call site left behind stops compiling.
    /// </summary>
    /// <exception cref="PeerlessFormatException">
    /// The frame is malformed, out of sequence or does not fit the last result. The state is unchanged.
    /// </exception>
    public FirestoreQuerySnapshot Decode(ReadOnlySpan<byte> frame) => SnapshotDecoder.DecodeQuery(frame, this, out _);

    /// <summary>
    /// Decodes the listener's next frame, full or changes-only, remembers its result, and says whether the listener is
    /// to be shown it.
    /// </summary>
    /// <param name="frame">The frame.</param>
    /// <param name="raised">
    /// False when the frame is a changes-only frame marked "not raised": the snapshot is one Firestore would not have
    /// raised to a listener registered the way the app asked. The result is remembered all the same, since the next
    /// frame builds on it, and the snapshot is returned, but the listener's callback must not be called. A full frame
    /// is always raised.
    /// </param>
    /// <exception cref="PeerlessFormatException">
    /// The frame is malformed, out of sequence or does not fit the last result. The state is unchanged.
    /// </exception>
    public FirestoreQuerySnapshot Decode(ReadOnlySpan<byte> frame, out bool raised) =>
        SnapshotDecoder.DecodeQuery(frame, this, out raised);

    // A full frame replaces the result whatever came before, which is how a listener that lost a frame gets back in
    // step. Its documents carry whatever flags the frame gave each of them, so the decoder says what it saw of them
    // as it read them: how many have pending writes, and the isFromCache they all share, if they do.
    internal void CommitFull(FirestoreDocument[] documents, bool? uniformFromCache, int pendingDocuments, uint sequence)
    {
        Documents = documents;
        UniformFromCache = uniformFromCache;
        PendingDocuments = pendingDocuments;
        Applied = sequence + 1;
        FullFrames++;
    }

    internal void CommitChanges(
        FirestoreDocument[] documents, bool fromCache, int pendingDocuments, uint sequence, bool raised,
        int added, int removed, int moved, int replaced, int rewrapped)
    {
        Documents = documents;
        UniformFromCache = fromCache;
        PendingDocuments = pendingDocuments;
        Applied = sequence + 1;
        ChangesFrames++;
        Added += added;
        Removed += removed;
        Moved += moved;
        Replaced += replaced;
        Rewrapped += rewrapped;
        Interlocked.Increment(ref totalChangesFrames);
        if (!raised)
        {
            NotRaisedFrames++;
            Interlocked.Increment(ref totalNotRaisedFrames);
        }
    }
}
