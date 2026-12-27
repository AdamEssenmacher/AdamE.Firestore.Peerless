using AdamE.Firestore.Peerless.Benchmarks;

// The rule the benchmark apps check their changes-only frames against, held to its hand-worked vectors.
Console.WriteLine($"The restated rule for changes-only frames gave all {ChangesBackoffVectors.Run(Path.Combine(AppContext.BaseDirectory, "ChangesBackoff.vectors.txt"))} expected answers.");

// The pattern phases, run on a platform made of nothing: what they write is what the comparison scripts' tests read.
int patternFiles = await PatternRunFixtures.RunAsync(
    Path.Combine(AppContext.BaseDirectory, "PatternRuns"), Environment.GetEnvironmentVariable("PEERLESS_WRITE_PATTERN_RUNS"));
Console.WriteLine(Environment.GetEnvironmentVariable("PEERLESS_WRITE_PATTERN_RUNS") is { } written
    ? $"Wrote the pattern phases' {patternFiles} run files to {written}."
    : $"The pattern phases wrote their {patternFiles} committed run files again, byte for byte.");

// What the stress run and the lifecycle check hold every callback's result to.
(string Id, string Name, long Version)[] ResultAt(long version) =>
    [.. Enumerable.Range(0, ListenerResult.Documents).Select(index => (BenchmarkPlan.DocumentId(index), $"Item {index:D5}",
        Enumerable.Range(2, (int)version - 1).Select(write => (long)write)
            .LastOrDefault(write => ListenerResult.Index(write) == index, 1)))];
foreach (long version in new long[] { 1, 2, 7, 99, 100, 101, 250, 2001 })
{
    if (ListenerResult.Version(ResultAt(version)) != version)
        throw new InvalidOperationException($"A correct result was not taken for version {version}.");
}
var wrongResults = new (string Fault, Func<(string Id, string Name, long Version)[]> Result)[]
{
    ("a lost change", () => { var result = ResultAt(250); result[ListenerResult.Index(249)].Version = 149; return result; }),
    ("a change on the wrong document", () =>
    {
        var result = ResultAt(250);
        result[ListenerResult.Index(250)].Version = 150;
        result[3].Version = 250;
        return result;
    }),
    ("another document's fields", () => { var result = ResultAt(250); result[8].Name = result[9].Name; return result; }),
    ("two documents swapped", () => { var result = ResultAt(1); (result[4], result[5]) = (result[5], result[4]); return result; }),
    ("a missing document", () => ResultAt(250)[1..]),
    ("an empty result", () => []),
};
foreach ((string fault, Func<(string Id, string Name, long Version)[]> result) in wrongResults)
{
    try
    {
        ListenerResult.Version(result());
    }
    catch (InvalidDataException)
    {
        continue;
    }
    throw new InvalidOperationException($"Missed {fault}.");
}
Console.WriteLine($"Results with {string.Join(", ", wrongResults.Select(wrong => wrong.Fault))} were refused.");

// A serial callback queue keeps the coordinator test device-free. The mobile runners use the real SDKs.
static async Task<string[]> Exercise(int seed, bool broken = false, Exception? writeFailure = null)
{
    List<string> log = [];
    List<Subscription> listeners = [];
    int started = 0;
    long current = 1;
    object sync = new();
    IDisposable Listen(int _, Action<long> callback, Action<Exception> error)
    {
        var subscription = new Subscription(callback, broken);
        lock (sync) listeners.Add(subscription);
        return subscription;
    }

    Task Write(long version) => Task.Run(() =>
    {
        if (version == 2 && writeFailure is not null)
            throw writeFailure;
        Subscription[] all;
        lock (sync)
        {
            all = listeners.ToArray();
            current = version;
        }
        foreach (Subscription listener in all)
            listener.Deliver(version);
    });

    // As on a main queue, a listener's first result comes after the action that registered it.
    Task OnMain(Action action)
    {
        action();
        foreach (Subscription listener in listeners[started..])
            listener.Deliver(current);
        started = listeners.Count;
        return Task.CompletedTask;
    }

    var stress = new ListenerStress(OnMain, Listen, Write,
        _ => { GC.Collect(); return Task.CompletedTask; }, log.Add);
    await stress.Run(12, seed);
    if (!log.Last().StartsWith($"passed seed={seed} cycles=12 registered=24 disposed=24", StringComparison.Ordinal))
        throw new InvalidOperationException(log.Last());
    return log.Where(s => s.StartsWith("begin ", StringComparison.Ordinal)).Select(s => s.Split(" ticks=")[0]).ToArray();
}

// Seed 7501 starts Inside. An unsuccessful write cannot deliver a frame, so fail before the 30 s deadline.
var failure = new IOException("Injected commit failure.");
try
{
    await Exercise(7501, writeFailure: failure).WaitAsync(TimeSpan.FromSeconds(5));
    throw new InvalidOperationException("The failed write passed.");
}
catch (InvalidOperationException e) when (ReferenceEquals(e.InnerException, failure) && e.Message.Contains("timing=Inside"))
{
    Console.WriteLine("The original commit failure surfaced before the listener deadline.");
}

