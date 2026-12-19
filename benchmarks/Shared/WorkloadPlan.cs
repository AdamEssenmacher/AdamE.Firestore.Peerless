namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>Rates are target writes per second. Every case uses a new collection.</summary>
internal sealed record WorkloadPlan(string Phase, int Size, int Rate, int Seconds, int ReplaceSeconds = 0)
{
    public int Writes => checked(Rate * Seconds);

    public static IEnumerable<WorkloadPlan> Cases(string profile)
    {
        switch (profile)
        {
            case "smoke":
                yield return new("metadata", 10, 0, 0);
                yield return new("normal-5", 10, 5, 2);
                yield return new("text-1", 1, 1, 2);
                yield return new("blob-1", 10, 1, 2);
                yield return new("soak-5", 10, 5, 6, 2);
                break;
            case "matrix":
                foreach (int size in new[] { 10, 100, 500, 1000 })
                    yield return new("metadata", size, 0, 0);
                foreach (int rate in new[] { 1, 5, 10 })
                {
                    foreach (int size in new[] { 10, 100, 500, 1000 })
                        yield return new($"normal-{rate}", size, rate, 30);
                    yield return new($"text-{rate}", 1, rate, 30);
                    yield return new($"blob-{rate}", 10, rate, 30);
                }
                break;
            case "soak":
                yield return new("soak-5", 100, 5, 3600, 60);
                break;
            default:
                throw new ArgumentException($"Unknown workload profile '{profile}'.");
        }
    }
}

/// <summary>Count missing display scheduler intervals, not GPU-presented frames.</summary>
internal sealed class DisplayIntervals
{
    private double previous;
    private double period;
    public int Intervals { get; private set; }
    public long Missed { get; private set; }
    public double WorstMilliseconds { get; private set; }

    // Called and read only on the UI thread. Use the previous frame's expected period
    // so a refresh-rate change doesn't retroactively change the preceding interval.
    public void Tick(double seconds, double expectedPeriod)
    {
        if (previous > 0 && seconds > previous && period > 0)
        {
            double gap = seconds - previous;
            Intervals++;
            Missed += Math.Max(0L, (long)Math.Round(gap / period) - 1);
            WorstMilliseconds = Math.Max(WorstMilliseconds, gap * 1000);
        }
        previous = seconds;
        period = expectedPeriod;
    }
}

// An overloaded UI queue can time out during cleanup after a listener misses its deadline.
// Stop the sources of new UI work first, attempt every release and preserve the original failure.
internal static class WorkloadCleanup
{
    public static async Task ReleaseAsync(Exception? failure, IDisposable? secondary, IDisposable primary, Func<Task> stopDisplay)
    {
        List<Exception>? cleanup = null;
        try { secondary?.Dispose(); }
        catch (Exception error) { (cleanup ??= []).Add(error); }
        try { primary.Dispose(); }
        catch (Exception error) { (cleanup ??= []).Add(error); }
        try { await stopDisplay(); }
        catch (Exception error) { (cleanup ??= []).Add(error); }

        if (cleanup is null)
            return;
        if (failure is not null)
            cleanup.Insert(0, failure);
        throw new AggregateException("Workload cleanup failed.", cleanup);
    }
}
