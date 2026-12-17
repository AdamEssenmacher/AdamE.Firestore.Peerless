using System.Text;
using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

internal static class MetadataTests
{
    public static IReadOnlyList<TestCase> All { get; } =
        [new("metadata-reconnect", Reconnect, TimeoutSeconds: 90)];

    private static Observation Read(FirestoreDocument doc, SnapshotMetadata metadata) =>
        new(doc.Path, doc.Fields["marker"].AsString(), metadata);

    private static async Task Reconnect()
    {
        const string project = "demo-peerless";
        const string host = "10.0.2.2";
        const int port = 8181;
        var options = new FirebaseOptions.Builder()
            .SetProjectId(project)
            .SetApplicationId("1:000000000000:android:0000000000000000")
            .SetApiKey("demo-key-not-used-by-the-emulator")
            .Build();
        var app = FirebaseApp.InitializeApp(Application.Context, options, "compat");
        var db = FirebaseFirestore.GetInstance(app);
        db.FirestoreSettings = new FirebaseFirestoreSettings.Builder()
            .SetLocalCacheSettings(MemoryCacheSettings.NewBuilder().Build()).Build();
        db.UseEmulator(host, port);
        var query = db.Collection($"compat_{Guid.NewGuid():N}");
        var document = query.Document("item");
        string path = document.Path;
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        var uri = new Uri($"http://{host}:{port}/v1/projects/{project}/databases/(default)/documents/{path}");

        async Task Write(string value)
        {
            string json = """{"fields":{"marker":{"stringValue":"VALUE"}}}""".Replace("VALUE", value);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PatchAsync(uri, content);
            response.EnsureSuccessStatusCode();
        }

        bool passed = false;
        try
        {
            await Write("seed");
            // Populate both the query target and the document cache before attaching listeners.
            // Otherwise a query response can race a document listener's first server response.
            // Keep the target active because the memory cache can eagerly evict unreferenced data.
            var warm = new MetadataTrace("warm query", TestRunner.Write);
            using var registration = PeerlessListener.Listen(query, snapshot => warm.Record(() =>
                Read(snapshot.Documents.Single(), snapshot.Metadata)), warm.Fail);
            await warm.Expect(new(path, "seed", new(false, false)));
            await db.DisableNetwork().AsTask();
            await Observe(db, query, document, () => Write("change"));
            passed = true;
        }
        finally
        {
            try
            {
                using var cleanup = await client.DeleteAsync(uri);
                cleanup.EnsureSuccessStatusCode();
            }
            catch (Exception error) when (!passed)
            {
                TestRunner.Write($"Fixture cleanup also failed: {error.Message}");
            }
        }
    }

    private static async Task Observe(FirebaseFirestore db, Query query, DocumentReference document, Func<Task> change)
    {
        List<MetadataTrace> all = [];
        List<MetadataTrace> included = [];
        Stack<Action> remove = new();
        try
        {
            foreach (bool isQuery in new[] { true, false })
            foreach (bool include in new[] { false, true })
            {
                string name = $"{(isQuery ? "query" : "document")} {(include ? "include" : "default")}";
                var peerless = new MetadataTrace($"Peerless {name}", TestRunner.Write);
                var ordinary = new MetadataTrace($"binding {name}", TestRunner.Write);
                all.AddRange([peerless, ordinary]);
                if (include)
                    included.AddRange([peerless, ordinary]);

                void OnQuery(FirestoreQuerySnapshot snapshot) =>
                    peerless.Record(() => Read(snapshot.Documents.Single(), snapshot.Metadata));
                void OnDocument(FirestoreDocumentSnapshot snapshot) =>
                    peerless.Record(() => Read(snapshot.Document, snapshot.Metadata));

                IDisposable registration = isQuery
                    ? include ? PeerlessListener.Listen(query, OnQuery, peerless.Fail, true)
                              : PeerlessListener.Listen(query, OnQuery, peerless.Fail)
                    : include ? PeerlessListener.Listen(document, OnDocument, peerless.Fail, true)
                              : PeerlessListener.Listen(document, OnDocument, peerless.Fail);
                remove.Push(registration.Dispose);

                var listener = new BindingListener(ordinary);
                var native = isQuery
                    ? include ? query.AddSnapshotListener(MetadataChanges.Include!, listener)
                              : query.AddSnapshotListener(listener)
                    : include ? document.AddSnapshotListener(MetadataChanges.Include!, listener)
                              : document.AddSnapshotListener(listener);
                remove.Push(native.Remove);
            }

            Task Expect(List<MetadataTrace> traces, string marker, bool cache) =>
                Task.WhenAll(traces.Select(t => t.Expect(new(document.Path, marker, new(cache, false)))));

            await Expect(all, "seed", true);
            await db.EnableNetwork().AsTask();
            await Expect(included, "seed", false);
            await change();
            await Expect(all, "change", false);
        }
        finally
        {
            while (remove.TryPop(out var stop))
                stop();
        }
    }

    private sealed class BindingListener(MetadataTrace trace) : Java.Lang.Object, IEventListener
    {
        public void OnEvent(Java.Lang.Object? value, FirebaseFirestoreException? error)
        {
            if (error is not null)
                trace.Fail(error);
            else
                trace.Record(() =>
                {
                    var query = value as QuerySnapshot;
                    var doc = query?.Documents.Single() ?? (DocumentSnapshot)value!;
                    var metadata = query?.Metadata ?? doc.Metadata;
                    return new(doc.Reference.Path, doc.GetString("marker"),
                        new(metadata.IsFromCache, metadata.HasPendingWrites));
                });
        }
    }
}
