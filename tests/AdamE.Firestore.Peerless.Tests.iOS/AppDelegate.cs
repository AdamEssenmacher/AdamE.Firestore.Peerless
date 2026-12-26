using AdamE.Firestore.Peerless.iOS;

namespace AdamE.Firestore.Peerless.Tests.iOS;

/// <summary>
/// Starts the tests once the app has launched, on the thread pool, so the main queue stays free for the work they wait
/// on, then ends the process with the result. scripts/test-ios-managed.sh launches it with its choices in the
/// environment. <c>PEERLESS_FRAMES=changes</c> makes the public query overloads ask for a changes-only frame wherever
/// one is safe (<see cref="QueryFrames.ChangesAlways"/>), so the compatibility cases run over them. Without it, or with
/// <c>full</c>, nothing is overridden and every listener is what an app gets: changes-only frames with the back-off on
/// an instance whose callback queue is the main queue, unless the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch
/// is set. The value <c>full</c> does not set that switch.
/// </summary>
/// <remarks>
/// The app adopts the scene life cycle (Info.plist's scene manifest, <see cref="SceneDelegate"/>): built with the iOS 27
/// SDK, an app that doesn't fails to launch. The tests still start here rather than when a scene connects: on the iOS
/// 27.1 simulator this Mono build's scene connected with no configuration or delegate (the NativeAOT benchmark app's
/// does get its delegate), while <c>FinishedLaunching</c> runs on every runtime.
/// </remarks>
[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        Console.WriteLine($"PEERLESS_IDIOM {UIDevice.CurrentDevice.UserInterfaceIdiom}");
        _ = Task.Run(async () =>
        {
            int failed;
            try
            {
                string frames = Environment.GetEnvironmentVariable("PEERLESS_FRAMES") is { Length: > 0 } chosen ? chosen : "full";
                IReadOnlyList<TestCase> tests;
                if (frames is not ("full" or "changes"))
                {
                    // Run as a failing test, so the script reads the reason instead of waiting out its timeout.
                    tests = [new("frames", () => throw new TestFailure($"Unknown PEERLESS_FRAMES '{frames}': full or changes."))];
                }
                else
                {
                    bool changes = frames == "changes";
                    // Before any test listens: the public query overloads read it each time they register.
                    if (changes)
                        PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
                    tests = Environment.GetEnvironmentVariable("PEERLESS_COMPAT") == "1"
                        ? MetadataTests.Cases(Environment.GetEnvironmentVariable("PEERLESS_FIXTURE") ?? "",
                            Environment.GetEnvironmentVariable("PEERLESS_RESTART") == "1", changes)
                        : ReceiverTests.All;
                }

                failed = await TestRunner.RunAsync(tests).ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                // The runner catches each test's failure; this is the runner itself breaking. Still print the line
                // the script waits for, so it fails at once instead of timing out.
                Console.WriteLine($"FAIL runner: {exception}");
                Console.WriteLine("MANAGED_TESTS passed=0 failed=1");
                failed = 1;
            }

            Console.Out.Flush();
            // A non-zero exit code too, for anything that reads it rather than the summary line.
            Environment.Exit(failed == 0 ? 0 : 1);
        });
        return true;
    }

    public override UISceneConfiguration GetConfiguration(
        UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options) =>
        new("Default Configuration", connectingSceneSession.Role);
}
