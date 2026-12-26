using AdamE.Firestore.Peerless.Android;

namespace AdamE.Firestore.Peerless.Tests.Android;

/// <summary>
/// Starts the tests on the thread pool, so the main looper stays free for the work they wait on, then finishes.
/// scripts/test-android-managed.sh launches it with <c>--es run &lt;token&gt;</c>. <c>--es frames changes</c> makes the
/// public query overloads ask for a changes-only frame wherever one is safe (<see cref="QueryFrames.ChangesAlways"/>),
/// so the compatibility cases run over them. Without it, or with <c>full</c>, nothing is overridden and every
/// listener is what an app gets: changes-only frames with the back-off, unless the
/// <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch is set. The value <c>full</c> does not set that switch.
/// </summary>
[Activity(Label = "Peerless Tests", MainLauncher = true, Exported = true)]
public sealed class MainActivity : Activity
{
    // One run per process: a recreated Activity (a rotation) must not start the tests again.
    private static Task? run;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(new TextView(this) { Text = "Running managed tests…" });
        if (run is not null)
            return;

        string token = Intent?.GetStringExtra("run") ?? "none";
        bool compatibility = Intent?.GetBooleanExtra("compat", false) == true;
        string fixture = Intent?.GetStringExtra("fixture") ?? "";
        bool restart = Intent?.GetBooleanExtra("restart", false) == true;
        string frames = Intent?.GetStringExtra("frames") ?? "full";
        run = Task.Run(async () =>
        {
            try
            {
                IReadOnlyList<TestCase> tests;
                if (frames is not ("full" or "changes"))
                {
                    // Run as a failing test, so the script reads the reason under this run's token instead of waiting
                    // out its timeout.
                    tests = [new("frames", () => throw new TestFailure($"Unknown frames extra '{frames}': full or changes."))];
                }
                else
                {
                    bool changes = frames == "changes";
                    // Before any test listens: the public query overloads read it each time they register.
                    if (changes)
                        PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
                    tests = compatibility ? MetadataTests.Cases(fixture, restart, changes) : ReceiverTests.All;
                }

                await TestRunner.RunAsync(tests, token).ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                // The runner catches each test's failure; this is the runner itself breaking. Still log the line the
                // script waits for, so it fails at once instead of timing out.
                TestRunner.Write($"FAIL runner: {exception.ToString().ReplaceLineEndings(" | ")}");
                TestRunner.Write("MANAGED_TESTS passed=0 failed=1");
            }

            RunOnUiThread(Finish);
        });
    }
}
