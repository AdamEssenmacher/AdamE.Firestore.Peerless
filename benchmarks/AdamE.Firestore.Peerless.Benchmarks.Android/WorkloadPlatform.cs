using AdamE.Firestore.Peerless.Android;
using Android.Hardware.Display;
using Android.OS;
using Android.Views;
using Firebase.Firestore;
using Java.Interop;

namespace AdamE.Firestore.Peerless.Benchmarks;

internal sealed partial class BenchmarkRunner
{
    private const string NativeMemoryMetric = "Android native heap allocated bytes";
    private static long NativeBytes() => global::Android.OS.Debug.NativeHeapAllocatedSize;
    private static int LivePeers() => JniEnvironment.Runtime.GlobalReferenceCount;
    private Task SetNetwork(bool enabled) =>
        (enabled ? Listening.EnableNetwork() : Listening.DisableNetwork()).AsTask();

    private IDisposable SubscribeLoad(string collection, bool limited, bool metadata, Action<Sample, object?> receive)
    {
        checksItself = true;
        using var target = Listening.Collection(collection);
        using var subset = limited ? target.Limit(5) : null;
        Query query = subset ?? target;
        if (options.Mode == ListenMode.Peered)
        {
            var sampler = new PeeredSampler { WorkloadSink = receive };
            var registration = metadata ? query.AddSnapshotListener(MetadataChanges.Include!, sampler)
                                        : query.AddSnapshotListener(sampler);
            return new PeeredRegistration(registration, sampler);
        }
        // A workload is what an app gets: the frames the public overloads choose, which the run file then names.
        QueryFrames frames = PeerlessListener.ResolveQueryFrames();
        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        var direct = new PeerlessSampler
        {
            WorkloadSink = receive,
            TimeDispatch = options.Workload is "backlog" or "backlog-reverse",
            Frames = state,
        };
        IDisposable listener = PeerlessListener.Listen(query, direct.OnSnapshot, direct.OnError, Delivery, direct, metadata,
            direct.TimeDispatch, frames, state);
        return new NotedRegistration(listener,
            () => workloadFrames.Add(FramesName(frames), state, direct.FramesArrived, direct.SkippedCallbacks));
    }

    private async Task<DisplayWatch> WatchDisplay(DisplayIntervals ticks)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        return await DisplayStartup.StartAsync(PostUi, () =>
        {
            var displays = (DisplayManager)context.GetSystemService(global::Android.Content.Context.DisplayService)!;
            var rate = displays.GetDisplay(0)?.RefreshRate ?? 0;
            if (rate <= 0)
                throw new InvalidOperationException("Display refresh rate unavailable.");
            return new DisplayWatch(ticks, 1.0 / rate);
        }, static watch => watch.StopOnUi(), timeout.Token);
    }

    private static void PostUi(Action action)
    {
        using var handler = new Handler(Looper.MainLooper!);
        if (!handler.Post(action))
            throw new InvalidOperationException("Main looper unavailable.");
    }

    private static async Task OnUi(Action action)
    {
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        PostUi(() =>
        {
            try { action(); ready.TrySetResult(); }
            catch (Exception error) { ready.TrySetException(error); }
        });
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(60));
    }

    private sealed class DisplayWatch : Java.Lang.Object, Choreographer.IFrameCallback
    {
        private readonly Choreographer scheduler = Choreographer.Instance!;
        private readonly DisplayIntervals ticks;
        private readonly double period;

        public DisplayWatch(DisplayIntervals ticks, double period)
        {
            this.ticks = ticks;
            this.period = period;
            scheduler.PostFrameCallback(this);
        }

        public void DoFrame(long frameTimeNanos)
        {
            ticks.Tick(frameTimeNanos / 1e9, period);
            scheduler.PostFrameCallback(this);
        }

        public Task StopAsync() => OnUi(StopOnUi);

        public void StopOnUi()
        {
            scheduler.RemoveFrameCallback(this);
            Dispose();
        }
    }
}
