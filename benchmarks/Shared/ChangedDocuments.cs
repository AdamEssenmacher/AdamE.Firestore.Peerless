namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// The list an app keeps when it reads only <c>DocumentChanges</c>: each change is applied in order, by the indexes the
/// SDK gives, so only changed documents are converted. The list is the listener's own and is updated in place.
/// </summary>
internal sealed class ChangedDocuments
{
    /// <summary>The index each platform's sampler passes when a change has no old (added) or new (removed) position.</summary>
    public const int None = -1;

    private readonly List<PlainDocument> documents = [];

    public List<PlainDocument> Documents => documents;

    public int Added { get; private set; }

    public int Removed { get; private set; }

    public int Moved { get; private set; }

    public int Replaced { get; private set; }

    /// <summary>Applies one change; <paramref name="document"/> is the converted document, or null for a removal.</summary>
    public void Apply(int oldIndex, int newIndex, PlainDocument? document)
    {
        if (newIndex == None)
        {
            documents.RemoveAt(oldIndex);
            Removed++;
            return;
        }

        ArgumentNullException.ThrowIfNull(document);
        if (oldIndex == None)
        {
            documents.Insert(newIndex, document);
            Added++;
        }
        else if (oldIndex == newIndex)
        {
            documents[newIndex] = document;
            Replaced++;
        }
        else
        {
            documents.RemoveAt(oldIndex);
            documents.Insert(newIndex, document);
            Moved++;
        }
    }

    /// <summary>Describes the first difference from a full conversion of the same snapshot, order included, or null.</summary>
    public string? Difference(List<PlainDocument> full)
    {
        if (documents.Count != full.Count)
            return $"{documents.Count} documents held, {full.Count} in the snapshot";
        for (int index = 0; index < full.Count; index++)
        {
            if (documents[index].Path != full[index].Path)
                return $"[{index}]: {documents[index].Path} held, {full[index].Path} in the snapshot";
            if (PlainModel.Difference(full[index].Fields, documents[index].Fields, full[index].Path) is { } difference)
                return difference;
        }

        return null;
    }
}

/// <summary>
/// The scenario every changes check runs on real snapshots before its mode is measured: a query ordered by version
/// (descending) and limited to five of ten documents, so updates make documents enter, leave, move and change in place.
/// What listens, and what it compares after each snapshot, is the caller's.
/// </summary>
internal static class ChangedDocumentsScenario
{
    public const string Collection = "verify-changes";
    public const int Limit = 5;
    private const int Seeded = 10;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);

    // Document, then its new version. The seeds are all version 1, so ties put doc-9 to doc-5 in the query first:
    // doc-0 enters at the top and doc-5 leaves, doc-9 moves above doc-0, then doc-9 changes where it is.
    private static readonly (int Document, long Version)[] Updates = [(0, 2), (9, 3), (9, 4)];

    /// <summary>
    /// Seeds the collection, listens, makes the updates one at a time, each after the one before has arrived, and
    /// returns how many snapshots were reported. <paramref name="listen"/> registers the caller's listener on the
    /// query; after each snapshot it calls back, on the callback thread, with what it found wrong, or null.
    /// <paramref name="holds"/> is asked from inside that call whether the listener's result now has
    /// <see cref="Limit"/> documents and, when a path is given, that document at that version.
    /// </summary>
    /// <exception cref="BenchmarkCheckException">
    /// The listener reported something wrong. The message starts with <paramref name="check"/>, the check's name.
    /// </exception>
    public static async Task<int> RunAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, string check, Func<Action<string?>, Task<IDisposable>> listen,
        Func<string?, long, bool> holds)
        where TSample : IBenchmarkSample
    {
        await BenchmarkPhases.SeedAsync(platform, Collection, Seeded).ConfigureAwait(false);
        var gate = new object();
        string? failure = null;
        int snapshots = 0;
        string? path = null;
        long version = 0;
        var arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        void Received(string? error)
        {
            lock (gate)
            {
                snapshots++;
                failure ??= error;
                if (failure is not null || holds(path, version))
                    arrived.TrySetResult();
            }
        }

        async Task WaitAsync()
        {
            Task reached;
            lock (gate)
                reached = arrived.Task;
            await reached.WaitAsync(Timeout).ConfigureAwait(false);
            lock (gate)
            {
                if (failure is not null)
                    throw new BenchmarkCheckException($"{check}: {failure.ReplaceLineEndings(" | ")}");
            }
        }

        using (await listen(Received).ConfigureAwait(false))
        {
            await WaitAsync().ConfigureAwait(false);
            foreach ((int document, long next) in Updates)
            {
                lock (gate)
                {
                    path = $"{Collection}/{BenchmarkPlan.DocumentId(document)}";
                    version = next;
                    arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                }

                await platform.PrepareUpdate(Collection, BenchmarkPlan.DocumentId(document), next)().ConfigureAwait(false);
                await WaitAsync().ConfigureAwait(false);
            }
        }

        lock (gate)
            return snapshots;
    }
}

/// <summary>
/// Checks the ordinary changes-only listener with <see cref="ChangedDocumentsScenario"/>: after every snapshot the
/// sampler compares the list it keeps with a full conversion.
/// </summary>
internal static class ChangedDocumentsCheck
{
    public const string Collection = ChangedDocumentsScenario.Collection;
    public const int Limit = ChangedDocumentsScenario.Limit;

    /// <summary>
    /// Runs the check and returns its verdict. <paramref name="listen"/> registers a comparing sampler on the query and
    /// calls back on the callback thread, after each snapshot, with the sample's error.
    /// </summary>
    public static async Task<string> RunAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, Func<ChangedDocuments, Action<string?>, IDisposable> listen)
        where TSample : IBenchmarkSample
    {
        var changes = new ChangedDocuments();
        int snapshots = await ChangedDocumentsScenario.RunAsync(
            platform,
            "verifyChanges",
            received => Task.FromResult(listen(changes, received)),
            (path, version) => changes.Documents.Count == Limit && (path is null || changes.Documents.Any(held =>
                held.Path == path && held.Fields["version"] is long current && current == version))).ConfigureAwait(false);

        string counts = $"{snapshots} snapshots; {changes.Added} added, {changes.Removed} removed, "
            + $"{changes.Moved} moved, {changes.Replaced} replaced";
        // A check that never saw one of the cases would prove less than it says.
        if (changes.Removed == 0 || changes.Moved == 0 || changes.Replaced == 0)
            throw new BenchmarkCheckException($"verifyChanges: not every kind of change was seen ({counts})");
        return $"same as a full conversion ({counts})";
    }
}
