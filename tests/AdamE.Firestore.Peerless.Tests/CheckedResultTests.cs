using AdamE.Firestore.Peerless.Benchmarks;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class CheckedResultTests
{
    [Fact]
    public void A_correct_result_gives_its_version()
    {
        Assert.Equal((1L, null), Check(Seeded()));
        Assert.Equal((-1L, null), Check([], fromCache: true));
    }

    [Fact]
    public void A_wrong_result_is_reported_and_never_escapes_the_callback()
    {
        Assert.Contains("0 documents", Fault([]));
        Assert.Contains("99 documents", Fault(Seeded()[1..], fromCache: true));

        FirestoreDocument[] result = Seeded();
        (result[4], result[5]) = (result[5], result[4]);
        Assert.Contains("document 4 is (doc-00005", Fault(result));
    }

    [Fact]
    public void A_field_that_is_missing_or_of_another_kind_is_reported_with_its_document()
    {
        FirestoreDocument[] result = Seeded();
        result[7] = Document(7, ("name", FirestoreValue.FromString("Item 00007")));
        Assert.StartsWith("stress/doc-00007: ", Fault(result));

        result[7] = Document(7, ("name", FirestoreValue.FromString("Item 00007")), ("version", FirestoreValue.FromDouble(1)));
        Assert.StartsWith("stress/doc-00007: ", Fault(result));
    }

    private static FirestoreDocument[] Seeded() => [.. Enumerable.Range(0, ListenerResult.Documents).Select(index =>
        Document(index, ("name", FirestoreValue.FromString($"Item {index:D5}")), ("version", FirestoreValue.FromInteger(1))))];

    private static FirestoreDocument Document(int index, params (string Name, FirestoreValue Value)[] fields) =>
        new($"stress/doc-{index:D5}", exists: true, default,
            new FirestoreMap(fields.Select(field => KeyValuePair.Create(field.Name, field.Value))));

    private static string Fault(FirestoreDocument[] documents, bool fromCache = false)
    {
        (long? version, Exception? error) = Check(documents, fromCache);
        Assert.Null(version);
        return Assert.IsType<InvalidDataException>(error).Message;
    }

    private static (long? Version, Exception? Error) Check(FirestoreDocument[] documents, bool fromCache = false)
    {
        long? version = null;
        Exception? error = null;
        CheckedResult.Version(value => version = value, wrong => error = wrong)(
            new FirestoreQuerySnapshot(new FirestoreSnapshotMetadata(fromCache, false), documents));
        return (version, error);
    }
}
