using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Converts a snapshot into the Peerless value model through the peered binding, for the benchmark's equality check:
/// what Peerless decodes must equal what this produces. It is not the measured peered path; that is
/// <c>PlainValues</c>, step 1's conversion, unchanged so the baseline stays step 1's. Modelled on Scavos's
/// FirestoreValues.
/// </summary>
internal static class PeeredConversion
{
    /// <summary>
    /// Converts every document. <paramref name="peakGlobalReferences"/> is raised to the highest JNI global reference
    /// count seen after each document, because GCs during a large conversion release references before it ends.
    /// </summary>
    public static FirestoreQuerySnapshot Query(QuerySnapshot snapshot, ref int peakGlobalReferences)
    {
        IList<DocumentSnapshot> source = snapshot.Documents;
        var documents = new FirestoreDocument[source.Count];
        for (int index = 0; index < documents.Length; index++)
        {
            documents[index] = Document(source[index]);
            peakGlobalReferences = Math.Max(peakGlobalReferences, Java.Interop.JniEnvironment.Runtime.GlobalReferenceCount);
        }

        return new FirestoreQuerySnapshot(Metadata(snapshot.Metadata), Array.AsReadOnly(documents));
    }

    public static FirestoreDocumentSnapshot DocumentSnapshot(DocumentSnapshot snapshot) =>
        new(Metadata(snapshot.Metadata), Document(snapshot));

    private static FirestoreDocument Document(DocumentSnapshot snapshot)
    {
        bool exists = snapshot.Exists();
        return new FirestoreDocument(
            snapshot.Reference.Path,
            exists,
            Metadata(snapshot.Metadata),
            exists ? Fields(snapshot.Data) : FirestoreMap.Empty);
    }

    private static FirestoreSnapshotMetadata Metadata(Firebase.Firestore.SnapshotMetadata metadata) =>
        new(metadata.IsFromCache, metadata.HasPendingWrites);

    // Every loop over a Java map here holds the map's key set until the loop has ended, instead of enumerating the map.
    // .NET for Android (37.2.65 and earlier) takes the iterator from the set's raw handle without keeping the set alive
    // (https://github.com/dotnet/android/issues/13759), and the map's own enumerator has the only reference to the set.
    // A collection at that moment deletes the handle in use, and the process ends with no .NET exception. The map is
    // held too, since looking up a value uses its raw handle the same way, and so is a string while it is read (Text).
    private static FirestoreMap Fields(IDictionary<string, Java.Lang.Object>? data)
    {
        if (data is null || data.Count == 0)
            return FirestoreMap.Empty;

        var keys = new string[data.Count];
        var values = new FirestoreValue[data.Count];
        int index = 0;
        ICollection<string> names = data.Keys;
        foreach (string name in names)
        {
            keys[index] = name;
            values[index++] = From(data[name]);
        }

        GC.KeepAlive(names);
        GC.KeepAlive(data);
        return FirestoreMap.Owning(keys, values);
    }

    // The binding hands a nested list or map over either as a Java collection or as its own .NET wrapper of one, and
    // a wrapper's items as .NET primitives, so both shapes are read.
    private static FirestoreValue From(object? value) => value switch
    {
        null => FirestoreValue.Null,
        Java.Lang.Boolean flag => FirestoreValue.FromBoolean(flag.BooleanValue()),
        bool flag => FirestoreValue.FromBoolean(flag),
        Java.Lang.Long number => FirestoreValue.FromInteger(number.LongValue()),
        long number => FirestoreValue.FromInteger(number),
        Java.Lang.Double number => FirestoreValue.FromDouble(number.DoubleValue()),
        double number => FirestoreValue.FromDouble(number),
        Java.Lang.String text => FirestoreValue.FromString(Text(text)),
        string text => FirestoreValue.FromString(text),
        Firebase.Timestamp time => FirestoreValue.FromTimestamp(new FirestoreTimestamp(time.Seconds, time.Nanoseconds)),
        DocumentReference reference => FirestoreValue.FromReference(reference.Path),
        GeoPoint point => FirestoreValue.FromGeoPoint(new FirestoreGeoPoint(point.Latitude, point.Longitude)),
        Blob { SubType: 0 } blob => FirestoreValue.FromBytes(blob.ToBytes()),
        Java.Util.IList list => List(list),
        Java.Util.IMap map => Map(map),
        System.Collections.IList list => FirestoreValue.FromArray(
            FirestoreArray.Owning([.. list.Cast<object?>().Select(From)])),
        System.Collections.IDictionary map => Map(map),
        Java.Lang.Object other => FirestoreValue.Unsupported(other.Class.Name),
        _ => FirestoreValue.Unsupported(value.GetType().FullName ?? value.GetType().Name),
    };

    private static string Text(Java.Lang.String text)
    {
        string value = text.ToString();
        GC.KeepAlive(text);
        return value;
    }

    private static FirestoreValue List(Java.Util.IList list)
    {
        int size = list.Size();
        var items = new FirestoreValue[size];
        for (int index = 0; index < size; index++)
            items[index] = From(list.Get(index));
        return FirestoreValue.FromArray(FirestoreArray.Owning(items));
    }

    private static FirestoreValue Map(Java.Util.IMap map)
    {
        int size = map.Size();
        var keys = new string[size];
        var values = new FirestoreValue[size];
        int index = 0;
        System.Collections.ICollection names = map.KeySet()!;
        foreach (object? key in names)
        {
            using var name = new Java.Lang.String(key?.ToString() ?? string.Empty);
            keys[index] = name.ToString();
            values[index++] = From(map.Get(name));
        }

        GC.KeepAlive(names);
        GC.KeepAlive(map);
        return FirestoreValue.FromMap(FirestoreMap.Owning(keys, values));
    }

    // A lookup per key, which is what the binding's own enumerator does.
    private static FirestoreValue Map(System.Collections.IDictionary map)
    {
        var keys = new List<string>(map.Count);
        var values = new List<FirestoreValue>(map.Count);
        System.Collections.ICollection names = map.Keys;
        foreach (object name in names)
        {
            keys.Add(name.ToString() ?? string.Empty);
            values.Add(From(map[name]));
        }

        GC.KeepAlive(names);
        GC.KeepAlive(map);
        return FirestoreValue.FromMap(FirestoreMap.Owning([.. keys], [.. values]));
    }

    /// <summary>Counts every value, so a run can show the conversion was complete.</summary>
    public static int CountValues(FirestoreSnapshot snapshot) => snapshot switch
    {
        FirestoreQuerySnapshot query => query.Documents.Sum(static document => CountMap(document.Fields)),
        FirestoreDocumentSnapshot document => CountMap(document.Document.Fields),
        _ => 0,
    };

    private static int CountMap(FirestoreMap map) => map.Values.Sum(CountValue);

    private static int CountValue(FirestoreValue value) => value.Kind switch
    {
        FirestoreValueKind.Map => 1 + CountMap(value.AsMap()),
        FirestoreValueKind.Array => 1 + value.AsArray().Sum(CountValue),
        _ => 1,
    };
}
