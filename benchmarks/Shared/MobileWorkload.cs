using System.Diagnostics;
using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Benchmarks;

internal sealed partial class BenchmarkRunner
{
    private int workloadRegistrations;

    private async Task RunWorkload(string profile, ResultWriter writer)
    {
        writer.Note("workload", profile);
        writer.Note("nativeMemory", NativeMemoryMetric);
        var failures = new BacklogFailures();
        if (profile is "backlog" or "backlog-reverse")
            writer.Note("backlogVersion", "2");
        foreach (WorkloadPlan plan in WorkloadPlan.Cases(profile))
        {
            string Collection(string phase) => $"load-{options.LaunchId}-{phase}-{plan.Size}";
            string collection = Collection(plan.Phase);
            Report($"workload {plan.Phase} size={plan.Size}");
            bool blob = plan.Phase.StartsWith("blob-", StringComparison.Ordinal);
            if (blob || plan.Phase.StartsWith("text-", StringComparison.Ordinal))
                await Emulator.SeedPayloadAsync(collection, plan.Size, blob);
            else
                await BenchmarkPhases.SeedAsync(this, collection, plan.SeedSize);
            await SettleAsync(plan.Phase, plan.Size, "before-listen");
            await failures.RunAsync(plan, () => RunCase(plan, Collection(plan.Listened ?? plan.Phase), writer));
            if (profile is "repeat" or "repeat-fixed")
            {
                // Separate disposal from the runtime work triggered by a forced settle.
                Resource(writer, plan, "disposed", 0);
                await Task.Delay(TimeSpan.FromSeconds(30));
                Resource(writer, plan, "idle", 0);
            }
            await SettleAsync(plan.Phase, plan.Size, "after-remove");
            Resource(writer, plan, "settled", 0);
        }
        // The workload's listeners are registered as an app's are: which frames that gave them, and how many.
        writer.Note("queryFrames", workloadFrames.Describe("workload"));
        failures.ThrowIfFailed();
        writer.Note("workloadPassed", profile);
    }

    private void Resource(ResultWriter writer, WorkloadPlan plan, string point, int expected)
    {
        int active = workloadRegistrations;
        if (active != expected)
            throw new BenchmarkCheckException($"{point}: expected {expected} active workload registrations, found {active}.");
        // Counters span the whole process, including the REST writer and benchmark itself.
        long ms = (long)Stopwatch.GetElapsedTime(0).TotalMilliseconds;
        long heap = GC.GetTotalMemory(false);
        long allocated = GC.GetTotalAllocatedBytes();
        long native = NativeBytes();
        writer.Note("resource", FormattableString.Invariant(
            $"{plan.Phase},{plan.Size},{point},{ms},{active},{heap},{allocated},{native},{GC.CollectionCount(0)},{GC.CollectionCount(1)},{GC.CollectionCount(2)},{GC.GetTotalPauseDuration().TotalMilliseconds:F3},{LivePeers()}"));
    }

