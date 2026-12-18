using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

internal sealed partial class MetadataTests
{
    protected override IDisposable Watch(string collection, bool isQuery, TerminalTrace trace)
    {
        using var target = db.Collection(collection);
        if (isQuery)
            return PeerlessListener.Listen(target, trace.Snapshot, trace.Error, true);
        using var item = target.Document(Document);
        return PeerlessListener.Listen(item, trace.Snapshot, trace.Error, true);
    }

    protected override void CheckNativeDenial(FirestoreListenException error)
    {
        Check.That(error is
        {
            NativeErrorDomain: null,
            NativeExceptionTypeName: "com.google.firebase.firestore.FirebaseFirestoreException",
            NativeErrorCode: "PERMISSION_DENIED",
            InnerException: FirebaseFirestoreException cause,
        } && cause.GetCode() == FirebaseFirestoreException.Code.PermissionDenied &&
            error.NativeErrorMessage == cause.Message, $"Incorrect Android error details: {error}");
    }

    protected override Task CheckRefusedQuery(TerminalTrace trace)
    {
        using var invalid = query.LimitToLast(1);
        try
        {
            using var registration = PeerlessListener.Listen(invalid, trace.Snapshot, trace.Error);
        }
        catch (InvalidOperationException error) when (error.InnerException is Java.Lang.IllegalStateException)
        {
            return Task.CompletedTask;
        }
        throw new TestFailure("Expected LimitToLast without ordering to fail synchronously.");
    }
}
