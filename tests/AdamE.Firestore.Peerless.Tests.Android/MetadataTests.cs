using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

internal sealed class MetadataTests : MetadataScenario
{
    public static IReadOnlyList<TestCase> All { get; } =
    [
        new("metadata-mismatch-diagnostics", MetadataTrace.VerifyDiagnostics),
        new("metadata-reconnect", () => new MetadataTests().Run(), TimeoutSeconds: 90),
    ];

    private readonly FirebaseFirestore db;
    private readonly Query query;
    private readonly DocumentReference document;
    protected override string Host => "10.0.2.2";

    private MetadataTests() : base(TestRunner.Write)
    {
        var options = new FirebaseOptions.Builder()
            .SetProjectId(Project)
            .SetApplicationId("1:000000000000:android:0000000000000000")
            .SetApiKey("demo-key-not-used-by-the-emulator")
            .Build();
        var app = FirebaseApp.InitializeApp(Application.Context, options, "compat");
        db = FirebaseFirestore.GetInstance(app);
        db.FirestoreSettings = new FirebaseFirestoreSettings.Builder()
            .SetLocalCacheSettings(MemoryCacheSettings.NewBuilder().Build()).Build();
        db.UseEmulator(Host, Port);
        var collection = db.Collection(Collection);
        query = collection;
        document = collection.Document(Document);
    }

    protected override IDisposable Warm(WarmQuery warm) =>
        PeerlessListener.Listen(query, warm.Record, warm.Fail, includeMetadataChanges: true);

    protected override Task DisableNetwork() => db.DisableNetwork().AsTask();
    protected override Task EnableNetwork() => db.EnableNetwork().AsTask();

    protected override IDisposable Listen(bool isQuery, bool include, MetadataTrace trace)
    {
        void OnQuery(FirestoreQuerySnapshot snapshot) =>
            trace.Record(() => Read(snapshot.Documents.Single(), snapshot.Metadata));
        void OnDocument(FirestoreDocumentSnapshot snapshot) =>
            trace.Record(() => Read(snapshot.Document, snapshot.Metadata));

        return isQuery
            ? include ? PeerlessListener.Listen(query, OnQuery, trace.Fail, true)
                      : PeerlessListener.Listen(query, OnQuery, trace.Fail)
            : include ? PeerlessListener.Listen(document, OnDocument, trace.Fail, true)
                      : PeerlessListener.Listen(document, OnDocument, trace.Fail);
    }

    protected override Action ListenNative(bool isQuery, bool include, MetadataTrace trace)
    {
        var listener = new BindingListener(trace);
        var native = isQuery
            ? include ? query.AddSnapshotListener(MetadataChanges.Include!, listener)
                      : query.AddSnapshotListener(listener)
            : include ? document.AddSnapshotListener(MetadataChanges.Include!, listener)
                      : document.AddSnapshotListener(listener);
        return native.Remove;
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
