UIApplication.Main(args, null, typeof(AppDelegate));

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    public override bool FinishedLaunching(UIApplication application, NSDictionary? options)
    {
        Console.WriteLine($"PEERLESS_IDIOM {UIDevice.CurrentDevice.UserInterfaceIdiom}");
        if (Environment.GetEnvironmentVariable("CONSUMER_RUN") is string token)
            _ = Task.Run(async () =>
            {
                Console.WriteLine(await Smoke.Run(token));
                Console.Out.Flush();
                Environment.Exit(0);
            });
        return true;
    }

    public override UISceneConfiguration GetConfiguration(UIApplication application,
        UISceneSession session, UISceneConnectionOptions options) => new("Default Configuration", session.Role);
}

[Register("SceneDelegate")]
public sealed class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
    [Export("window")]
    public UIWindow? Window { get; set; }

    [Export("scene:willConnectToSession:options:")]
    public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        Window = new UIWindow((UIWindowScene)scene) { RootViewController = new UIViewController() };
        Window.MakeKeyAndVisible();
    }
}
