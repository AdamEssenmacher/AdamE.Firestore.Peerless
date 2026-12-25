using AdamE.Firestore.Peerless.iOS;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using ObjCRuntime;

namespace AdamE.Firestore.Peerless.Tests.iOS;

internal sealed partial class MetadataTests
{
    protected override IDisposable Watch(string collection, bool isQuery, TerminalTrace trace)
    {
        if (isQuery)
        {
            using var target = db.GetCollection(collection);
            return PeerlessListener.Listen(target, trace.Snapshot, trace.Error, true);
        }
        using var item = db.GetDocument($"{collection}/{Document}");
        return PeerlessListener.Listen(item, trace.Snapshot, trace.Error, true);
    }

    protected override void CheckNativeDenial(FirestoreListenException error)
    {
        Check.That(error is
        {
            NativeExceptionTypeName: "NSError",
            NativeErrorDomain: "FIRFirestoreErrorDomain",
            NativeErrorCode: "PermissionDenied",
            InnerException: NSErrorException cause,
        } && cause.Error.Domain == error.NativeErrorDomain &&
            cause.Error.Code == (int)FirestoreListenErrorCode.PermissionDenied &&
            cause.Error.LocalizedDescription == error.NativeErrorMessage, $"Incorrect iOS error details: {error}");
    }

    protected override async Task CheckRefusedQuery(TerminalTrace trace)
    {
        // Unlike Android, the Apple binding accepts LimitedToLast without ordering.
        // Use a separate database so terminating it cannot affect the other tests.
        using var stopped = Firebase.CloudFirestore.Firestore.Create("refused");
        stopped.UseEmulatorWithHost(Host, Port);
        using var invalid = stopped.GetCollection(Collection);
        await stopped.TerminateAsync().WaitAsync(TimeSpan.FromSeconds(15));
        try
        {
            using var registration = PeerlessListener.Listen(invalid, trace.Snapshot, trace.Error);
        }
        catch (InvalidOperationException error) when (error.InnerException is ObjCException)
        {
            return;
        }
        throw new TestFailure("Expected a query on a terminated database to fail synchronously.");
    }
}
