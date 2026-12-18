using AdamE.Firestore.Peerless.Android;
using AdamE.Firestore.Peerless.Benchmarks;
using AdamE.Firestore.Peerless.Tests.Compatibility;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Tests.Android;

internal sealed partial class MetadataTests
{
    protected override void Attach(View view, SnapshotPair pair)
    {
        Query ordered = query.OrderBy("rank");
        Query target = view == View.First ? ordered.Limit(1) : ordered;
        pair.Peerless = view == View.Document
            ? PeerlessListener.Listen(document, pair.Receive, pair.Fail, true)
            : PeerlessListener.Listen(target, pair.Receive, pair.Fail, true);
        var listener = new Observer(pair);
        var native = view == View.Document
            ? document.AddSnapshotListener(MetadataChanges.Include!, listener)
            : target.AddSnapshotListener(MetadataChanges.Include!, listener);
        pair.Remove = native.Remove;
    }

    private sealed class Observer(SnapshotPair pair) : Java.Lang.Object, IEventListener
    {
        public void OnEvent(Java.Lang.Object? value, FirebaseFirestoreException? error)
        {
            if (error is not null)
                pair.Fail(error);
            else
                pair.Native(() =>
                {
                    int peak = 0;
                    return value is QuerySnapshot rows ? PeeredConversion.Query(rows, ref peak)
                        : PeeredConversion.DocumentSnapshot((DocumentSnapshot)value!);
                });
        }
    }

    protected override bool IsMissingDocument(Exception error) =>
        error.InnerException is FirebaseFirestoreException native &&
        native.GetCode() == FirebaseFirestoreException.Code.NotFound;

    private async Task CheckRejectionFilter()
    {
        using var invalid = new FirebaseFirestoreException("missing", FirebaseFirestoreException.Code.InvalidArgument!);
        await VerifyUnrelatedFault(new InvalidOperationException("NOT_FOUND", invalid));
        await VerifyUnrelatedFault(new InvalidOperationException("NOT_FOUND"));
    }

    protected override Task Commit(bool reject)
    {
        using var batch = db.Batch();
        using var fields = new Java.Util.HashMap();
        fields.Put(new Java.Lang.String("rank"), Java.Lang.Long.ValueOf(reject ? 9 : 4));
        fields.Put(new Java.Lang.String("stamp"), FieldValue.ServerTimestamp());
        batch.Set(document, fields);
        if (reject)
            batch.Update(db.Document($"{Collection}/missing"), new Dictionary<string, Java.Lang.Object>
                { ["rank"] = Java.Lang.Long.ValueOf(1) });
        return batch.Commit().AsTask();
    }
}
