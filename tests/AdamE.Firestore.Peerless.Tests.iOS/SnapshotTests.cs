using AdamE.Firestore.Peerless.iOS;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.CloudFirestore;

namespace AdamE.Firestore.Peerless.Tests.iOS;

internal sealed partial class MetadataTests
{
    protected override void Attach(View view, SnapshotPair pair)
    {
        var ordered = query.OrderedBy("rank", false);
        var target = view == View.First ? ordered.LimitedTo(1) : ordered;
        pair.Peerless = view == View.Document
            ? PeerlessListener.Listen(document, pair.Receive, pair.Fail, true)
            : PeerlessListener.Listen(target, pair.Receive, pair.Fail, true);
        var native = view == View.Document
            ? document.AddSnapshotListener(true, (snapshot, error) =>
                pair.Native(() => error is null ? PeeredConversion.DocumentSnapshot(snapshot!) : throw new NSErrorException(error)))
            : target.AddSnapshotListener(true, (snapshot, error) =>
                pair.Native(() => error is null ? PeeredConversion.Query(snapshot!) : throw new NSErrorException(error)));
        pair.Remove = native.Remove;
    }

    protected override bool IsMissingDocument(Exception error) =>
        error is NSErrorException
        {
            Error.Domain: "FIRFirestoreErrorDomain",
            Error.Code: (int)FirestoreListenErrorCode.NotFound,
        };

    private async Task CheckRejectionFilter()
    {
        using var invalid = new NSError(new NSString("FIRFirestoreErrorDomain"), (int)FirestoreListenErrorCode.InvalidArgument);
        using var unrelated = new NSError(new NSString("OtherDomain"), (int)FirestoreListenErrorCode.NotFound);
        await VerifyUnrelatedFault(new NSErrorException(invalid));
        await VerifyUnrelatedFault(new NSErrorException(unrelated));
    }

    protected override Task Commit(bool reject)
    {
        using var batch = db.CreateBatch();
        batch.SetData(new Dictionary<object, object>
        {
            ["rank"] = NSNumber.FromInt64(reject ? 9 : 4),
            ["stamp"] = FieldValue.ServerTimestamp,
        }, document);
        if (reject)
            batch.UpdateData(new Dictionary<object, object> { ["rank"] = NSNumber.FromInt64(1) },
                db.GetDocument($"{Collection}/missing"));
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        batch.Commit(error =>
        {
            if (error is null)
                completion.TrySetResult();
            else
                completion.TrySetException(new NSErrorException(error));
        });
        return completion.Task;
    }
}
