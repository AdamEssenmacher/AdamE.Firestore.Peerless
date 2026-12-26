using AdamE.Firestore.Peerless.iOS;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.CloudFirestore;
using Firebase.Core;
using FirebaseFirestore = Firebase.CloudFirestore.Firestore;

namespace AdamE.Firestore.Peerless.Tests.iOS;

/// <summary>
/// What the public query overloads ask the shim for during one launch of the compatibility cases.
/// scripts/test-compatibility.py runs the suite once for each.
/// </summary>
internal enum FramesPass
{
    /// <summary>
    /// Nothing is set, so a listener is what an app gets: changes-only frames with the back-off
    /// (<see cref="QueryFrames.Changes"/>) on an instance whose callback queue is the main queue, full frames on any
    /// other.
    /// </summary>
    Default,

    /// <summary>
    /// The app has set the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch: every query listener gets full
    /// frames, and the pass must end without one changes-only frame decoded.
    /// </summary>
    Full,

    /// <summary>
    /// The library's test override asks for <see cref="QueryFrames.ChangesAlways"/>: a changes-only frame wherever
    /// the shim would consider one, with no back-off, on every queue.
    /// </summary>
    ChangesAlways,
}

internal sealed partial class MetadataTests : MetadataScenario
{
    public static IReadOnlyList<TestCase> Cases(string fixture, bool restart, FramesPass pass)
    {
        var tests = new Lazy<MetadataTests>(() => new MetadataTests(fixture, pass));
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
        return InPass(cases, tests, restart, pass);
    }

    private readonly FramesPass pass;
    private readonly FirebaseFirestore db;
    private readonly Query query;
    private readonly DocumentReference document;
    private readonly DocumentReference metadataDocument;
    protected override string Host => "127.0.0.1";

    private MetadataTests(string fixture, FramesPass pass) : base(fixture, Console.WriteLine)
    {
        this.pass = pass;
        App.Configure(AppOptions());
        db = FirebaseFirestore.Create(App.DefaultInstance!);
        db.UseEmulatorWithHost(Host, Port);
        var settings = db.Settings;
        settings.SslEnabled = false;
        db.Settings = settings;
        query = db.GetCollection(Collection);
        metadataDocument = db.GetDocument(MetadataPath);
        document = db.GetDocument($"{Collection}/{Document}");
    }

    // The emulator's project, for the default app and for the named apps of the cases that need an instance of
    // their own.
    private static Options AppOptions() => new("1:000000000000:ios:0000000000000000", "000000000000")
    {
        ApiKey = "demo-key-not-used-by-the-emulator",
        ProjectId = Project,
    };

    // Full frames in every pass, whatever the public overloads would choose: the warm listener is compared with
    // nothing, so when the cases run over changes-only frames it must not be what shows that this case decoded some.
    protected override IDisposable Warm(WarmQuery warm) =>
        PeerlessListener.Listen(query, warm.Record, warm.Fail, observer: null, includeMetadataChanges: true,
            frames: QueryFrames.Full);

    protected override Task DisableNetwork() => db.DisableNetworkAsync();
    protected override Task EnableNetwork() => db.EnableNetworkAsync();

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
        void Record(DocumentSnapshot doc, Firebase.CloudFirestore.SnapshotMetadata metadata) =>
            trace.Record(() =>
            {
                Firebase.CloudFirestore.SnapshotMetadata own = doc.Metadata;
                return new(doc.Reference.Path, doc.Data?["marker"]?.ToString(), OfItsSnapshot(
                    new(own.IsFromCache, own.HasPendingWrites), new(metadata.IsFromCache, metadata.HasPendingWrites)));
            });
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
            : include ? metadataDocument.AddSnapshotListener(true, OnDocument) : metadataDocument.AddSnapshotListener(OnDocument);
        return native.Remove;
    }
}
