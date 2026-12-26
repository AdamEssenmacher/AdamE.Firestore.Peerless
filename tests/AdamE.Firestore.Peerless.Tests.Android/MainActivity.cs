using AdamE.Firestore.Peerless.Android;

namespace AdamE.Firestore.Peerless.Tests.Android;

/// <summary>
/// Starts the tests on the thread pool, so the main looper stays free for the work they wait on, then finishes.
/// scripts/test-android-managed.sh launches it with <c>--es run &lt;token&gt;</c> and <c>--es frames &lt;pass&gt;</c>,
/// which says what the public query overloads are to ask the shim for (see <see cref="FramesPass"/>):
/// <c>default</c> sets nothing, so every listener is what an app gets; <c>full</c> sets the
/// <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch; <c>changes-always</c> sets the test override to
/// <see cref="QueryFrames.ChangesAlways"/>. Without the extra it is <c>default</c>.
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
        string frames = Intent?.GetStringExtra("frames") ?? "default";
        run = Task.Run(async () =>
        {
            try
            {
                IReadOnlyList<TestCase> tests;
                if (FramesPasses.Parse(frames) is not { } pass)
                {
                    // Run as a failing test, so the script reads the reason under this run's token instead of waiting
                    // out its timeout.
                    tests = [new("frames", () => throw new TestFailure(
                        $"Unknown frames extra '{frames}': default, full or changes-always."))];
                }
                else
                {
                    // Before any test listens. The receiver tests ask for each kind of frames themselves, so the
                    // script launches them with nothing set.
                    pass.Apply();
                    tests = compatibility ? MetadataTests.Cases(fixture, restart, pass) : ReceiverTests.All;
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
