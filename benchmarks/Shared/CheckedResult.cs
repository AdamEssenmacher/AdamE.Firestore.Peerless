namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>Reads and checks the snapshots of <see cref="ListenerResult"/> that Peerless delivers.</summary>
internal static class CheckedResult
{
    /// <summary>
    /// A callback for the stress run's and the lifecycle check's listeners: gives <paramref name="frame"/> the version
    /// of a result that holds exactly what <see cref="ListenerResult"/> says, -1 for the empty cached one a first
    /// listener can start with, and <paramref name="error"/> anything else.
    /// </summary>
    public static Action<FirestoreQuerySnapshot> Version(Action<long> frame, Action<Exception> error) => snapshot =>
    {
        long version = -1;
        if (snapshot.Documents.Count != 0 || !snapshot.Metadata.IsFromCache)
        {
            try
            {
                version = ListenerResult.Version([.. snapshot.Documents.Select(Row)]);
            }
            catch (InvalidDataException wrong)
            {
                error(wrong);
                return;
            }
        }

        frame(version);
    };

    /// <summary>
    /// A document of <see cref="ListenerResult"/>. A field that is missing or of another kind makes a wrong result as
    /// well: left to escape a listener's callback, its exception would end the app before the run file says why.
    /// </summary>
    private static (string Id, string Name, long Version) Row(FirestoreDocument document)
    {
        try
        {
            return (document.Id, document.Fields["name"].AsString(), document.Fields["version"].AsInteger());
        }
        catch (Exception wrong) when (wrong is KeyNotFoundException or InvalidOperationException)
        {
            throw new InvalidDataException($"{document.Path}: {wrong.Message}", wrong);
        }
    }
}
