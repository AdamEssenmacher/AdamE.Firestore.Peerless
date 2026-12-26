namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// What the query listeners of one harness (a workload, the stress run, the lifecycle check) were sent, summed as
/// each is removed, for the run file's <c>queryFrames:</c> line. These harnesses listen as an app does, with the
/// frames the public overloads choose, so the line says which that was.
/// </summary>
internal sealed class FrameTotals
{
    private readonly object sync = new();
    private readonly SortedSet<string> modes = new(StringComparer.Ordinal);
    private int listeners;
    private long full;
    private long changes;
    private long notRaised;
    private long skipped;
    private bool counted = true;

    /// <summary>
    /// One listener, removed. <paramref name="frames"/> is one of <see cref="PatternFrames"/> (or
    /// <c>changes-always</c>). <paramref name="state"/> is the state its changes-only frames were applied to, null
    /// for full frames. <paramref name="arrived"/> and <paramref name="skippedCallbacks"/> are what an observer
    /// counted: without one, a full-frame listener's frames are not counted, and each frame a changes listener's app
    /// was not shown is taken for one skipped callback, which is what it is.
    /// </summary>
    public void Add(string frames, QueryFrameState? state, long? arrived = null, long? skippedCallbacks = null)
    {
        lock (sync)
        {
            modes.Add(frames);
            listeners++;
            if (state is not null)
            {
                full += state.FullFrames;
                changes += state.ChangesFrames - state.NotRaisedFrames;
                notRaised += state.NotRaisedFrames;
                skipped += skippedCallbacks ?? state.NotRaisedFrames;
            }
            else if (arrived is { } all)
            {
                full += all;
                skipped += skippedCallbacks ?? 0;
            }
            else
            {
                counted = false;
            }
        }
    }

    /// <summary>The run file's line for the harness named <paramref name="label"/>.</summary>
    public string Describe(string label)
    {
        lock (sync)
        {
            if (listeners == 0)
                return $"{label}: {PatternFrames.Binding}";
            string frames = string.Join('+', modes);
            return counted
                ? $"{PatternFrames.Line(label, frames, full, changes, notRaised, skipped)}; {listeners} listeners"
                : $"{label}: {frames}; frames not counted; {listeners} listeners";
        }
    }
}

/// <summary>
/// Removes a listener as its own registration does, then says so once: to a <see cref="FrameTotals"/>, or to the run
/// file. Every call reaches the registration, so disposing it twice, or from two threads, or from inside its callback,
/// does what the registration does.
/// </summary>
internal sealed class NotedRegistration(IDisposable registration, Action removed) : IDisposable
{
    private Action? removed = removed;

    public void Dispose()
    {
        try
        {
            registration.Dispose();
        }
        finally
        {
            Interlocked.Exchange(ref removed, null)?.Invoke();
        }
    }
}
