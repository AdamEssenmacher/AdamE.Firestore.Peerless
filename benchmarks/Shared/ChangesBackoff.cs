namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>What the shim's rule does with one snapshot of a query listener's view (<see cref="ChangesBackoff"/>).</summary>
internal enum FrameDue
{
    /// <summary>The shim asks Firestore what changed and sends only that, and the app is shown the snapshot.</summary>
    ChangesOnly,

    /// <summary>
    /// The shim asks, and sends the few documents replaced for .NET to put in the result it keeps. The app is not
    /// shown the snapshot: it is the acknowledgement of a write to a listener that did not ask for metadata changes.
    /// </summary>
    NotRaised,

    /// <summary>The shim is backing off: it sends the whole result without asking what changed.</summary>
    FullNotAsked,

    /// <summary>
    /// The shim asks, but the list has more structural changes (removals, additions, moves) than one frame may hold,
    /// so it sends the whole result.
    /// </summary>
    FullTooLong,

    /// <summary>
    /// The whole result, without asking and without the back-off having a part in it: the listener's first snapshot,
    /// one with no result to build on, or one whose size against the result before says so.
    /// </summary>
    Full,

    /// <summary>Nothing is sent: the app is not shown the snapshot and .NET is not told of it.</summary>
    Nothing,
}

/// <summary>
/// One snapshot of a query's view, as the shim's callback is given it. A listener registered for changes-only frames
/// hears every snapshot of the view, whatever the app asked for.
/// </summary>
/// <param name="Size">How many documents the result holds.</param>
/// <param name="Pending">Whether the snapshot has pending writes.</param>
/// <param name="FromCache">Whether the snapshot is from the cache.</param>
/// <param name="Changes">
/// The entries of the change list with metadata changes: every document the SDK replaced since the snapshot before,
/// one whose pending state alone changed included. Only looked at when the rule asks for the list.
/// </param>
/// <param name="Removed">How many of them are removals.</param>
/// <param name="Structural">How many of them are removals, additions or moves: everything not replaced where it is.</param>
/// <param name="ChangedWithoutMetadata">
/// The entries of the change list without metadata changes. When it has one, the SDK would raise the snapshot to a
/// listener registered without metadata changes that has had its first.
/// </param>
internal readonly record struct ViewSnapshot(
    int Size, bool Pending, bool FromCache, int Changes, int Removed, int Structural, int ChangedWithoutMetadata)
{
    /// <summary>A listener's first snapshot: every document is new to it.</summary>
    public static ViewSnapshot First(int size, bool fromCache = false) =>
        new(size, Pending: false, fromCache, Changes: size, Removed: 0, Structural: size, ChangedWithoutMetadata: size);

    /// <summary>Whether the SDK raises it to a listener registered the way the app asked.</summary>
    public bool Raised(bool appMetadata, bool first) => appMetadata || first || ChangedWithoutMetadata > 0;
}

