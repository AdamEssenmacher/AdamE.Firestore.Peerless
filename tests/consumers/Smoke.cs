using System.Net.Http.Headers;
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
        async Task Write(string id, string marker, CancellationToken token = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Patch,
                $"http://{host}:{Port}/v1/projects/{Project}/databases/(default)/documents/items/{id}");
            // The emulator lets its owner write whatever the rules say. They allow an app to write items/one only.
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "owner");
            request.Content = new StringContent(
                """{"fields":{"marker":{"stringValue":"VALUE"}}}""".Replace("VALUE", marker),
                Encoding.UTF8, "application/json");
            using var response = await client.SendAsync(request, token);
            response.EnsureSuccessStatusCode();
        }

#if IOS
        if (ObjCRuntime.Runtime.Arch != ObjCRuntime.Arch.SIMULATOR)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            try
            {
                await InitialWrite.RunAsync(token => Write("one", "initial", token), timeout.Token);
            }
            catch (OperationCanceledException error) when (timeout.IsCancellationRequested)
            {
                throw new TimeoutException("Initial write timed out. Allow Local Network access and check the emulator address.", error);
            }
        }
        else
#endif
            await Write("one", "initial");
        await Write("two", "unchanged");

        TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);
        var failed = Signal();
        void Fail(Exception error) => failed.TrySetException(error);
        async Task Wait(Task expected) => await await Task.WhenAny(failed.Task, expected);

        // The query listener's first snapshot is decoded from a full frame. The update of items/one must then reach it
        // as a changes-only frame, from which items/two is the object it already had: a full frame has only new ones.
        TaskCompletionSource ready = Signal(), changed = Signal();
        FirestoreQuerySnapshot? previous = null;
        int callbacks = 0;
        using (var listener = ItemListeners.WatchItems(db, snapshot =>
        {
            Interlocked.Increment(ref callbacks);
            var before = previous;
            previous = snapshot;
            if (snapshot.Metadata.IsFromCache) return;
            try
            {
                if (snapshot.Metadata.HasPendingWrites || snapshot.Documents.Count != 2 ||
                    Item(snapshot, "items/two").Fields["marker"].AsString() != "unchanged")
                    throw new InvalidOperationException("Unexpected query snapshot");
                switch (Item(snapshot, "items/one").Fields["marker"].AsString())
                {
                    case "initial": ready.TrySetResult(); break;
                    case "updated":
                        if (before is null || !SameItem(before, snapshot, "items/two"))
                            throw new InvalidOperationException("The update did not arrive as a changes-only frame");
                        changed.TrySetResult();
                        break;
                    default: throw new InvalidOperationException("Unexpected query document");
                }
            }
            catch (Exception error) { Fail(error); }
        }, Fail))
        {
            await Wait(ready.Task);
            await Write("one", "updated");
            await Wait(changed.Task);
        }

        // The disposed query listener must not see the last write, which the document listener waits for.
        var count = Volatile.Read(ref callbacks);
        TaskCompletionSource updated = Signal(), final = Signal();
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
                    case "updated": updated.TrySetResult(); break;
                    case "final": final.TrySetResult(); break;
                    default: throw new InvalidOperationException("Unexpected document");
                }
            }
            catch (Exception error) { Fail(error); }
        }, Fail);
        await Wait(updated.Task);
        await Write("one", "final");
        await Wait(final.Task);

        var rejected = Signal();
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

    private static FirestoreDocument Item(FirestoreQuerySnapshot snapshot, string path) =>
        snapshot.Documents.Single(document => document.Path == path);

    // A document that did not change is the same object. When IsFromCache changed it is a new one with the same fields.
    private static bool SameItem(FirestoreQuerySnapshot before, FirestoreQuerySnapshot after, string path)
    {
        var (old, now) = (before.Documents.SingleOrDefault(document => document.Path == path), Item(after, path));
        return before.Metadata.IsFromCache == after.Metadata.IsFromCache
            ? ReferenceEquals(old, now)
            : ReferenceEquals(old?.Fields, now.Fields);
    }
}
