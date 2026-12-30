using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using AdamE.Firestore.Peerless;
using AdamE.Firestore.Peerless.macOS;
using CoreFoundation;
using Foundation;

internal static class Program
{
    internal const string Host = "127.0.0.1";
    internal const int Port = 8383;

    [DllImport("libFirestoreHost.dylib")]
    private static extern void firestore_host_configure();

    private static void Main()
    {
        var token = Environment.GetEnvironmentVariable("CONSUMER_RUN");
        firestore_host_configure();
        var db = new PeerlessFirestore(
            Path.Combine(NSBundle.MainBundle.BundlePath, "Contents/MonoBundle/libFirestoreHost.dylib"));
        db.UseEmulator(Host, Port);
        _ = Task.Run(async () =>
        {
            string result;
            try
            {
                if (RuntimeFeature.IsDynamicCodeSupported)
                    throw new InvalidOperationException("Dynamic code enabled");
                // On busy hosted Macs the emulator's first write has taken over 60 seconds, so it gets its own limit.
                using var server = new Server();
                await server.Write("one", "initial");
                await server.Write("two", "unchanged");
                await Exercise(db, server).WaitAsync(TimeSpan.FromSeconds(60));
                result = "PASS";
            }
            catch (Exception error)
            {
                result = $"FAIL {error.ToString().ReplaceLineEndings(" ")}";
            }
            Console.WriteLine($"CONSUMER {token} {result}");
            Environment.Exit(result == "PASS" ? 0 : 1);
        });
        // Firestore delivers its callbacks on the main queue, which needs the main run loop. This app has no window.
        while (true)
            CFRunLoop.Main.RunInMode(CFRunLoop.ModeDefault, 60, false);
    }

    private static async Task Exercise(PeerlessFirestore db, Server server)
    {
        var failed = Signal();
        void Fail(Exception error) => failed.TrySetException(error);
        async Task Wait(Task expected) => await await Task.WhenAny(failed.Task, expected);

        // Another client's write reaches the query listener.
        TaskCompletionSource ready = Signal(), changed = Signal();
        var callbacks = 0;
        using (db.ListenToQuery("items", new FirestoreQuery([]), snapshot =>
        {
            Interlocked.Increment(ref callbacks);
            if (snapshot.Metadata.IsFromCache) return;
            try
            {
                if (snapshot.Metadata.HasPendingWrites || snapshot.Documents.Count != 2 ||
                    Marker(snapshot, "items/two") != "unchanged")
                    throw new InvalidOperationException("Unexpected query snapshot");
                switch (Marker(snapshot, "items/one"))
                {
                    case "initial": ready.TrySetResult(); break;
                    case "updated": changed.TrySetResult(); break;
                    default: throw new InvalidOperationException("Unexpected query document");
                }
            }
            catch (Exception error) { Fail(error); }
        }, Fail, includeMetadataChanges: true))
        {
            await Wait(ready.Task);
            await server.Write("one", "updated");
            await Wait(changed.Task);
        }

        // The disposed query listener must not see the app's own write, which the document listener waits for.
        var count = Volatile.Read(ref callbacks);
        TaskCompletionSource updated = Signal(), final = Signal(), undisturbed = Signal();
        var live = db.ListenToDocument("items/one", snapshot =>
        {
            // The app's own write arrives first as a pending one, then again once the server has it.
            if (snapshot.Metadata.IsFromCache || snapshot.Metadata.HasPendingWrites) return;
            switch (snapshot.Document.Fields["marker"].AsString())
            {
                case "updated": updated.TrySetResult(); break;
                case "final": final.TrySetResult(); break;
                case "undisturbed": undisturbed.TrySetResult(); break;
                default: Fail(new InvalidOperationException("Unexpected document")); break;
            }
        }, Fail, includeMetadataChanges: true);
        await Wait(updated.Task);
        if (await Commit(db, "items/one", "final") is { } refused)
            throw new InvalidOperationException("The server refused an allowed write", refused);
        await Wait(final.Task);
        await server.Expect("one", "final");

        // The rules refuse a write and a listener. Neither may disturb the server or the listener that is still live.
        ExpectDenied(await Commit(db, "items/two", "forbidden"));
        await server.Expect("two", "unchanged");
        var rejected = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var forbidden = db.ListenToDocument("denied/one", snapshot =>
        {
            if (!snapshot.Metadata.IsFromCache) Fail(new InvalidOperationException("Unexpected access"));
        }, error => rejected.TrySetResult(error));
        await Wait(rejected.Task);
        ExpectDenied(await rejected.Task);

        await server.Write("one", "undisturbed");
        await Wait(undisturbed.Task);

        // Recovery after that terminal error is a new listener, which must get the server's current state. Firestore
        // answers a second listener on a document from the first one's snapshot, so the live one has to go first.
        live.Dispose();
        await server.Write("one", "recovered");
        var recovered = Signal();
        using var again = db.ListenToDocument("items/one", snapshot =>
        {
            if (!snapshot.Metadata.IsFromCache && snapshot.Document.Fields["marker"].AsString() == "recovered")
                recovered.TrySetResult();
        }, Fail, includeMetadataChanges: true);
        await Wait(recovered.Task);
        if (Volatile.Read(ref callbacks) != count)
            throw new InvalidOperationException("Disposed query received a later callback");
    }

    private static TaskCompletionSource Signal() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    private static string Marker(FirestoreQuerySnapshot snapshot, string path) =>
        snapshot.Documents.Single(document => document.Path == path).Fields["marker"].AsString();

    private static Task<Exception?> Commit(PeerlessFirestore db, string path, string marker)
    {
        var done = new TaskCompletionSource<Exception?>(TaskCreationOptions.RunContinuationsAsynchronously);
        db.Commit([new FirestoreWrite(path, FirestoreWriteKind.Set,
            [KeyValuePair.Create("marker", FirestoreValue.FromString(marker))])], done.SetResult);
        return done.Task;
    }

    private static void ExpectDenied(Exception? error)
    {
        if (error is not FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied })
            throw new InvalidOperationException("Expected PermissionDenied", error);
    }
}

/// <summary>Reads and writes the emulator's items as its owner, whatever the rules say. They allow an app to write
/// items/one only.</summary>
internal sealed class Server : IDisposable
{
    private readonly HttpClient client = new(new SocketsHttpHandler { UseProxy = false, AllowAutoRedirect = false })
    {
        BaseAddress = new Uri($"http://{Program.Host}:{Program.Port}"),
        Timeout = TimeSpan.FromSeconds(180),
        DefaultRequestHeaders = { Authorization = new AuthenticationHeaderValue("Bearer", "owner") },
    };

    private static string Item(string id) =>
        $"/v1/projects/demo-peerless-consumer/databases/(default)/documents/items/{id}";

    public async Task Write(string id, string marker)
    {
        using var content = new StringContent(
            """{"fields":{"marker":{"stringValue":"VALUE"}}}""".Replace("VALUE", marker),
            Encoding.UTF8, "application/json");
        using var response = await client.PatchAsync(Item(id), content);
        response.EnsureSuccessStatusCode();
    }

    public async Task Expect(string id, string marker)
    {
        using var stored = JsonDocument.Parse(await client.GetStringAsync(Item(id)));
        var actual = stored.RootElement.GetProperty("fields").GetProperty("marker").GetProperty("stringValue");
        if (actual.GetString() != marker)
            throw new InvalidOperationException($"The server holds {actual} in items/{id}, not {marker}");
    }

    public void Dispose() => client.Dispose();
}
