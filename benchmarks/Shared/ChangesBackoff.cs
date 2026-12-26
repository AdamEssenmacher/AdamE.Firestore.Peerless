namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>How the shim's rule says a snapshot must reach .NET (<see cref="ChangesBackoff"/>).</summary>
internal enum FrameDue
{
    /// <summary>The shim asks Firestore what changed and sends only that.</summary>
    ChangesOnly,

    /// <summary>The shim is backing off: it sends the whole result without asking what changed.</summary>
    FullNotAsked,

    /// <summary>
    /// The shim asks, but the list has more structural changes (removals, additions, moves) than one frame may hold,
    /// so it sends the whole result.
    /// </summary>
    FullTooLong,
}

/// <summary>
/// What the shims (Android's and iOS's, by the same rule) do, in changes mode, with each snapshot of one listener
/// that could be a changes-only frame: one with a result to build on that was not empty, and no pending writes before
/// or after. On iOS it must also be delivered on the main thread, as the frame it builds on was, which every
/// benchmark listener's is. Written from the rule and not from either shim's code, so that a shim which gets the
/// rule wrong fails the run that measures it.
/// </summary>
/// <remarks>
/// <para>
/// The rule. Asking Firestore what changed costs about as much per change as sending the document (measured on
/// Android), and whether a snapshot changed most of its result is only known once the list is there. So after a
/// large list the shim sends the next snapshots in full without asking: one, then twice as many after each further
/// large list, up to <see cref="MaxBackoff"/>. The first list that is not large ends that. A list is large when its
/// entries and the documents it carries (every entry but a removal) together outnumber the result. A list the shim
/// did ask for is sent as a changes-only frame however much it carries, unless it has more structural changes
/// (removals, additions, and modifications that move their document) than a frame may hold; documents modified where
/// they are don't count toward that. Such a list is sent in full. It is large by the same count as any other, and
/// also when its structural changes are more than a quarter of the result. Of structural changes this class is told
/// only the removals: its callers' other entries are documents modified where they are.
/// </para>
/// <para>
/// A new listener has nothing to sit out, and its first snapshot is not one the rule counts (there is nothing to
/// build on). This assumes lists that agree with their snapshot, which Firestore's are; the shim sends a full frame
/// for one that does not.
/// </para>
/// </remarks>
internal sealed class ChangesBackoff
{
    /// <summary>The most snapshots in a row sent in full without asking.</summary>
    public const int MaxBackoff = 16;

    // How many the last large list asked for, which the next large list doubles.
    private int backoff;

    /// <summary>Snapshots still to be sent in full without asking.</summary>
    public int Quiet { get; private set; }

    /// <summary>
    /// The listener's next such snapshot: its change list has <paramref name="changes"/> entries,
    /// <paramref name="removed"/> of them removals, and its result has <paramref name="size"/> documents. Says how it
    /// must arrive. The list is not looked at while the shim is backing off, as the shim does not ask for it then.
    /// </summary>
    public FrameDue Next(int changes, int removed, int size)
    {
        if (Quiet > 0)
        {
            Quiet--;
            return FrameDue.FullNotAsked;
        }

        bool tooLong = removed > Wire.MaxStructuralChanges;
        long carried = changes - removed;
        if (changes + carried > size || (tooLong && 4L * removed > size))
            backoff = backoff == 0 ? 1 : Math.Min(2 * backoff, MaxBackoff);
        else
            backoff = 0;
        Quiet = backoff;
        return tooLong ? FrameDue.FullTooLong : FrameDue.ChangesOnly;
    }
}