/// <summary>
/// What the shims (Android's and iOS's, by the same rule) do with each snapshot of one query listener that asked for
/// changes-only frames. Written from the rule and not from either shim's code, so that a shim which gets the rule
/// wrong fails the run that measures it. scripts/frames_proof.py states it a third time, and both are held to
/// benchmarks/Shared/ChangesBackoff.vectors.txt.
/// </summary>
/// <remarks>
/// <para>
/// Which snapshots the app is shown. One that asked for metadata changes is shown all of them. One that did not is
/// shown the first, and after it each snapshot the SDK would have raised to a listener registered without metadata
/// changes: one in which a document was added, removed, or changed in what the SDK compares. A snapshot in which only
/// isFromCache changed, or only the pending state of documents, is not shown.
/// </para>
/// <para>
/// Which snapshots are sent in full without asking. The first. One with no result to build on. One whose sizes say
/// so: either result is empty, the new one is under half or over twice the one before, or they are more than
/// <see cref="MaxStructuralChanges"/> apart. None of these moves the back-off, with one exception: when the result
/// built on has at most <see cref="SmallBase"/> documents and more than doubles, the back-off is forgotten (with no
/// result to build on it is not). And one sent while backing off, which uses up one of the back-off's snapshots.
/// </para>
/// <para>
/// The back-off. Asking Firestore what changed costs about as much per change as sending the document, and whether a
/// snapshot changed most of its result is only known once the list is there. So after a large list the shim sends the
/// next snapshots in full without asking: one, then twice as many after each further large list, up to the maximum.
/// The first list that is not large ends that. A list is large when its entries and the documents it carries (every
/// entry but a removal) together outnumber the result, or when it has more structural changes than a frame may hold
/// and they are more than a quarter of the result. A list the shim did ask for is sent as a changes-only frame however
/// much it carries, unless it has more structural changes than that; documents replaced where they are don't count.
/// </para>
/// <para>
/// Snapshots the app is not shown. With nothing pending before or after, only isFromCache changed: nothing is sent and
/// the result .NET keeps is still good. Otherwise documents were replaced. When the list was asked for and has at most
/// <see cref="MaxNotRaisedChanges(int)"/> entries (32, or a quarter of the result when that is more), they are sent in a
/// frame the app is not shown. When it is longer, or was not asked for because the shim is backing off, nothing is
/// sent and .NET's result is behind, so the next snapshot the app is shown goes in full. If that was the back-off's
/// doing, that full frame uses up one of its snapshots, as if it had been sent while backing off: so a back-off runs
/// out over an app's own writes and their acknowledgements too. None of these snapshots starts, lengthens or ends a
/// back-off.
/// </para>
/// <para>
/// An acknowledgement whose list is not worth building. The shim remembers how many entries the last list it built for
/// a snapshot with pending writes had: the list with metadata changes if it asked for that one, else the list without
/// them if it asked for that, else none. When the snapshot before had pending writes and more entries than a frame the
/// app is not shown may have for the new result's size, the new result is as long as the one built on, and the app did
/// not ask for metadata changes, the shim asks for the list without metadata changes before the other. (A result of
/// another length has gained or lost a document, which the app is always shown, so the shim then asks only for the
/// other. The code below needs no such condition: the list without metadata changes has an entry then, which gives the
/// same answer.) If that is empty the app is not shown the snapshot: nothing is
/// sent, the result .NET keeps is given up, and the other list is not asked for, so it can't start a back-off either.
/// If it has an entry the snapshot is shown and everything goes on as it would have. This is no back-off: the mode
/// that never backs off does it too.
/// </para>
/// <para>
/// This assumes lists that agree with their snapshot, which Firestore's are, and callbacks on the main thread, which
/// every benchmark listener's are. The shim sends a full frame for a list that does not agree, and on iOS for a
/// snapshot delivered off the main thread.
/// </para>
/// </remarks>
/// <param name="appMetadata">Whether the app asked for metadata changes.</param>
/// <param name="always">The mode that never backs off (<c>QueryFrames.ChangesAlways</c>).</param>
/// <param name="maxBackoff">
/// The most snapshots in a row sent in full without asking. The shims' is <see cref="MaxBackoff"/>; another value
/// says what a shim built with it would do.
/// </param>
internal sealed class ChangesBackoff(bool appMetadata = false, bool always = false, int maxBackoff = ChangesBackoff.MaxBackoff)
{
    /// <summary>The most snapshots in a row the shims send in full without asking.</summary>
    public const int MaxBackoff = 4;

    /// <summary>
    /// The longest list sent in a frame the app is not shown, over a result small enough that a quarter of it is less.
    /// </summary>
    public const int MinNotRaisedCap = 32;

    /// <summary>The largest result whose more than doubling makes the shim forget its back-off.</summary>
    public const int SmallBase = 32;

    /// <summary>
    /// The most removals, additions and moves one changes-only frame may hold. The format's own limit
    /// (<c>Wire.MaxStructuralChanges</c>), restated so this file needs nothing of the library; the benchmark apps
    /// check the two agree before they measure anything.
    /// </summary>
    public const int MaxStructuralChanges = 1024;

    // Whether the last frame sent can be built on, and how many documents its result held.
    private bool baseValid;
    private int baseCount;

    // About the last snapshot seen, sent or not.
    private bool seenFirst;
    private bool prevPending;
    private bool prevFromCache;

    // How many entries the list built for the last snapshot had, when that snapshot had pending writes. 0 when it had
    // none, or when no list was built for it.
    private int pendingListed;

    // Set when a snapshot the app was not shown cost the result to build on because of the back-off.
    private bool baseLostToBackOff;

    /// <summary>Snapshots still to be sent in full without asking.</summary>
    public int Quiet { get; private set; }

    /// <summary>How many the last large list asked for, which the next large list doubles.</summary>
    public int Backoff { get; private set; }

    /// <summary>Whether the next snapshot has a result to build on.</summary>
    public bool HasBase => baseValid;

    /// <summary>
    /// The listener's next snapshot when nothing is or was pending and it came from where the one before did: its
    /// change list has <paramref name="changes"/> entries, <paramref name="removed"/> of them removals and the rest
    /// documents replaced where they are, and its result has <paramref name="size"/> documents.
    /// </summary>
    public FrameDue Next(int changes, int removed, int size) =>
        Next(new ViewSnapshot(size, Pending: false, prevFromCache, changes, removed, Structural: removed,
            ChangedWithoutMetadata: changes));

