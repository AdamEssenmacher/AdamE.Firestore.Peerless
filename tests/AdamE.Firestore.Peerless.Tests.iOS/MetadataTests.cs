using AdamE.Firestore.Peerless.iOS;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.CloudFirestore;
using Firebase.Core;
using FirebaseFirestore = Firebase.CloudFirestore.Firestore;

namespace AdamE.Firestore.Peerless.Tests.iOS;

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
    protected override string Host => "127.0.0.1";

    private MetadataTests() : base(Console.WriteLine)
    {
        App.Configure(new Options("1:000000000000:ios:0000000000000000", "000000000000")
        {
            ApiKey = "demo-key-not-used-by-the-emulator",
            ProjectId = Project,
        });
        db = FirebaseFirestore.Create(App.DefaultInstance!);
        db.UseEmulatorWithHost(Host, Port);
        var settings = db.Settings;
        settings.SslEnabled = false;
        settings.CacheSettings = new MemoryCacheSettings();
        db.Settings = settings;
        query = db.GetCollection(Collection);
        document = db.GetDocument($"{Collection}/{Document}");
    }

    protected override IDisposable Warm(WarmQuery warm) =>
        PeerlessListener.Listen(query, warm.Record, warm.Fail, includeMetadataChanges: true);

    protected override Task DisableNetwork() => db.DisableNetworkAsync();
    protected override Task EnableNetwork() => db.EnableNetworkAsync();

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
        void Record(DocumentSnapshot doc, Firebase.CloudFirestore.SnapshotMetadata metadata) =>
            trace.Record(() => new(doc.Reference.Path, doc.Data?["marker"]?.ToString(),
                new(metadata.IsFromCache, metadata.HasPendingWrites)));
        void OnQuery(QuerySnapshot? snapshot, NSError? error)
        {
            if (snapshot is null || error is not null || snapshot.Documents.Length != 1)
                trace.Fail(new InvalidOperationException(error?.ToString() ?? "Expected one query document."));
            else
                Record(snapshot.Documents[0], snapshot.Metadata);
        }
        void OnDocument(DocumentSnapshot? snapshot, NSError? error)
        {
            if (snapshot is null || error is not null)
                trace.Fail(new InvalidOperationException(error?.ToString() ?? "Missing document snapshot."));
            else
                Record(snapshot, snapshot.Metadata);
        }

        var native = isQuery
            ? include ? query.AddSnapshotListener(true, OnQuery) : query.AddSnapshotListener(OnQuery)
            : include ? document.AddSnapshotListener(true, OnDocument) : document.AddSnapshotListener(OnDocument);
        return native.Remove;
    }
}
