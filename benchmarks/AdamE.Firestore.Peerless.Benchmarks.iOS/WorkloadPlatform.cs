using System.Runtime.InteropServices;
using AdamE.Firestore.Peerless.iOS;
using CoreAnimation;
using Firebase.CloudFirestore;

namespace AdamE.Firestore.Peerless.Benchmarks;

internal sealed partial class BenchmarkRunner
{
    private const string NativeMemoryMetric = "Darwin malloc size_in_use bytes";

    [StructLayout(LayoutKind.Sequential)]
    private struct MallocStatistics
    {
        public uint Blocks;
        public nuint InUse;
        public nuint MaxInUse;
        public nuint Allocated;
    }

    [DllImport("/usr/lib/libSystem.dylib", EntryPoint = "malloc_zone_statistics")]
    private static extern void Statistics(nint zone, out MallocStatistics stats);

    private static long NativeBytes()
    {
        Statistics(0, out var stats); // null zone combines all malloc zones
        return checked((long)stats.InUse);
    }

    private static int LivePeers() => PeerCensus.Count;
    private Task SetNetwork(bool enabled) =>
        enabled ? Listening.EnableNetworkAsync() : Listening.DisableNetworkAsync();

    private IDisposable SubscribeLoad(string collection, bool limited, bool metadata, Action<Sample, object?> receive)
    {
        checksItself = true;
        using var target = Listening.GetCollection(collection);
        using var subset = limited ? target.LimitedTo(5) : null;
        Query query = subset ?? target;
        if (options.Mode == ListenMode.Peered)
        {
            var sampler = new PeeredSampler { WorkloadSink = receive };
            return new Registration(query.AddSnapshotListener(metadata, sampler.OnQuery));
        }
        // A workload is what an app gets: the frames the public overloads choose, which the run file then names.
        QueryFrames frames = PeerlessListener.ResolveQueryFrames(query);
        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        var direct = new PeerlessSampler { WorkloadSink = receive, Frames = state };
        IDisposable listener = PeerlessListener.Listen(query, direct.OnSnapshot, direct.OnError, direct, metadata, frames, state);
        return new NotedRegistration(listener,
            () => workloadFrames.Add(FramesName(frames), state, direct.FramesArrived, direct.SkippedCallbacks));
    }

    private static async Task<DisplayWatch> WatchDisplay(DisplayIntervals ticks)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        return await DisplayStartup.StartAsync(
            action => CoreFoundation.DispatchQueue.MainQueue.DispatchAsync(action),
            () => new DisplayWatch(ticks), static watch => watch.StopOnUi(), timeout.Token);
    }

    private sealed class DisplayWatch
    {
        private readonly CADisplayLink link;
        private readonly DisplayIntervals ticks;
        public DisplayWatch(DisplayIntervals ticks)
        {
            this.ticks = ticks;
            link = CADisplayLink.Create(Tick);
            link.AddToRunLoop(NSRunLoop.Main, NSRunLoopMode.Common);
        }

        private void Tick() => ticks.Tick(link.Timestamp, link.TargetTimestamp - link.Timestamp);
        public Task StopAsync() => Probes.OnMainQueueAsync(StopOnUi).WaitAsync(TimeSpan.FromSeconds(60));

        public void StopOnUi()
        {
            link.Invalidate();
            link.Dispose();
        }
    }
}
