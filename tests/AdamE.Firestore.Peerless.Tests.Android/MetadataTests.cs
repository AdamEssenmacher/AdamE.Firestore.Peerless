using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

internal sealed partial class MetadataTests : MetadataScenario
{
    public static IReadOnlyList<TestCase> Cases(string fixture, bool restart, bool changes = false)
    {
        var tests = new Lazy<MetadataTests>(() => new MetadataTests(fixture));
        TestCase[] cases = restart
            ? [new("offline-restart", () => tests.Value.Restart(), TimeoutSeconds: 90)]
            :
            [
                new("metadata-mismatch-diagnostics", MetadataTrace.VerifyDiagnostics),
                new("metadata-reconnect", () => tests.Value.Run(), TimeoutSeconds: 90),
                new("batch-rejection-filter", () => tests.Value.CheckRejectionFilter()),
                new("terminal-recovery", () => tests.Value.Recovery(), TimeoutSeconds: 90),
                new("snapshot-semantics", () => tests.Value.Semantics(), TimeoutSeconds: 90),
            ];
        return changes ? OverChangesFrames(cases, tests, restart) : cases;
    }

    private readonly FirebaseFirestore db;
    private readonly Query query;
    private readonly DocumentReference document;
    private readonly DocumentReference metadataDocument;
    protected override string Host => "10.0.2.2";

    private MetadataTests(string fixture) : base(fixture, TestRunner.Write)
    {
        var options = new FirebaseOptions.Builder()
            .SetProjectId(Project)
            .SetApplicationId("1:000000000000:android:0000000000000000")
            .SetApiKey("demo-key-not-used-by-the-emulator")
            .Build();
        var app = FirebaseApp.InitializeApp(Application.Context, options, "compat");
        db = FirebaseFirestore.GetInstance(app);
        db.UseEmulator(Host, Port);
        var collection = db.Collection(Collection);
        query = collection;
        metadataDocument = db.Document(MetadataPath);
        document = collection.Document(Document);
    }

    // What the public overload does in an ordinary pass, but with full frames in every pass: the warm listener is
    // compared with nothing, so when the cases run over changes-only frames it must not be what shows that this case
    // decoded some.
    protected override IDisposable Warm(WarmQuery warm) =>
        PeerlessListener.Listen(query, warm.Record, warm.Fail, FrameDelivery.DirectBuffer, observer: null,
            includeMetadataChanges: true, frames: QueryFrames.Full);

    protected override Task DisableNetwork() => db.DisableNetwork().AsTask();
    protected override Task EnableNetwork() => db.EnableNetwork().AsTask();

    protected override IDisposable Listen(bool isQuery, bool include, MetadataTrace trace)
    {
        void OnQuery(FirestoreQuerySnapshot snapshot) =>
            trace.Record(() =>
            {
                FirestoreDocument only = snapshot.Documents.Single();
                return Read(only, OfItsSnapshot(only.Metadata, snapshot.Metadata));
            });
        void OnDocument(FirestoreDocumentSnapshot snapshot) =>
            trace.Record(() => Read(snapshot.Document, snapshot.Metadata));

        return isQuery
            ? include ? PeerlessListener.Listen(query, OnQuery, trace.Fail, true)
                      : PeerlessListener.Listen(query, OnQuery, trace.Fail)
            : include ? PeerlessListener.Listen(metadataDocument, OnDocument, trace.Fail, true)
                      : PeerlessListener.Listen(metadataDocument, OnDocument, trace.Fail);
    }

    // Nothing in this case writes through the SDK, so a query's one document always has its snapshot's metadata.
    // Both sides check it: a document a changes-only frame did not carry is the one kept from the snapshot before,
    // and it must not keep that snapshot's metadata too.
    private static FirestoreSnapshotMetadata OfItsSnapshot(FirestoreSnapshotMetadata document, FirestoreSnapshotMetadata snapshot) =>
        document == snapshot
            ? snapshot
            : throw new InvalidOperationException($"The document has {document} in a snapshot that has {snapshot}.");

    protected override Action ListenNative(bool isQuery, bool include, MetadataTrace trace)
    {
        var listener = new BindingListener(trace);
        var native = isQuery
            ? include ? query.AddSnapshotListener(MetadataChanges.Include!, listener)
                      : query.AddSnapshotListener(listener)
            : include ? metadataDocument.AddSnapshotListener(MetadataChanges.Include!, listener)
                      : metadataDocument.AddSnapshotListener(listener);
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
                    var own = doc.Metadata;
                    var metadata = query?.Metadata ?? own;
                    return new(doc.Reference.Path, doc.GetString("marker"), OfItsSnapshot(
                        new(own.IsFromCache, own.HasPendingWrites), new(metadata.IsFromCache, metadata.HasPendingWrites)));
                });
        }
    }
}
