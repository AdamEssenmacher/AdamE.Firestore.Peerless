using System.Collections.Concurrent;
using System.Diagnostics;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>Runs against the SDKs in the benchmark apps. The host tests substitute a serial callback queue.</summary>
internal sealed class ListenerStress(
    Func<Action, Task> onMain,
    Func<int, Action<long>, Action<Exception>, IDisposable> listen,
    Func<long, Task> write,
    Func<string, Task> settle,
    Action<string> record)
{
    private enum Timing { BeforeFirst, Inside, MidCallback, Concurrent }
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(30);
    private readonly Func<int, Action<long>, Action<Exception>, IDisposable> register = listen;
    private readonly ConcurrentQueue<string> violations = new();
    private readonly List<WeakReference> probes = [];
    private int registered;
    private int disposed;
    private int callbacks;
    private int errors;

    public async Task Run(int cycles, int seed)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(cycles, 4);
        var random = new Random(seed);
        Timing[] order = Enum.GetValues<Timing>();
        record($"start seed={seed} cycles={cycles} deadlineSeconds={Deadline.TotalSeconds}");
        await Settle("before").ConfigureAwait(false);
        for (int index = 0; index < cycles; index++)
        {
            if (index % order.Length == 0)
                random.Shuffle(order);
            Timing timing = order[index % order.Length];
            bool collect = index == 0 || random.Next(16) == 0;
            string step = $"seed={seed} cycle={index + 1} timing={timing} gc={collect}";
            record($"begin {step} ticks={Stopwatch.GetTimestamp()}");
            try
            {
                // Bound the entire round, including a synchronous SDK registration or Dispose that never returns.
                await Task.Run(() => Round(index, timing, collect)).WaitAsync(Deadline).ConfigureAwait(false);
                if ((index + 1) % 100 == 0 || index + 1 == cycles)
                    await Settle($"after-{index + 1}").ConfigureAwait(false);
                Check();
            }
            catch (Exception e)
            {
                throw new InvalidOperationException($"Listener stress failed {step} {Counts()}", e);
            }
        }
        record($"passed seed={seed} cycles={cycles} {Counts()}");
    }

    private string Counts() => $"registered={registered} disposed={disposed} callbacks={callbacks} errors={errors}";

    private void Check()
    {
        if (violations.TryPeek(out string? violation))
            throw new InvalidOperationException(violation);
        if (registered != disposed)
            throw new InvalidOperationException($"Unbalanced listener handles: {Counts()}");
    }

    private async Task Settle(string point)
    {
        await Task.Run(() => settle(point)).WaitAsync(Deadline).ConfigureAwait(false);
        int alive = probes.Count(probe => probe.IsAlive);
        record($"settled {point} {Counts()} liveCallbackTargets={alive}");
        // A runtime may still hold the last round in a worker stack. No older callbacks may accumulate.
        if (probes.Take(Math.Max(0, probes.Count - 2)).Any(probe => probe.IsAlive))
            throw new InvalidOperationException("Older listener callbacks remain rooted after settling.");
    }

    private async Task Round(int index, Timing timing, bool collect)
    {
        // Each round has a unique target. Only a write issued in this round can release the waits.
        long target = index * 2L + 2;
        var subject = new Probe(this, 2 * index, target, timing);
        var witness = new Probe(this, 2 * index + 1, target + 1, null);
        probes.Add(new WeakReference(subject));
        probes.Add(new WeakReference(witness));
        try
        {
            await onMain(() =>
            {
                witness.Start();
                subject.Start();
                // Default Firestore callbacks use this same queue. Nothing can run before this action returns.
                if (timing == Timing.BeforeFirst)
                    subject.Stop();
            }).WaitAsync(Deadline).ConfigureAwait(false);

            // A listener's first result often holds this write already, and the subject then stops in or after a full
            // frame. In every other group of four cycles, from the first, the listeners have their first results
            // before the write, so it reaches them as an update: a changes-only frame, unless the app asked for full ones.
            if (index / Enum.GetValues<Timing>().Length % 2 == 0)
            {
                await witness.First.Task.WaitAsync(Deadline).ConfigureAwait(false);
                if (timing != Timing.BeforeFirst)
                    await subject.First.Task.WaitAsync(Deadline).ConfigureAwait(false);
            }

            Task update = write(target);
            if (collect)
                GC.Collect();
            if (timing != Timing.BeforeFirst)
            {
                // A failed commit may never produce a frame. Conversely MidCallback must start disposal
                // while the write can still be waiting for the callback to return.
                Task first = await Task.WhenAny(update, subject.Reached.Task).ConfigureAwait(false);
                await first.ConfigureAwait(false);
                await subject.Reached.Task.WaitAsync(Deadline).ConfigureAwait(false);
                if (timing == Timing.MidCallback)
                    await Task.Run(subject.Stop).ConfigureAwait(false);
                if (timing == Timing.Concurrent)
                {
                    // Release independent callers together against the same handle.
                    using var barrier = new Barrier(2);
                    void StopTogether()
                    {
                        if (!barrier.SignalAndWait(TimeSpan.FromSeconds(5)))
                            throw new TimeoutException("Concurrent disposers failed to rendezvous.");
                        subject.Stop();
                    }
                    await Task.WhenAll(Task.Run(StopTogether), Task.Run(StopTogether)).ConfigureAwait(false);
                }
            }
            await update.ConfigureAwait(false);
            // A second write after disposal must still reach the overlapping listener, and only that listener.
            await write(target + 1).ConfigureAwait(false);
            await witness.Reached.Task.WaitAsync(Deadline).ConfigureAwait(false);
        }
        finally
        {
            try { subject.Stop(); }
            finally { witness.Stop(); }
        }
    }

    private sealed class Probe(ListenerStress owner, int id, long expected, Timing? timing)
    {
        private IDisposable? handle;
        private int active;
        private int stopped;
        private int terminal;
        private readonly TaskCompletionSource disposing = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource First { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Reached { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Start()
        {
            handle = owner.register(id, Frame, Error);
            Interlocked.Increment(ref owner.registered);
        }

        private void Frame(long version)
        {
            Interlocked.Increment(ref owner.callbacks);
            if (Interlocked.Increment(ref active) != 1 || Volatile.Read(ref stopped) != 0 ||
                Volatile.Read(ref terminal) != 0 || timing == Timing.BeforeFirst)
                owner.violations.Enqueue($"listener={id} unexpected callback version={version}");
            try
            {
                if (version > 0) // -1 is an empty result from the cache
                    First.TrySetResult();
                if (version != expected)
                    return;
                if (timing == Timing.Inside)
                    Stop(self: true);
                Reached.TrySetResult();
                if (timing == Timing.MidCallback)
                {
                    if (!disposing.Task.Wait(TimeSpan.FromSeconds(5)))
                        owner.violations.Enqueue($"listener={id} missed mid-callback disposal");
                    Thread.Sleep(10); // keep the callback active while the worker calls Dispose
                }
            }
            finally { Interlocked.Decrement(ref active); }
        }

        private void Error(Exception error)
        {
            Interlocked.Increment(ref owner.errors);
            int count = Interlocked.Increment(ref terminal);
            owner.violations.Enqueue($"listener={id} terminal={count} {error.GetType().Name}: {error.Message}");
            First.TrySetException(error);
            Reached.TrySetException(error);
        }

        public void Stop() => Stop(self: false);

        private void Stop(bool self)
        {
            if (handle is null) return;
            disposing.TrySetResult();
            handle.Dispose();
            if (Interlocked.Exchange(ref stopped, 1) == 0)
                Interlocked.Increment(ref owner.disposed);
            if (!self && Volatile.Read(ref active) != 0)
                owner.violations.Enqueue($"listener={id} disposal returned during a callback");
        }
    }
}
