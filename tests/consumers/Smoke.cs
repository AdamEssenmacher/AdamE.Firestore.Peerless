using System.Runtime.CompilerServices;
using System.Text;
using AdamE.Firestore.Peerless;
#if ANDROID
using AdamE.Firestore.Peerless.Android;
using Firebase;
using Firebase.Firestore;
#else
using AdamE.Firestore.Peerless.iOS;
using Firebase.Core;
#endif

internal static class Smoke
{
    private const string Project = "demo-peerless-consumer";
    private const int Port = 8383;

    public static async Task<string> Run(string token)
    {
        try
        {
            if (RuntimeFeature.IsDynamicCodeSupported)
                throw new InvalidOperationException("Dynamic code enabled");
            await Exercise().WaitAsync(TimeSpan.FromSeconds(60));
            return $"CONSUMER {token} PASS";
        }
        catch (Exception error)
        {
            return $"CONSUMER {token} FAIL {error.ToString().ReplaceLineEndings(" ")}";
        }
    }

    private static async Task Exercise()
    {
#if ANDROID
#if PEERLESS_USB
        const string host = "127.0.0.1";
#else
        const string host = "10.0.2.2";
#endif
        var options = new FirebaseOptions.Builder().SetProjectId(Project)
            .SetApplicationId("1:000000000000:android:0000000000000000")
            .SetApiKey("demo-key-not-used-by-the-emulator").Build();
        var db = FirebaseFirestore.GetInstance(FirebaseApp.InitializeApp(Application.Context, options, "consumer"));
        db.FirestoreSettings = new FirebaseFirestoreSettings.Builder()
            .SetLocalCacheSettings(MemoryCacheSettings.NewBuilder().Build()).Build();
        db.UseEmulator(host, Port);
        var denied = db.Collection("denied").Document("one");
#else
        string host = ObjCRuntime.Runtime.Arch == ObjCRuntime.Arch.SIMULATOR
            ? "127.0.0.1"
            : Environment.GetEnvironmentVariable("CONSUMER_HOST") ?? throw new InvalidOperationException("Missing emulator host");
        App.Configure(new Options("1:000000000000:ios:0000000000000000", "000000000000")
        {
            ApiKey = "demo-key-not-used-by-the-emulator", ProjectId = Project
        });
        var db = Firebase.CloudFirestore.Firestore.Create(App.DefaultInstance!);
        db.UseEmulatorWithHost(host, Port);
        var settings = db.Settings;
        settings.SslEnabled = false;
        settings.CacheSettings = new Firebase.CloudFirestore.MemoryCacheSettings();
        db.Settings = settings;
        var denied = db.GetDocument("denied/one");
#endif
        using var client = new HttpClient(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false });
        async Task Write(string marker, CancellationToken token = default)
        {
            using var content = new StringContent(
                """{"fields":{"marker":{"stringValue":"VALUE"}}}""".Replace("VALUE", marker),
                Encoding.UTF8, "application/json");
            using var response = await client.PatchAsync(
                $"http://{host}:{Port}/v1/projects/{Project}/databases/(default)/documents/items/one", content, token);
            response.EnsureSuccessStatusCode();
        }

#if IOS
        if (ObjCRuntime.Runtime.Arch != ObjCRuntime.Arch.SIMULATOR)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            try
            {
                await InitialWrite.RunAsync(token => Write("initial", token), timeout.Token);
            }
            catch (OperationCanceledException error) when (timeout.IsCancellationRequested)
            {
                throw new TimeoutException("Initial write timed out. Allow Local Network access and check the emulator address.", error);
            }
        }
        else
#endif
            await Write("initial");
        var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var updated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var failed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int callbacks = 0;
        void Fail(Exception error) => failed.TrySetException(error);
        async Task Wait(Task expected) => await await Task.WhenAny(failed.Task, expected);
        using (var listener = ItemListeners.WatchItems(db, snapshot =>
        {
            Interlocked.Increment(ref callbacks);
            if (snapshot.Metadata.IsFromCache) return;
            try
            {
                var item = snapshot.Documents.Single();
                if (snapshot.Metadata.HasPendingWrites || item.Path != "items/one" ||
                    item.Fields["marker"].AsString() != "initial")
                    throw new InvalidOperationException("Unexpected query snapshot");
                ready.TrySetResult();
            }
            catch (Exception error) { Fail(error); }
        }, Fail))
            await Wait(ready.Task);

        var count = Volatile.Read(ref callbacks);
        var initial = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var live = ItemListeners.WatchOne(db, snapshot =>
        {
            if (snapshot.Metadata.IsFromCache) return;
            try
            {
                var item = snapshot.Document;
                if (snapshot.Metadata.HasPendingWrites || item.Path != "items/one")
                    throw new InvalidOperationException("Unexpected document metadata");
                switch (item.Fields["marker"].AsString())
                {
                    case "initial": initial.TrySetResult(); break;
                    case "updated": updated.TrySetResult(); break;
                    default: throw new InvalidOperationException("Unexpected document");
                }
            }
            catch (Exception error) { Fail(error); }
        }, Fail);
        await Wait(initial.Task);
        await Write("updated");
        await Wait(updated.Task);

        var rejected = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var forbidden = PeerlessListener.Listen(denied, snapshot =>
        {
            if (!snapshot.Metadata.IsFromCache) Fail(new InvalidOperationException("Unexpected access"));
        }, error =>
        {
            if (error is FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied })
                rejected.TrySetResult();
            else Fail(error);
        });
        await Wait(rejected.Task);
        if (Volatile.Read(ref callbacks) != count)
            throw new InvalidOperationException("Disposed query received a later callback");
    }
}
