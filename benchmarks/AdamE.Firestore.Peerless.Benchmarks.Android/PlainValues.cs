using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// The naive, peered conversion an ordinary app does, unchanged from step 1 so the baseline stays comparable: walk
/// every snapshot through the binding and copy each value into plain .NET data (string, long, double, bool,
/// <see cref="PlainTimestamp"/>, <see cref="PlainReference"/>, lists and dictionaries; see <see cref="PlainModel"/>). Every Java object touched on
/// the way gets a managed peer. Modelled on the shape of Scavos's FirestoreValues. (<see cref="PeeredConversion"/>
/// builds the Peerless model instead; it is used to check both paths agree, not for timing.)
/// </summary>
internal static class PlainValues
{
    /// <summary>
    /// Converts every document. <paramref name="peakGlobalReferences"/> is raised to the highest JNI global reference
    /// count seen after each document, because GCs during a large conversion release references before it ends.
    /// </summary>
    public static List<PlainDocument> Query(QuerySnapshot snapshot, ref int peakGlobalReferences)
    {
        var documents = new List<PlainDocument>();
        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            documents.Add(Document(document));
            peakGlobalReferences = Math.Max(peakGlobalReferences, Java.Interop.JniEnvironment.Runtime.GlobalReferenceCount);
        }

        return documents;
    }

    /// <summary>
    /// Converts only the documents <c>DocumentChanges</c> says were added or modified, as an app that keeps its own list
    /// does. The indexes say what kind each change is (no old index: added; no new one: removed), so the Java enum isn't
    /// read, which would cost another call and peer per change.
    /// </summary>
    public static void ApplyChanges(QuerySnapshot snapshot, ChangedDocuments documents, ref int peakGlobalReferences)
    {
        foreach (DocumentChange change in snapshot.DocumentChanges)
        {
            int newIndex = change.NewIndex; // -1, ChangedDocuments.None, when there is none, as is OldIndex
            documents.Apply(change.OldIndex, newIndex,
                newIndex == ChangedDocuments.None ? null : Document(change.Document));
            peakGlobalReferences = Math.Max(peakGlobalReferences, Java.Interop.JniEnvironment.Runtime.GlobalReferenceCount);
        }
    }

    public static PlainDocument Document(DocumentSnapshot snapshot) =>
        new(snapshot.Reference.Path, Fields(snapshot.Data));

    // The binding returns the top-level map as a JavaDictionary; its enumerator walks keySet() and calls get() per
    // key, as an ordinary app's foreach does, and as every published peered run measured. (Round six routed it
    // through Map's entrySet() walk instead, which no run ever measured: on this toolchain each entry comes back as a
    // plain Java.Lang.Object, so the walk threw, and with JavaCast it crashed the process at 500+ documents.)
    // It has the defect PeeredConversion.Fields works around, and keeps it, because it is the code the published runs
    // measured and the code an app would have. A peered run that dies in JavaSet.Iterator died of that: run it again.
    private static Dictionary<string, object?> Fields(IDictionary<string, Java.Lang.Object>? data)
    {
        if (data is null)
            return [];

        var fields = new Dictionary<string, object?>(data.Count, StringComparer.Ordinal);
        foreach (KeyValuePair<string, Java.Lang.Object> pair in data)
            fields[pair.Key] = From(pair.Value);
        return fields;
    }

    // The binding hands a nested list or map over either as a Java collection or as its own .NET wrapper of one, and
    // a wrapper's items as .NET primitives, so both shapes are read.
    private static object? From(object? value) => value switch
    {
        null => null,
        Java.Lang.Boolean flag => flag.BooleanValue(),
        bool flag => flag,
        Java.Lang.Long number => number.LongValue(),
        long number => number,
        Java.Lang.Double number => number.DoubleValue(),
        double number => number,
        Java.Lang.String text => text.ToString(),
        string text => text,
        Firebase.Timestamp time => new PlainTimestamp(time.Seconds, time.Nanoseconds),
        DocumentReference reference => new PlainReference(reference.Path),
        Blob blob => blob.ToBytes(),
        Java.Util.IList list => List(list),
        Java.Util.IMap map => Map(map),
        System.Collections.IList list => list.Cast<object?>().Select(From).ToList(),
        System.Collections.IDictionary map => map.Cast<System.Collections.DictionaryEntry>().ToDictionary(
            static entry => entry.Key.ToString() ?? throw new InvalidOperationException("A Firestore map has a null key."),
            static entry => From(entry.Value),
            StringComparer.Ordinal),
        Java.Lang.Object other => throw new NotSupportedException($"Unexpected Java value {other.Class.Name}."),
        _ => throw new NotSupportedException($"Unexpected .NET value {value.GetType().Name}."),
    };

    private static List<object?> List(Java.Util.IList list)
    {
        int size = list.Size();
        var items = new List<object?>(size);
        for (int index = 0; index < size; index++)
            items.Add(From(list.Get(index)));
        return items;
    }

    // One walk over entrySet(), as an app written for speed would do it: each entry yields its key and value, with no
    // second lookup per key. (Step 1's first runs used keySet() plus a get() per key, which cost a Java string and a
    // hash lookup per entry; results/android-peered/FINDINGS.md says which numbers predate the change.)
    // The set's enumerator hands each java.util.HashMap$Node over as a plain Java.Lang.Object (the binding has no
    // type for it), so a C# cast to IMapEntry throws InvalidCastException; JavaCast wraps it in the interface's invoker,
    // as an app has to. That makes a second peer, with its own global reference, for every entry; the plain one is
    // disposed at once. Only a java.util.Map value reaches this (the binding hands Firestore's nested maps over as
    // .NET dictionaries, read by From's IDictionary branch), so it is off the measured path.
    private static Dictionary<string, object?> Map(Java.Util.IMap map)
    {
        var entries = new Dictionary<string, object?>(map.Size(), StringComparer.Ordinal);
        foreach (Java.Lang.Object item in map.EntrySet())
        {
            Java.Util.IMapEntry entry;
            if (item is Java.Util.IMapEntry typed)
            {
                entry = typed;
            }
            else
            {
                entry = global::Android.Runtime.Extensions.JavaCast<Java.Util.IMapEntry>(item);
                item.Dispose();
            }

            entries[entry.Key?.ToString() ?? throw new InvalidOperationException("A Firestore map has a null key.")] = From(entry.Value);
        }

        return entries;
    }
}