    private async Task RunCase(WorkloadPlan plan, string collection, ResultWriter writer)
    {
        Resource(writer, plan, "before", 0);
        var ticks = new DisplayIntervals();
        // Versions here count from this case's start: 1 is what the documents have when it begins, normally the seed.
        var starts = new long[plan.Writes + 2];
        var primary = new WorkloadListener(this, plan, starts, plan.Size, false);
        WorkloadListener? secondary = null;
        DisplayWatch? display = null;
        Exception? failure = null;
        try
        {
            primary.Registration = SubscribeLoad(collection, plan.IsPage, plan.Rate == 0, primary.Capture);
            await primary.Initial(1);
            if (plan.Rate == 0)
            {
                Resource(writer, plan, "active", 1);
                for (int cycle = 0; cycle < 5; cycle++)
                {
                    await SetNetwork(false).WaitAsync(TimeSpan.FromSeconds(60));
                    await primary.Metadata(true);
                    await SetNetwork(true).WaitAsync(TimeSpan.FromSeconds(60));
                    await primary.Metadata(false);
                }
                return;
            }

            Task<WorkloadListener> SubscribeSecondary(int version)
            {
                var listener = new WorkloadListener(this, plan, starts, 5, true);
                listener.Registration = SubscribeLoad(collection, limited: true, metadata: true, listener.Capture);
                return WorkloadCleanup.InitializeAsync(listener, () => listener.Initial(version));
            }

            if (plan.ReplaceSeconds > 0)
                secondary = await SubscribeSecondary(1);
            Resource(writer, plan, "active", secondary is null ? 1 : 2);
            display = await WatchDisplay(ticks);
            long[]? responses = plan.TrackWriter ? new long[plan.Writes] : null;
            long begin = Stopwatch.GetTimestamp();
            long next = begin;
            long period = Stopwatch.Frequency / plan.Rate;
            int replacements = 0;
            for (int version = 2; version <= plan.Writes + 1; version++)
            {
                Func<Task> update = PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), plan.PriorWrites + version);
                // Never wait for a callback to pace a write. REST commits remain serialized so
                // the final version cannot be overwritten by a late request. Never catch up in bursts.
                await DelayUntil(next);
                starts[version] = Stopwatch.GetTimestamp();
                next = starts[version] + period;
                await update();
                long acknowledged = plan.TrackWriter ? Stopwatch.GetTimestamp() : 0;
                if (responses is not null)
                    responses[version - 2] = acknowledged;
                primary.Drain();
                secondary?.Drain();
                int sent = version - 1;
                if (plan.TrackWriter && sent % 50 == 0)
                {
                    // The observed version is sampled after draining the queue. Conversion can race the response.
                    double seconds = Stopwatch.GetElapsedTime(begin, acknowledged).TotalSeconds;
                    writer.Note("writer", FormattableString.Invariant(
                        $"{plan.Phase},{plan.Size},{sent},{seconds:F6},{primary.Last}"));
                }
                if (secondary is not null && sent % (plan.Rate * plan.ReplaceSeconds) == 0 && sent < plan.Writes)
                {
                    await secondary.Converge(version);
                    secondary.Dispose();
                    secondary = await SubscribeSecondary(version);
                    replacements++;
                    Resource(writer, plan, "replace", 2);
                }
                if (sent % (plan.Rate * 10) == 0)
                    Resource(writer, plan, "sample", secondary is null ? 1 : 2);
            }
            await DelayUntil(next);
            try
            {
                await primary.Converge(plan.Writes + 1);
            }
            catch (ConvergenceTimeout) when (plan.TrackWriter)
            {
                writer.Note("deadline", FormattableString.Invariant(
                    $"{plan.Phase},{plan.Size},{primary.Last},{Stopwatch.GetElapsedTime(begin).TotalSeconds:F6}"));
                throw;
            }
            if (secondary is not null)
                await secondary.Converge(plan.Writes + 1);
            double elapsed = Stopwatch.GetElapsedTime(begin).TotalSeconds;
            if (plan.TrackWriter)
                writer.Note("converted", FormattableString.Invariant(
                    $"{plan.Phase},{plan.Size},{Stopwatch.GetElapsedTime(begin, primary.LastTimestamp).TotalSeconds:F6}"));
            // A timed-out UI post can still run later. Never schedule disposal twice.
            var completed = display;
            display = null;
            await completed.StopAsync();
            Resource(writer, plan, "end", secondary is null ? 1 : 2);
            if (responses is not null)
            {
                // Serialize after the measured interval, once per case. Version 2 is the first write.
                var durations = responses.Select((end, i) => Stopwatch.GetElapsedTime(starts[i + 2], end)
                    .TotalMilliseconds.ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
                writer.Note("restMs", FormattableString.Invariant($"{plan.Phase},{plan.Size},{string.Join(',', durations)}"));
            }
            writer.Note("delivery", FormattableString.Invariant(
                $"{plan.Phase},{plan.Size},{plan.Writes},{elapsed:F6},{primary.Last},{replacements},{ticks.Intervals},{ticks.Missed},{ticks.WorstMilliseconds:F3}"));
        }
        catch (Exception error)
        {
            failure = error;
            throw;
        }
        finally
        {
            await WorkloadCleanup.ReleaseAsync(failure, secondary, primary, () => display?.StopAsync() ?? Task.CompletedTask);
        }
    }

    private static async Task DelayUntil(long target)
    {
        while (Stopwatch.GetTimestamp() < target)
        {
            double ms = (target - Stopwatch.GetTimestamp()) * 1000.0 / Stopwatch.Frequency;
            await Task.Delay(Math.Max(1, (int)Math.Ceiling(ms)));
        }
    }

    private sealed class WorkloadListener(BenchmarkRunner owner, WorkloadPlan plan, long[] starts,
        int count, bool secondary) : IDisposable
    {
        private readonly Channel<(Sample Metric, int Version)> events = Channel.CreateBounded<(Sample, int)>(256);
        private IDisposable? registration;
        public IDisposable Registration
        {
            set
            {
                registration = value;
                owner.workloadRegistrations++;
            }
        }
        public int Last { get; private set; }
        public long LastTimestamp { get; private set; }

        public void Capture(Sample metric, object? latest)
        {
            try
            {
                if (metric.Error is { } error)
                    throw new BenchmarkCheckException(error);
                long version = latest switch
                {
                    FirestoreQuerySnapshot { Documents.Count: > 0 } snapshot => Version(snapshot) - plan.PriorWrites,
                    IReadOnlyList<PlainDocument> { Count: > 0 } docs => (long)docs[0].Fields["version"]! - plan.PriorWrites,
                    _ when metric.FromCache => 0,
                    _ => throw new BenchmarkCheckException("Missing workload document."),
                };
                if (!events.Writer.TryWrite((metric, checked((int)version))))
                    throw new BenchmarkCheckException("Workload measurement queue overflow.");
            }
            catch (Exception failure)
            {
                events.Writer.TryComplete(failure);
            }
        }

        // Every write is of the first document, so the others stay at the version they were seeded with. A changes-only
        // frame leaves them to the result .NET keeps, through all the updates of a run: hence the look at the ID and
        // version of each of them. ListenerResult, for the runs that aren't timed, compares their names too.
        private static long Version(FirestoreQuerySnapshot snapshot)
        {
            for (int index = 0; index < snapshot.Documents.Count; index++)
            {
                FirestoreDocument document = snapshot.Documents[index];
                if (document.Id != BenchmarkPlan.DocumentId(index) ||
                    (index > 0 && document.Fields["version"].AsInteger() != 1))
                    throw new BenchmarkCheckException(
                        $"Document {index} of a workload result is {document.Path} at version {document.Fields["version"]}.");
            }

            return snapshot.Documents[0].Fields["version"].AsInteger();
        }

        public async Task Initial(int version)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            while (true)
            {
                timeout.Token.ThrowIfCancellationRequested();
                var item = await events.Reader.ReadAsync(timeout.Token);
                // A replacement can immediately replay the right version from the cache.
                // Wait for the limited target's server confirmation before releasing writes.
                // The primary doesn't ask for metadata changes. If the SDK still has its documents from an earlier
                // case, that replay is all it gets until the first write: the server only confirms it.
                bool held = !secondary && plan.PriorWrites > 0 && item.Version == version && item.Metric.Documents == count;
                if (item.Metric.FromCache && !held)
                    continue;
                if (item.Version != version || item.Metric.Documents != count)
                    throw new BenchmarkCheckException($"Initial snapshot expected {count} documents at v{version}.");
                Last = version;
                owner.Record(plan.Phase, plan.Size, Last, secondary ? "attach" : "initial", item.Metric, null);
                return;
            }
        }

        public async Task Metadata(bool cache)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            var item = await events.Reader.ReadAsync(timeout.Token);
            if (item.Metric.FromCache != cache || item.Metric.Documents != count || item.Version != 1)
                throw new BenchmarkCheckException($"Expected unchanged {count}-document snapshot, cache={cache}.");
            owner.Record(plan.Phase, plan.Size, 1, cache ? "cache" : "confirm", item.Metric, null);
        }

        private void Record((Sample Metric, int Version) item)
        {
            int version = item.Version;
            if (item.Metric.Documents != count || item.Metric.FromCache || version <= Last ||
                version >= starts.Length || starts[version] == 0 || starts[version] > item.Metric.DoneTimestamp)
                throw new BenchmarkCheckException($"Invalid workload delivery v{version} after v{Last}.");
            Last = version;
            LastTimestamp = item.Metric.DoneTimestamp;
            owner.Record(plan.Phase, plan.Size, version, secondary ? "secondary" : "update", item.Metric,
                Stopwatch.GetElapsedTime(starts[version], item.Metric.DoneTimestamp).TotalMilliseconds);
        }

        public void Drain()
        {
            while (events.Reader.TryRead(out var item))
                Record(item);
            if (events.Reader.Completion.IsFaulted)
                events.Reader.Completion.GetAwaiter().GetResult();
        }

        public async Task Converge(int version)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            try
            {
                while (Last < version)
                {
                    timeout.Token.ThrowIfCancellationRequested();
                    Record(await events.Reader.ReadAsync(timeout.Token));
                }
            }
            catch (OperationCanceledException error) when (timeout.IsCancellationRequested)
            {
                throw new ConvergenceTimeout(
                    $"{plan.Phase} size={plan.Size} secondary={secondary}: expected v{version} within 60s, last v{Last}.", error);
            }
        }

        public void Dispose()
        {
            if (registration is null)
                return;
            registration.Dispose();
            registration = null;
            owner.workloadRegistrations--;
            Drain();
        }
    }
}
