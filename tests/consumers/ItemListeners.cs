using System;
using AdamE.Firestore.Peerless;
#if ANDROID
using AdamE.Firestore.Peerless.Android;
using Database = Firebase.Firestore.FirebaseFirestore;
#elif IOS
using AdamE.Firestore.Peerless.iOS;
using Database = Firebase.CloudFirestore.Firestore;
#endif

public static class ItemListeners
{
    public static IDisposable WatchItems(Database db,
        Action<FirestoreQuerySnapshot> next, Action<Exception> error)
    {
#if ANDROID
        var query = db.Collection("items");
#else
        var query = db.GetCollection("items");
#endif
        return PeerlessListener.Listen(query, next, error, includeMetadataChanges: true);
    }

    public static IDisposable WatchOne(Database db,
        Action<FirestoreDocumentSnapshot> next, Action<Exception> error)
    {
#if ANDROID
        var document = db.Collection("items").Document("one");
#else
        var document = db.GetDocument("items/one");
#endif
        return PeerlessListener.Listen(document, next, error, includeMetadataChanges: true);
    }
}
