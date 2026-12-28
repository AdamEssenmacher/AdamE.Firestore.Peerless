namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>Rates are target writes per second. Every case seeds a new collection and listens to it, except that the
/// "repeat-fixed" cases all listen to the first one's: <paramref name="Listened"/> is the phase whose collection a case
/// listens to, when it isn't its own, and <paramref name="PriorWrites"/> how many writes that collection already had.</summary>
internal sealed record WorkloadPlan(string Phase, int Size, int Rate, int Seconds, int ReplaceSeconds = 0, bool TrackWriter = false,
    string? Listened = null, int PriorWrites = 0)
{
    public bool IsPage => Phase == "page-10";
    public int SeedSize => IsPage ? 1000 : Size;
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
            case "backlog":
            case "backlog-reverse":
                WorkloadPlan[] focused = [
                    new("page-10", 5, 10, 30, TrackWriter: true),
                    new("normal-10", 10, 10, 30, TrackWriter: true),
                    new("normal-10", 100, 10, 30, TrackWriter: true),
                    new("normal-10", 500, 10, 30, TrackWriter: true),
                    new("normal-10", 1000, 10, 30, TrackWriter: true),
                    new("normal-5", 1000, 5, 30, TrackWriter: true)
                ];
                if (profile == "backlog-reverse")
                    Array.Reverse(focused);
                foreach (var plan in focused)
                    yield return plan;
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
            case "repeat":
                for (int cycle = 1; cycle <= 6; cycle++)
                    yield return new($"repeat-{cycle}", 100, 5, 600, 60);
                break;
            case "repeat-fixed":
                // The same cycles over one set of documents, whose versions continue from cycle to cycle. Each cycle still
                // seeds a collection, so that which documents are listened to is all that differs from "repeat".
                for (int cycle = 1; cycle <= 6; cycle++)
                    yield return new($"repeat-fixed-{cycle}", 100, 5, 600, 60, Listened: "repeat-fixed-1", PriorWrites: 3000 * (cycle - 1));
                break;
            case "soak":
                yield return new("soak-5", 100, 5, 3600, 60);
                break;
            default:
                throw new ArgumentException($"Unknown workload profile '{profile}'.");
        }
    }
}

// Only the final backlog convergence deadline is recoverable. Cleanup, initialization
// and SDK failures must still interrupt the sweep. The run as a whole still fails.
internal sealed class ConvergenceTimeout(string message, Exception cause) : TimeoutException(message, cause);

internal sealed class BacklogFailures
{
    private readonly List<ConvergenceTimeout> failures = [];

    public async Task RunAsync(WorkloadPlan plan, Func<Task> run)
    {
        try { await run(); }
        catch (ConvergenceTimeout error) when (plan.TrackWriter) { failures.Add(error); }
    }

    public void ThrowIfFailed()
    {
        if (failures.Count > 0)
            throw new AggregateException("Backlog convergence failed.", failures);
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
    // The caller owns the subscription only after the initial server snapshot arrives.
    public static async Task<T> InitializeAsync<T>(T listener, Func<Task> initialize) where T : IDisposable
    {
        try
        {
            await initialize();
            return listener;
        }
        catch (Exception failure)
        {
            try { listener.Dispose(); }
            catch (Exception cleanup)
            {
                throw new AggregateException("Listener initialization and cleanup failed.", failure, cleanup);
            }
            throw;
        }
    }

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

// The UI callback and timeout compete for ownership through the same completion source.
// A probe that loses the handoff is stopped immediately on the UI thread.
internal static class DisplayStartup
{
    public static async Task<T> StartAsync<T>(Action<Action> post, Func<T> create, Action<T> stop,
        CancellationToken deadline)
    {
        var ready = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var registration = deadline.Register(() =>
            ready.TrySetException(new TimeoutException("Timed out starting the workload display probe.")));
        post(() =>
        {
            if (ready.Task.IsCompleted)
                return;

            try
            {
                T watch = create();
                if (!ready.TrySetResult(watch))
                    stop(watch);
            }
            catch (Exception error)
            {
                if (!ready.TrySetException(error))
                    Console.Error.WriteLine($"Late display probe error: {error}");
            }
        });
        return await ready.Task;
    }
}
