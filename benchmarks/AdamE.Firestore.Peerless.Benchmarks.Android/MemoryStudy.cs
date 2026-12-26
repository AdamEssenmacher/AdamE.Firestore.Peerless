using System.Diagnostics;

namespace AdamE.Firestore.Peerless.Benchmarks;

internal sealed partial class BenchmarkRunner
{
    // Reuse the soak's writer, display probe, subscriptions, delivery checks and process
    // counters. The deferred variant leaves GC to the runtime throughout the active phase.
    private async Task RunMemoryStudy(string profile, ResultWriter writer)
    {
        (int blocks, int seconds) = profile switch
        {
            "smoke" => (2, 2),
            "trace" => (4, 30),
            "short-reverse" or "short-deferred" => (4, 30),
            "hour" or "hour-reverse" or "hour-deferred" => (20, 60),
            "extended" => (60, 60),
            _ => throw new ArgumentException("Unknown Android memory study."),
        };
        writer.Note("memoryStudy", profile);
        writer.Note("nativeMemory", NativeMemoryMetric);
        if (profile == "trace")
            await Task.Delay(15000); // Allow the operator to attach a PID-scoped profiler before the first baseline.
        bool deferred = profile.EndsWith("-deferred", StringComparison.Ordinal);
        bool reversed = deferred || profile.EndsWith("-reverse", StringComparison.Ordinal);
        string[] phases = reversed ? ["replace", "fixed", "writer"] : ["writer", "fixed", "replace"];
        foreach (string phase in phases)
        {
            var plan = new WorkloadPlan(phase, 100, 5, blocks * seconds,
                phase == "replace" ? (profile == "smoke" ? 2 : 60) : 0);
            string collection = $"memory-{options.LaunchId}-{phase}";
            Report($"Memory study: {phase}");
            await BenchmarkPhases.SeedAsync(this, collection, plan.Size);
            await MemorySettle(plan, "before", 0, writer);
            await MemoryBlocks(plan, collection, blocks, writer, deferred);
            if (reversed)
            {
                // Sample disposal before a forced settle can resize the GC bridge tables.
                Resource(writer, plan, "idle-0", 0);
                for (int i = 1; i <= 3; i++)
                {
                    await Task.Delay(10000);
                    Resource(writer, plan, $"idle-{i}", 0);
                }
            }
            for (int i = 1; i <= 3; i++)
            {
                await Task.Delay(1000);
                await MemorySettle(plan, $"removed-{i}", 0, writer);
            }
        }
        // The study's listeners are registered as an app's are: which frames that gave them, and how many.
        writer.Note("queryFrames", workloadFrames.Describe("memoryStudy"));
        writer.Note("memoryPassed", profile);
    }

    private async Task MemorySettle(WorkloadPlan plan, string point, int expected, ResultWriter writer)
    {
        // Avoid ART table dumps. Capture the boot clock for optional Perfetto correlation.
        (int global, int weak, int peers) = await Probes.SettleAsync();
        lastSettledGlobal = global;
        writer.Settled(plan.Phase, plan.Size, point, global, weak, peers);
        Resource(writer, plan, point, expected);
        writer.Note("bootNs", FormattableString.Invariant(
            $"{plan.Phase},{point},{(global::Android.OS.SystemClock.ElapsedRealtimeNanos())}"));
    }

    private async Task MemoryBlocks(WorkloadPlan plan, string collection, int blocks, ResultWriter writer, bool deferred)
    {
        bool listen = plan.Phase != "writer";
        int active = listen ? 2 : 0;
        int perBlock = plan.Writes / blocks;
        var starts = new long[plan.Writes + 2];
        var primary = new WorkloadListener(this, plan, starts, plan.Size, false);
        WorkloadListener? secondary = null;
        var ticks = new DisplayIntervals();
        DisplayWatch? display = null;
        Exception? failure = null;

        Task<WorkloadListener> Attach(int version)
        {
            var target = new WorkloadListener(this, plan, starts, 5, true);
            target.Registration = SubscribeLoad(collection, true, true, target.Capture);
            return WorkloadCleanup.InitializeAsync(target, () => target.Initial(version));
        }

        try
        {
            if (listen)
            {
                primary.Registration = SubscribeLoad(collection, false, false, primary.Capture);
                await primary.Initial(1);
                secondary = await Attach(1);
            }
            display = await WatchDisplay(ticks);
            long period = Stopwatch.Frequency / plan.Rate;
            int swaps = 0;
            for (int block = 1; block <= blocks; block++)
            {
                long begin = Stopwatch.GetTimestamp();
                long next = begin;
                int end = perBlock * block;
                for (int sent = end - perBlock + 1; sent <= end; sent++)
                {
                    int version = sent + 1;
                    var update = PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), version);
                    await DelayUntil(next);
                    starts[version] = Stopwatch.GetTimestamp();
                    next = starts[version] + period;
                    await update();
                    if (listen)
                    {
                        primary.Drain();
                        secondary!.Drain();
                        if (plan.ReplaceSeconds > 0 && sent % (plan.Rate * plan.ReplaceSeconds) == 0 && sent < plan.Writes)
                        {
                            await secondary.Converge(version);
                            secondary.Dispose();
                            secondary = await Attach(version);
                            swaps++;
                        }
                    }
                    if (sent % (10 * plan.Rate) == 0)
                        Resource(writer, plan, $"sample-{sent}", active);
                }
                await DelayUntil(next);
                if (listen)
                {
                    await primary.Converge(end + 1);
                    await secondary!.Converge(end + 1);
                }
                double elapsed = Stopwatch.GetElapsedTime(begin).TotalSeconds;
                writer.Note("block", FormattableString.Invariant(
                    $"{plan.Phase},{block},{end},{elapsed:F6},{primary.Last},{secondary?.Last ?? 0},{swaps}"));
                if (deferred)
                    Resource(writer, plan, $"block-{block}", active);
                else
                    await MemorySettle(plan, $"block-{block}", active, writer);
            }
            var completed = display;
            display = null;
            await completed.StopAsync();
            writer.Note("frames", FormattableString.Invariant($"{plan.Phase},{ticks.Intervals},{ticks.Missed}"));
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
}