// Write completes only after Deliver returns. MidCallback waits inside Deliver for the disposal
// signal, so awaiting the write before starting disposal would time out and fail this replay.
string[] first = await Exercise(7501);
string[] repeat = await Exercise(7501);
string[] different = await Exercise(7502);
if (!first.SequenceEqual(repeat) ||
    first.Select(line => line.Split("timing=")[1]).SequenceEqual(different.Select(line => line.Split("timing=")[1])))
    throw new InvalidOperationException("The randomized schedule must be reproducible and seed-dependent.");
foreach (string timing in new[] { "BeforeFirst", "Inside", "MidCallback", "Concurrent" })
    if (first.Count(line => line.Contains($"timing={timing} ")) != 3)
        throw new InvalidOperationException($"Missing coverage of {timing}.");
try
{
    await Exercise(7501, broken: true);
    throw new InvalidOperationException("Post-disposal callback was missed.");
}
catch (InvalidOperationException e) when (e.InnerException?.Message.Contains("unexpected callback") == true)
{
    Console.WriteLine("Seed replay, disposal variants, handle balance and late callback detection passed.");
}

static async Task ExerciseLifecycle(bool broken, bool retainLast = false, string? fault = null)
{
    List<Subscription> listeners = [];
    Action<long>? retained = null;
    long version = 1;
    bool passed = false;
    IDisposable Attach(Action<long> frame, Action<Exception> error)
    {
        if (retainLast) retained = frame;
        var next = new Subscription(frame, broken);
        listeners.Add(next);
        next.Deliver(-1); // Initial empty cache before the first valid version.
        next.Deliver(version);
        return next;
    }
    void Write()
    {
        version++;
        foreach (Subscription listener in listeners)
            listener.Deliver(version);
    }
    void Record(string message)
    {
        if (message.StartsWith("away ", StringComparison.Ordinal))
        {
            ListenerLifecycle.SetBackground(true);
            Write();
            ListenerLifecycle.SetBackground(false);
        }
        if (message == "converged 2" && fault == "empty")
        {
            listeners[0].Deliver(-1);
            listeners[0].Deliver(2);
        }
        if (message == "converged 2" && fault == "stale-pair")
        {
            // A brief app switch while still visible must not preload the round-two waits.
            ListenerLifecycle.SetBackground(true);
            ListenerLifecycle.SetBackground(false);
        }
        if (message == "converged 6" && fault == "background")
            ListenerLifecycle.SetBackground(true);
        if (message is "converged 2" or "converged 4" or "converged 6")
            Write();
        if (message == "passed rounds=3 version=7 registrations=5 disposed=5")
            passed = true;
    }
    var run = new ListenerLifecycle(Attach, Record, () =>
    {
        GC.Collect();
        GC.KeepAlive(retained);
        return Task.CompletedTask;
    });
    await run.Run().WaitAsync(TimeSpan.FromSeconds(5));
    if (!passed || listeners.Count != 5)
        throw new InvalidOperationException("Lifecycle listeners were not balanced.");
}

await ExerciseLifecycle(false);
foreach ((string fault, string reason) in new[]
{
    ("empty", "Invalid lifecycle snapshot on listener 0 after version 2"),
    ("background", "Unexpected lifecycle transition in round 3"),
    ("stale-pair", "Unexpected lifecycle transition in round 1"),
})
{
    try
    {
        await ExerciseLifecycle(false, fault: fault);
        throw new InvalidOperationException($"Missed lifecycle fault: {fault}.");
    }
    catch (Exception error) when (error.ToString().Contains(reason))
    {
        Console.WriteLine($"Detected lifecycle fault: {fault}.");
    }
}
try
{
    await ExerciseLifecycle(false, retainLast: true);
    throw new InvalidOperationException("Missed retention of the final page callback.");
}
catch (InvalidOperationException error) when (error.Message.Contains("lifecycle callback targets remain rooted"))
{
    Console.WriteLine("Retention of the last page callback was detected.");
}
try
{
    await ExerciseLifecycle(true);
    throw new InvalidOperationException("Missed delivery to disposed page.");
}
catch (Exception error) when (error.ToString().Contains("Delivery to disposed listener 1."))
{
    Console.WriteLine("Lifecycle convergence, replacement and stale registration detection passed.");
}

sealed class Subscription(Action<long> callback, bool broken) : IDisposable
{
    private Action<long>? onFrame = callback;
    public void Deliver(long version)
    {
        lock (this) onFrame?.Invoke(version);
    }
    public void Dispose()
    {
        lock (this)
            if (!broken) onFrame = null;
    }
}
