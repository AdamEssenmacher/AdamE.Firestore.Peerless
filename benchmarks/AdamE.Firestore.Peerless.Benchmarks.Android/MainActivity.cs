using Android.Util;

namespace AdamE.Firestore.Peerless.Benchmarks;

[Activity(Label = "Peerless Bench", MainLauncher = true, Exported = true)]
public sealed class MainActivity : Activity
{
    private static Task? run;
    private static volatile bool keepAwake;

    // The run outlives any one Activity (a rotation recreates it), so status goes to whichever view is current and the
    // runner holds the application context, not an Activity.
    private static TextView? statusView;
    private static volatile string lastStatus = "Starting…";

    private TextView? ownView;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var text = new TextView(this) { Text = lastStatus };
        text.SetPadding(48, 96, 48, 48);
        SetContentView(text);
        statusView = ownView = text;
        text.KeepScreenOn = keepAwake;

        StartRun(Intent);
    }

    // The script's launch can also arrive here: when Android has already started the app itself (SystemUI relaunched it
    // the moment the script force-stopped it, on a Pixel with Android 17), the launch goes to that activity as a new
    // intent instead of creating one.
    protected override void OnNewIntent(global::Android.Content.Intent? intent)
    {
        base.OnNewIntent(intent);
        Intent = intent;
        StartRun(intent);
    }

    // Only a launch from the run script starts a run: it always passes "mode". Any other start (SystemUI's relaunch, the
    // launcher) would otherwise take the process's one run with no extras, and so the defaults (the emulator's
    // 10.0.2.2), and the script's own launch would be ignored.
    private void StartRun(global::Android.Content.Intent? intent)
    {
        if (run is not null)
            return;
        if (intent?.HasExtra("mode") != true)
        {
            Status("Waiting for a launch from scripts/run-android-benchmark.sh.");
            return;
        }

        global::Android.Content.Context context = ApplicationContext ?? this;
        var policy = AndroidResultPolicy.From(intent.HasExtra);
        if (intent.HasExtra("workload") || intent.HasExtra("memoryStudy"))
            statusView!.KeepScreenOn = keepAwake = true;
        run = Task.Run(async () =>
        {
            try
            {
                BenchmarkOptions options;
                try
                {
                    options = BenchmarkOptions.From(intent);
                }
                catch (Exception exception)
                {
                    // Bad intent extras: record why, where the script looks, instead of leaving it to see a dead process.
                    if (!BenchmarkRunner.RecordStartupFailure(context, intent, exception, policy) && policy.FilePolling)
                        Environment.FailFast("Could not record invalid benchmark arguments.", exception);
                    Status($"Bad intent extras: {exception.Message}");
                    return;
                }

                await new BenchmarkRunner(context, options, Status, policy).RunAsync().ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                // Workload and listener launchers never poll logcat. Preserve partial results and let the launcher
                // detect process death if even opening or flushing the result files failed.
                if (policy.FilePolling)
                    Environment.FailFast("Could not write benchmark results.", exception);
                Log.Error(BenchmarkRunner.Tag, $"PEERLESS_DONE crashed: {exception}");
            }
            finally
            {
                if (keepAwake)
                {
                    keepAwake = false;
                    _ = MainThread.Post(ShowLastStatus);
                }
            }
        });
    }

    protected override void OnStop()
    {
        // An activity that another launch replaced stops after its successor has started: the app is still in front.
        if (!IsFinishing)
            ListenerLifecycle.SetBackground(true);
        base.OnStop();
    }

    protected override void OnStart()
    {
        base.OnStart();
        ListenerLifecycle.SetBackground(false);
    }

    protected override void OnDestroy()
    {
        if (ReferenceEquals(statusView, ownView))
            statusView = null;
        base.OnDestroy();
    }

    // One Handler and one Runnable for the whole run: a new pair per status line would add GREFs that wait for the GC,
    // and the GREF count the benchmark records is process-wide.
    private static readonly global::Android.OS.Handler MainThread = new(global::Android.OS.Looper.MainLooper!);
    private static readonly ShowStatus ShowLastStatus = new();

    private static void Status(string message)
    {
        lastStatus = message;
        _ = MainThread.Post(ShowLastStatus);
    }

    private sealed class ShowStatus : Java.Lang.Object, Java.Lang.IRunnable
    {
        public void Run()
        {
            if (statusView is { } view)
            {
                view.Text = lastStatus;
                view.KeepScreenOn = keepAwake;
            }
        }
    }
}
