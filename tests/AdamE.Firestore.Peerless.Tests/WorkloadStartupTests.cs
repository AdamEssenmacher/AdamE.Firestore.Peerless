using AdamE.Firestore.Peerless.Benchmarks;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class WorkloadStartupTests
{
    private sealed class Probe(Exception? disposeFailure = null) : IDisposable
    {
        public int Stops { get; private set; }
        public int Ticks { get; private set; }

        public void Tick()
        {
            if (Stops == 0)
                Ticks++;
        }

        public void Dispose()
        {
            Stops++;
            if (disposeFailure is not null)
                throw disposeFailure;
        }
    }

    [Fact]
    public async Task Failed_secondary_preserves_both_errors_in_the_run_file()
    {
        var first = new TimeoutException("waiting for server");
        var second = new InvalidOperationException("late cached event");
        var listener = new Probe(second);
        var error = await Assert.ThrowsAsync<AggregateException>(() =>
            WorkloadCleanup.InitializeAsync(listener, () => Task.FromException(first)));
        Assert.Equal(1, listener.Stops);
        Assert.Same(first, error.InnerExceptions[0]);
        Assert.Same(second, error.InnerExceptions[1]);
        var notes = new Dictionary<string, string>();
        RunFailure.Publish(error, notes.Add);
        string reason = notes["failure"];
        Assert.Contains(first.Message, reason);
        Assert.True(reason.IndexOf(first.Message, StringComparison.Ordinal) <
                    reason.IndexOf(second.Message, StringComparison.Ordinal));
        Assert.Equal("failed", notes["outcome"]);
    }

    [Fact]
    public async Task Failed_secondary_is_released_and_rethrows_original_error()
    {
        var first = new TimeoutException("waiting for server");
        var listener = new Probe();
        Assert.Same(first, await Assert.ThrowsAsync<TimeoutException>(() =>
            WorkloadCleanup.InitializeAsync(listener, () => Task.FromException(first))));
        Assert.Equal(1, listener.Stops);
    }

    [Fact]
    public async Task Successful_secondary_is_transferred_to_the_caller()
    {
        var listener = new Probe();
        bool initialized = false;
        var acquired = await WorkloadCleanup.InitializeAsync(listener, () =>
        {
            initialized = true;
            return Task.CompletedTask;
        });
        Assert.True(initialized);
        Assert.Same(listener, acquired);
        Assert.Equal(0, listener.Stops);
        acquired.Dispose();
        Assert.Equal(1, listener.Stops);
    }

    [Fact]
    public async Task Timed_out_display_start_does_not_register_when_queue_resumes()
    {
        using var deadline = new CancellationTokenSource();
        var ui = new Queue<Action>();
        int registrations = 0;
        var start = DisplayStartup.StartAsync(ui.Enqueue, () =>
        {
            registrations++;
            return new Probe();
        }, probe => probe.Dispose(), deadline.Token);
        deadline.Cancel();
        var timeout = await Assert.ThrowsAsync<TimeoutException>(() => start);
        ui.Dequeue()();
        Assert.Equal(0, registrations);
        Assert.Same(timeout, await Assert.ThrowsAsync<TimeoutException>(() => start));
    }

    [Fact]
    public async Task Timeout_during_creation_stops_probe_once_on_ui_before_another_tick()
    {
        using var deadline = new CancellationTokenSource();
        var ui = new Queue<Action>();
        var probe = new Probe();
        var start = DisplayStartup.StartAsync(ui.Enqueue, () =>
        {
            ui.Enqueue(probe.Tick);
            deadline.Cancel();
            return probe;
        }, watch => watch.Dispose(), deadline.Token);
        ui.Dequeue()();
        Assert.Equal(1, probe.Stops);
        ui.Dequeue()();
        Assert.Equal(0, probe.Ticks);
        await Assert.ThrowsAsync<TimeoutException>(() => start);
        Assert.Equal(1, probe.Stops);
    }

    [Fact]
    public async Task Successful_display_ownership_survives_deadline_until_normal_shutdown()
    {
        using var deadline = new CancellationTokenSource();
        var ui = new Queue<Action>();
        var start = DisplayStartup.StartAsync(ui.Enqueue, () => new Probe(), probe => probe.Dispose(), deadline.Token);
        ui.Dequeue()();
        deadline.Cancel();
        var probe = await start;
        probe.Tick();
        Assert.Equal(1, probe.Ticks);
        probe.Dispose();
        probe.Tick();
        Assert.Equal(1, probe.Ticks);
        Assert.Equal(1, probe.Stops);
    }
}
