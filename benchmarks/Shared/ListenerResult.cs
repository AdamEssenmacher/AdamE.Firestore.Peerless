namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// The result the stress run and the lifecycle check listen to, and what it must hold at each version. A changes-only
/// frame carries the documents that changed and leaves .NET to put them into the result it keeps, so a listener of
/// one document says little about it: here the result is a hundred documents, each version writes another one of them,
/// and every callback's whole result is checked.
/// </summary>
/// <remarks>
/// Version 1 is the seed. Each later version <c>v</c> is one write, of the document at <see cref="Index"/>, setting
/// its <c>version</c> to <c>v</c>. Writes follow one another and Firestore's snapshots are consistent, so the newest
/// version in a result says what every other document in it must hold: a change that was lost, put on the wrong
/// document or applied to a result older than its base shows in the first callback that has it.
/// </remarks>
internal static class ListenerResult
{
    public const int Documents = 100;

    /// <summary>The document that <paramref name="version"/> writes. scripts/listener_lifecycle.py has the same rule.</summary>
    public static int Index(long version) => (int)(version % Documents);

    /// <summary>
    /// The version a result is at. Throws <see cref="InvalidDataException"/> unless it holds every document, in order,
    /// as that version left it.
    /// </summary>
    public static long Version(IReadOnlyList<(string Id, string Name, long Version)> result)
    {
        if (result.Count != Documents)
            throw new InvalidDataException($"The result has {result.Count} documents, not {Documents}.");
        long newest = result.Max(document => document.Version);
        long[] expected = new long[Documents];
        Array.Fill(expected, 1);
        for (long version = Math.Max(2, newest - Documents + 1); version <= newest; version++)
            expected[Index(version)] = version;
        for (int index = 0; index < Documents; index++)
        {
            var document = (BenchmarkPlan.DocumentId(index), $"Item {index:D5}", expected[index]);
            if (result[index] != document)
                throw new InvalidDataException($"At version {newest}, document {index} is {result[index]}, not {document}.");
        }

        return newest;
    }

    /// <summary>The run file's <c>listenerResult:</c> line for the harness named <paramref name="label"/>.</summary>
    public static string Describe(string label) => $"{label}: {Documents} documents, all checked in every callback";
}
