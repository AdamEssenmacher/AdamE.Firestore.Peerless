using Android.Util;

[Activity(MainLauncher = true, Exported = true)]
public sealed class MainActivity : Activity
{
    private static Task? run;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var token = Intent?.GetStringExtra("run");
        if (token != null)
            run ??= Task.Run(async () => Log.Info("PeerlessConsumer", await Smoke.Run(token)));
    }
}