    /// <summary>The listener's next snapshot: says what the shim must do with it.</summary>
    public FrameDue Next(in ViewSnapshot snapshot)
    {
        bool usable = baseValid;
        baseValid = false;
        bool first = !seenFirst;
        bool wasPending = prevPending;
        bool wasFromCache = prevFromCache;
        int listedBefore = pendingListed;
        seenFirst = true;
        prevPending = snapshot.Pending;
        prevFromCache = snapshot.FromCache;
        pendingListed = 0;
        int size = snapshot.Size;
        int quietAfter = Quiet;
        int backoffAfter = Backoff;

        bool settled = !snapshot.Pending && !wasPending;
        bool shown = appMetadata || first || (settled && snapshot.FromCache == wasFromCache);
        bool possible = usable && !SizesSayFull(baseCount, size);
        if (usable && baseCount <= SmallBase && size > 2L * baseCount)
        {
            quietAfter = 0;
            backoffAfter = 0;
        }

        bool backingOff = possible && Quiet > 0;
        if (!possible || backingOff)
        {
            // The list with metadata changes is not asked for. A result of another size than the one built on has
            // gained or lost a document, which the app is always shown; otherwise the list without them decides.
            if (!shown && !(usable && size != baseCount))
            {
                if (snapshot.Pending)
                    pendingListed = snapshot.ChangedWithoutMetadata;
                if (snapshot.ChangedWithoutMetadata == 0)
                {
                    if (settled)
                        baseValid = usable;
                    else if (backingOff)
                        baseLostToBackOff = true;
                    return FrameDue.Nothing;
                }
            }

            bool quietOne = backingOff || baseLostToBackOff;
            if (quietOne)
                quietAfter = Quiet - 1;
            Sent(size, quietAfter, backoffAfter);
            return quietOne ? FrameDue.FullNotAsked : FrameDue.Full;
        }

        if (!appMetadata && wasPending && listedBefore > MaxNotRaisedChanges(size))
        {
            // As long a list as the one before would be thrown away if the app is not shown the snapshot, so that is
            // settled first, by the list without metadata changes.
            if (snapshot.ChangedWithoutMetadata == 0)
                return FrameDue.Nothing;
            shown = true;
        }

        int count = snapshot.Changes;
        if (snapshot.Pending)
            pendingListed = count;
        if (!shown)
        {
            bool raised = snapshot.Structural > 0
                || (count > 0 && (settled || snapshot.ChangedWithoutMetadata > 0));
            if (!raised)
            {
                if (count == 0)
                {
                    baseValid = usable;
                    return FrameDue.Nothing;
                }

                if (count > MaxNotRaisedChanges(size))
                    return FrameDue.Nothing;
                Sent(size, quietAfter, backoffAfter);
                return FrameDue.NotRaised;
            }
        }

        if (!always)
        {
            backoffAfter = Large(count, count - snapshot.Removed, snapshot.Structural, size) ? NextBackoff(Backoff) : 0;
            quietAfter = backoffAfter;
        }

        Sent(size, quietAfter, backoffAfter);
        return snapshot.Structural <= MaxStructuralChanges ? FrameDue.ChangesOnly : FrameDue.FullTooLong;
    }

    /// <summary>The longest list sent in a frame the app is not shown, for a new result of <paramref name="size"/>.</summary>
    public static int MaxNotRaisedChanges(int size) => Math.Max(MinNotRaisedCap, size / 4);

    /// <summary>Whether the sizes of the result built on and of the new one alone say the snapshot is sent in full.</summary>
    public static bool SizesSayFull(int baseCount, int size) =>
        baseCount == 0 || size == 0 || 2L * size < baseCount || size > 2L * baseCount
        || Math.Abs((long)size - baseCount) > MaxStructuralChanges;

    /// <summary>Whether a change list was costly enough to stop asking for a while.</summary>
    public static bool Large(int changes, int carried, int structural, int size) =>
        (long)changes + carried > size || (structural > MaxStructuralChanges && 4L * structural > size);

    private int NextBackoff(int backoff) => backoff == 0 ? 1 : Math.Min(2 * backoff, maxBackoff);

    private void Sent(int size, int quietAfter, int backoffAfter)
    {
        baseCount = size;
        baseValid = true;
        Quiet = quietAfter;
        Backoff = backoffAfter;
        baseLostToBackOff = false;
    }
}
