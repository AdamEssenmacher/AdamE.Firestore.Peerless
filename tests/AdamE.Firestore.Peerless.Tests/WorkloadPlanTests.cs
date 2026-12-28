using AdamE.Firestore.Peerless.Benchmarks;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class WorkloadPlanTests
{
    private sealed class BrokenListener(string name) : IDisposable
    {
        public void Dispose() => throw new InvalidOperationException(name);
    }

    [Fact]
    public void Failure_reason_is_visible_when_the_launcher_observes_the_terminal_marker()
    {
        var notes = new List<string>();
        RunFailure.Publish(new InvalidOperationException("first\nsecond"), (key, value) =>
        {
            if (key == "outcome")
                Assert.Contains("first | second", Assert.Single(notes));
            notes.Add($"{key}: {value}");
        });
        Assert.Equal("outcome: failed", notes.Last());
    }

    [Fact]
    public async Task Cleanup_retains_convergence_failure_and_attempts_every_release()
    {
        var timeout = new TimeoutException("convergence");
        var failure = await Assert.ThrowsAsync<AggregateException>(() =>
            WorkloadCleanup.ReleaseAsync(timeout, new BrokenListener("secondary"), new BrokenListener("primary"),
                () => Task.FromException(new TimeoutException("main queue"))));
        Assert.Same(timeout, failure.InnerExceptions[0]);
        Assert.Equal(new[] { "convergence", "secondary", "primary", "main queue" },
            failure.InnerExceptions.Select(error => error.Message));
    }

    [Fact]
    public async Task Cleanup_errors_alone_still_fail_the_run()
    {
        var failure = await Assert.ThrowsAsync<AggregateException>(() =>
            WorkloadCleanup.ReleaseAsync(null, null, new BrokenListener("primary"), () => Task.CompletedTask));
        Assert.Equal("primary", Assert.Single(failure.InnerExceptions).Message);
    }

    [Fact]
    public void Repeat_uses_six_independent_equal_listener_cycles()
    {
        var plans = WorkloadPlan.Cases("repeat").ToArray();
        Assert.Equal(Enumerable.Range(1, 6).Select(i => $"repeat-{i}"), plans.Select(p => p.Phase));
        Assert.All(plans, p => Assert.Equal((100, 5, 600, 60), (p.Size, p.Rate, p.Seconds, p.ReplaceSeconds)));
        Assert.Equal(18000, plans.Sum(p => p.Writes));
        Assert.All(plans, p => Assert.Equal((null, 0), (p.Listened, p.PriorWrites)));
    }

    [Fact]
    public void Fixed_repeat_differs_only_in_listening_to_the_first_cycles_documents()
    {
        var fresh = WorkloadPlan.Cases("repeat").ToArray();
        var plans = WorkloadPlan.Cases("repeat-fixed").ToArray();
        Assert.Equal(Enumerable.Range(1, 6).Select(i => $"repeat-fixed-{i}"), plans.Select(p => p.Phase));
        Assert.All(plans, p => Assert.Equal(plans[0].Phase, p.Listened));
        // Each cycle starts at the version the one before it ended with.
        Assert.Equal(plans.Select((_, i) => plans.Take(i).Sum(p => p.Writes)), plans.Select(p => p.PriorWrites));
        Assert.Equal(fresh, plans.Zip(fresh, (p, f) => p with { Phase = f.Phase, Listened = null, PriorWrites = 0 }));
    }

    [Fact]
    public void Matrix_includes_each_size_rate_and_payload_once()
    {
        var plans = WorkloadPlan.Cases("matrix").ToDictionary(p => (p.Phase, p.Size));
        Assert.Equal(22, plans.Count);
        foreach (int size in new[] { 10, 100, 500, 1000 })
        {
            Assert.Equal(0, plans[("metadata", size)].Writes);
            foreach (int rate in new[] { 1, 5, 10 })
            {
                Assert.Equal(rate * 30, plans[($"normal-{rate}", size)].Writes);
                Assert.Equal(rate * 30, plans[($"text-{rate}", 1)].Writes);
                Assert.Equal(rate * 30, plans[($"blob-{rate}", 10)].Writes);
            }
        }
    }

    [Fact]
    public void Backlog_reverses_the_same_paced_cases_and_records_writer_progress()
    {
        var forward = WorkloadPlan.Cases("backlog").ToList();
        Assert.Equal(new[] { (5, 10), (10, 10), (100, 10), (500, 10), (1000, 10), (1000, 5) },
            forward.Select(p => (p.Size, p.Rate)));
        Assert.Equal(1000, forward[0].SeedSize);
        Assert.All(forward.Skip(1), p => Assert.Equal(p.Size, p.SeedSize));
        Assert.All(forward, p => Assert.True(p.TrackWriter && p.Seconds == 30 && p.ReplaceSeconds == 0));
        Assert.Equal(forward.AsEnumerable().Reverse(), WorkloadPlan.Cases("backlog-reverse"));
        Assert.All(WorkloadPlan.Cases("matrix"), p => Assert.False(p.TrackWriter));
    }

    [Fact]
    public async Task Backlog_keeps_running_but_preserves_final_convergence_failures()
    {
        var failures = new BacklogFailures();
        var plan = WorkloadPlan.Cases("backlog").First();
        var timeout = new ConvergenceTimeout("v2", new OperationCanceledException());
        int attempts = 0;
        await failures.RunAsync(plan, () => Task.FromException(timeout));
        await failures.RunAsync(plan, () => { attempts++; return Task.CompletedTask; });
        Assert.Equal(1, attempts);
        Assert.Same(timeout, Assert.Single(Assert.Throws<AggregateException>(failures.ThrowIfFailed).InnerExceptions));
        await Assert.ThrowsAsync<ConvergenceTimeout>(() => failures.RunAsync(
            plan with { TrackWriter = false }, () => Task.FromException(timeout)));
        await Assert.ThrowsAsync<TimeoutException>(() => failures.RunAsync(
            plan, () => Task.FromException(new TimeoutException("startup"))));
        await Assert.ThrowsAsync<AggregateException>(() => failures.RunAsync(
            plan, () => Task.FromException(new AggregateException(timeout, new Exception("cleanup")))));
    }

    [Fact]
    public void Soak_requires_an_hour_of_writes_and_regular_replacement()
    {
        var soak = Assert.Single(WorkloadPlan.Cases("soak"));
        Assert.Equal(3600, soak.Seconds);
        Assert.Equal(18000, soak.Writes);
        Assert.Equal(60, soak.ReplaceSeconds);
        Assert.Throws<ArgumentException>(() => WorkloadPlan.Cases("unknown").ToList());
    }

    [Fact]
    public void Gap_estimates_use_the_previous_refresh_interval()
    {
        var display = new DisplayIntervals();
        display.Tick(1, .016);
        display.Tick(1.016, .016);
        display.Tick(1.064, .008);
        display.Tick(1.080, .008);
        Assert.Equal(3, display.Intervals);
        Assert.Equal(3, display.Missed);
        Assert.Equal(48, display.WorstMilliseconds, 3);
    }
}
