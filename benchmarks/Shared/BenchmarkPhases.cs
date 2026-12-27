using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>What the phases need to know about one measured callback; each platform records the rest itself.</summary>
internal interface IBenchmarkSample
{
    /// <summary>How many documents the snapshot held once converted.</summary>
    int Documents { get; }

    /// <summary>Set when the listener reported an error, or the conversion failed.</summary>
    string? Error { get; }

    /// <summary><see cref="Stopwatch.GetTimestamp"/> when the snapshot was fully converted.</summary>
    long DoneTimestamp { get; }

    /// <summary>
    /// Set when no callback ran: Peerless applied a frame the app is not shown to the result it keeps. Such a sample
    /// is never a snapshot the phases wait for; it is recorded under the kind <c>not-raised</c>.
    /// </summary>
    bool NotRaised { get; }
}

/// <summary>A run's own correctness check failed: the run stops and is recorded as failed, never as a result.</summary>
internal sealed class BenchmarkCheckException(string message) : Exception(message);

/// <summary>How much a run does. The defaults are what every committed run uses.</summary>
internal sealed record BenchmarkPlan(int[] Sizes, int UpdatesPerSize, int SingleDocumentUpdates)
{
    // A run without updates would still complete, with no update rows to compare, so a count must be positive.
    public int UpdatesPerSize { get; } = UpdatesPerSize > 0
        ? UpdatesPerSize
        : throw new ArgumentException($"Updates per size must be positive: {UpdatesPerSize}.");

    public int SingleDocumentUpdates { get; } = SingleDocumentUpdates > 0
        ? SingleDocumentUpdates
        : throw new ArgumentException($"Single-document updates must be positive: {SingleDocumentUpdates}.");

    public const string ProjectId = "demo-peerless";
    public const int WarmupSize = 10;
    public const int WarmupUpdates = 3;
    public const int SeedBatchSize = 400;

    public static readonly int[] DefaultSizes = [10, 100, 500, 1000];
    public const int DefaultUpdatesPerSize = 20;
    public const int DefaultSingleDocumentUpdates = 50;

    public static string DocumentId(int index) => $"doc-{index:D5}";

    /// <summary>
    /// Parses <c>10,100</c> (spaces around a size are allowed). Each size must be a positive whole number (updates pick
    /// a document modulo it) and appear once (each size has its own collection and settle points).
    /// </summary>
    public static int[]? ParseSizes(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        int[] sizes = text.Split(',', StringSplitOptions.TrimEntries).Select(part =>
                int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int size) && size > 0
                    ? size
                    : throw new ArgumentException(
                        $"Sizes must be positive whole numbers separated by commas; got '{text}'."))
            .ToArray();
        if (sizes.Distinct().Count() != sizes.Length)
            throw new ArgumentException($"Sizes must not repeat: '{text}'.");
        return sizes;
    }
}

/// <summary>One platform's binding, as the phases drive it.</summary>
internal interface IBenchmarkPlatform<TSample>
    where TSample : IBenchmarkSample
{
    /// <summary>
    /// Writes <see cref="SeedSpec.Document"/> for indexes [start, start + count) in one batch, outside the measured
    /// instance (<see cref="EmulatorWriter"/>).
    /// </summary>
    Task SeedBatchAsync(string collection, int start, int count);

    /// <summary>Writes <see cref="SeedSpec.EveryKind"/> as one document, outside the measured instance.</summary>
    Task SeedEveryKindAsync(string collection, string documentId);

    /// <summary>
    /// Starts listening to a whole collection through the measured instance. <c>Latest</c> returns the listener's most
    /// recent conversion, which the phase keeps alive through the after-remove settle, as an app's view model would.
    /// </summary>
    (IDisposable Registration, ChannelReader<TSample> Samples, Func<object?> Latest) ListenToCollection(string collection);

    /// <summary>Starts listening to one document through the measured instance; <c>Latest</c> as for a collection.</summary>
    (IDisposable Registration, ChannelReader<TSample> Samples, Func<object?> Latest) ListenToDocument(
        string collection, string documentId);

    /// <summary>
    /// Prepares setting <c>version</c> and <c>updatedAt</c> (now) on one document, outside the measured instance:
    /// builds the request, and returns the write itself. The phases take the write→callback timestamp between the two, so
    /// building the request isn't counted as latency.
    /// </summary>
    Func<Task> PrepareUpdate(string collection, string documentId, long version);

    /// <summary>Forces collection on both sides of the bridge, then records the settled reference counts.</summary>
    Task SettleAsync(string phase, int size, string point);

    /// <summary>Right after an initial snapshot, before settling: a chance to record unsettled state.</summary>
    void Unsettled(string phase, int size, string point);

    /// <summary>
    /// Records one sample. <paramref name="writeToDoneMilliseconds"/> (updates only) runs from the write to the snapshot
    /// fully converted, in every mode, so modes and platforms measure to the same place.
    /// </summary>
    void Record(string phase, int size, int sequence, string kind, TSample sample, double? writeToDoneMilliseconds);

    void Report(string message);
}

/// <summary>
/// What the opt-in bulk-change phase (<see cref="BenchmarkPhases.RunBulkAsync"/>) needs besides the usual phases'
/// platform. Only a platform that runs that phase implements it.
/// </summary>
internal interface IBulkChangePlatform<TSample> : IBenchmarkPlatform<TSample>
    where TSample : IBenchmarkSample
{
    /// <summary>
    /// As <see cref="IBenchmarkPlatform{TSample}.PrepareUpdate"/> for many documents in one commit, so the listener
    /// sees them all change in one snapshot (<see cref="EmulatorWriter.PrepareUpdates"/>).
    /// </summary>
    Func<Task> PrepareBulkUpdate(string collection, IReadOnlyList<string> documentIds, long version);

    /// <summary>
    /// Called once a bulk update's callback has been recorded, outside anything measured, with the sample and the
    /// listener's latest conversion. Checks that all <paramref name="changed"/> documents arrived in that one
    /// callback (each is at <paramref name="version"/>), and in the way the mode should deliver that many, and writes
    /// how they arrived to the run file.
    /// </summary>
    /// <exception cref="BenchmarkCheckException">
    /// The commit did not arrive as one snapshot, or not in the form the row's mode is there to measure.
    /// </exception>
    void BulkArrived(int size, string kind, int sequence, int changed, long version, TSample sample, object? latest);
}

/// <summary>
/// The phases every platform runs, with the same sizes, updates and settle points: a 10-document warm-up, then each
/// collection size (initial snapshot plus single-document updates), then one document listener updated repeatedly.
/// Settle points: before listening, after the initial snapshot, after every quarter of the updates, after removal.
/// </summary>
internal static class BenchmarkPhases
{
    private static readonly TimeSpan SnapshotTimeout = TimeSpan.FromSeconds(60);

    /// <summary>Which of a phase's <paramref name="size"/> documents its update number <paramref name="update"/> (from 1) changes.</summary>
    public static int UpdatedIndex(int update, int size) => (update * 7) % size;

    /// <summary>The <c>version</c> that update gives its document. Every document is seeded at version 1.</summary>
    public static long UpdatedVersion(int update) => update + 1;

    public static async Task RunAsync<TSample>(IBenchmarkPlatform<TSample> platform, BenchmarkPlan plan)
        where TSample : IBenchmarkSample
    {
        await PhaseAsync(platform, "warmup", BenchmarkPlan.WarmupSize, BenchmarkPlan.WarmupUpdates, singleDocument: false)
            .ConfigureAwait(false);
        foreach (int size in plan.Sizes)
            await PhaseAsync(platform, "query", size, plan.UpdatesPerSize, singleDocument: false).ConfigureAwait(false);
        await PhaseAsync(platform, "document", 1, plan.SingleDocumentUpdates, singleDocument: true).ConfigureAwait(false);
    }

    /// <summary>The bulk-change phase's name in the result files.</summary>
    public const string BulkPhase = "bulk";

    /// <summary>The size of the query the bulk-change phase listens to.</summary>
    public const int BulkSize = 1000;

    /// <summary>
    /// How many of the <see cref="BulkSize"/> documents one commit changes, case by case, in this order: a quarter,
    /// three quarters and all. More than half is where Peerless's changes-only frames start to back off (after
    /// such a snapshot the next few are sent in full, without asking Firestore what changed), so the first case
    /// never does and the other two do. The query has no order or limit, so every change is a document modified
    /// where it is: nothing is added, removed or moved.
    /// </summary>
    public static readonly int[] BulkChanged = [250, 750, 1000];

    /// <summary>
    /// An extra phase no run has unless it asks: a <see cref="BulkSize"/>-document query where one commit changes
    /// many documents at once, so the listener gets one snapshot with that many changes. Each
    /// <see cref="BulkChanged"/> case is repeated <paramref name="updatesPerCase"/> times and recorded under the kind
    /// <c>update-N</c>, N being the number changed. Settle points: before listening, after the initial snapshot, after
    /// every quarter of each case's updates and after its last, after removal.
    /// </summary>
    public static Task RunBulkAsync<TSample>(IBulkChangePlatform<TSample> platform, int updatesPerCase)
        where TSample : IBenchmarkSample =>
        PhaseAsync(platform, BulkPhase, BulkSize, singleDocument: false, async (collection, samples, latest) =>
        {
            // The usual phases' cadence (UpdatesAsync), counted within each case: what a callback costs depends on
            // how many came since the last settle, so a case settled only at its end would give a figure that grows
            // with the number of updates asked for.
            int settleEvery = Math.Max(1, updatesPerCase / 4);
            int sequence = 0;
            foreach (int changed in BulkChanged)
            {
                string kind = $"update-{changed}";
                for (int update = 1; update <= updatesPerCase; update++)
                {
                    sequence++;
                    platform.Report($"{BulkPhase} {BulkSize}: {kind} {update}/{updatesPerCase}");
                    // Spread evenly over the result, and a different set each time. Each commit has its own version,
                    // which is how BulkArrived tells its documents from the rest.
                    long version = sequence + 1;
                    string[] documentIds = [.. Enumerable.Range(0, changed).Select(index =>
                        BenchmarkPlan.DocumentId((int)(((long)index * BulkSize / changed + update) % BulkSize)))];
                    Func<Task> write = platform.PrepareBulkUpdate(collection, documentIds, version);
                    long written = Stopwatch.GetTimestamp();
                    await write().ConfigureAwait(false);
                    TSample sample = await NextAsync(platform, BulkPhase, BulkSize, samples, BulkSize).ConfigureAwait(false);
                    double latency = Stopwatch.GetElapsedTime(written, sample.DoneTimestamp).TotalMilliseconds;
                    platform.Record(BulkPhase, BulkSize, sequence, kind, sample, latency);
                    platform.BulkArrived(BulkSize, kind, sequence, changed, version, sample, latest());
                    NoMoreSnapshots(samples, kind, sequence);
                    // After a case's last update too, so every case starts from a settle point, as the first does.
                    if (update % settleEvery == 0 || update == updatesPerCase)
                    {
                        await platform.SettleAsync(BulkPhase, BulkSize, $"after-update-{sequence}").ConfigureAwait(false);
                        NoMoreSnapshots(samples, kind, sequence);
                    }
                }
            }
        });

    // BulkArrived looks at what the listener holds a moment after the measured callback. Had the commit come as two
    // snapshots and the second landed in that moment, the listener would hold all of it and the check would pass on
    // a callback that converted only part. The second snapshot's sample is then waiting here, or is about to be: in
    // that case it is taken for the next update's, whose own check fails on it, or it is found after the settle.
    private static void NoMoreSnapshots<TSample>(ChannelReader<TSample> samples, string kind, int sequence)
        where TSample : IBenchmarkSample
    {
        if (samples.TryRead(out _))
        {
            throw new BenchmarkCheckException(
                $"bulk: {kind} {sequence}: another snapshot arrived after the one measured, so the commit did not arrive as one snapshot");
        }
    }

    public static async Task SeedAsync<TSample>(IBenchmarkPlatform<TSample> platform, string collection, int size)
        where TSample : IBenchmarkSample
    {
        for (int start = 0; start < size; start += BenchmarkPlan.SeedBatchSize)
            await platform.SeedBatchAsync(collection, start, Math.Min(BenchmarkPlan.SeedBatchSize, size - start)).ConfigureAwait(false);
    }

    /// <summary>The verify check's documents: <see cref="SeedSpec.Document"/> for these indexes, plus the every-kind one.</summary>
    public const int VerifyDocuments = 10;

    public const string EveryKindDocumentId = "every-kind";

    /// <summary>
    /// Seeds the verify check's collection: <see cref="VerifyDocuments"/> documents the way every phase seeds them
    /// (<see cref="SeedAsync"/>), then the every-kind document.
    /// </summary>
    public static async Task SeedVerifyAsync<TSample>(IBenchmarkPlatform<TSample> platform, string collection)
        where TSample : IBenchmarkSample
    {
        await SeedAsync(platform, collection, VerifyDocuments).ConfigureAwait(false);
        await platform.SeedEveryKindAsync(collection, EveryKindDocumentId).ConfigureAwait(false);
    }

    /// <summary>What <see cref="SeedVerifyAsync"/> wrote, by document path (<c>collection/id</c>).</summary>
    public static Dictionary<string, Dictionary<string, object?>> VerifyExpected(string collection)
    {
        var expected = new Dictionary<string, Dictionary<string, object?>>(StringComparer.Ordinal);
        for (int index = 0; index < VerifyDocuments; index++)
            expected[$"{collection}/{BenchmarkPlan.DocumentId(index)}"] = SeedSpec.Document(index);
        expected[$"{collection}/{EveryKindDocumentId}"] = SeedSpec.EveryKind();
        return expected;
    }

    private static Task PhaseAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, string phase, int size, int updates, bool singleDocument)
        where TSample : IBenchmarkSample =>
        PhaseAsync(platform, phase, size, singleDocument, (collection, samples, _) =>
            UpdatesAsync(platform, phase, size, updates, samples, collection, size));

    // One phase: seed, listen (to the whole collection, or to its first document), take the initial snapshot and the
    // updates, then remove the listener. Every phase shares it so they record the same points. The updates are given
    // the phase's collection, the listener's samples and its latest conversion.
    private static async Task PhaseAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, string phase, int size, bool singleDocument,
        Func<string, ChannelReader<TSample>, Func<object?>, Task> updates)
        where TSample : IBenchmarkSample
    {
        string collection = $"{phase}-{size}";
        platform.Report($"{phase} {size}: seeding");
        await SeedAsync(platform, collection, size).ConfigureAwait(false);
        await platform.SettleAsync(phase, size, "before-listen").ConfigureAwait(false);

        object? latest = await ListenAsync(platform, phase, collection, size, singleDocument, updates).ConfigureAwait(false);

        // The registration is disposed by now, so this settle counts only what the listener left behind. It runs before
        // the KeepAlive, so the last conversion stays alive through it, as an app's view model would keep it.
        await platform.SettleAsync(phase, size, "after-remove").ConfigureAwait(false);
        GC.KeepAlive(latest);
    }

    private static async Task<object?> ListenAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, string phase, string collection, int size, bool singleDocument,
        Func<string, ChannelReader<TSample>, Func<object?>, Task> updates)
        where TSample : IBenchmarkSample
    {
        platform.Report($"{phase} {size}: listening");
        (IDisposable registration, ChannelReader<TSample> samples, Func<object?> latest) = singleDocument
            ? platform.ListenToDocument(collection, BenchmarkPlan.DocumentId(0))
            : platform.ListenToCollection(collection);
        using (registration)
        {
            TSample initial = await NextAsync(platform, phase, size, samples, size).ConfigureAwait(false);
            platform.Record(phase, size, 0, "initial", initial, writeToDoneMilliseconds: null);
            platform.Unsettled(phase, size, "after-initial-unsettled");
            await platform.SettleAsync(phase, size, "after-initial").ConfigureAwait(false);

            await updates(collection, samples, latest).ConfigureAwait(false);
        }

        return latest();
    }

    // Each update changes one document from outside the measured instance, so the listener sees exactly one
    // server-driven snapshot.
    private static async Task UpdatesAsync<TSample>(
        IBenchmarkPlatform<TSample> platform,
        string phase,
        int size,
        int updates,
        ChannelReader<TSample> samples,
        string collection,
        int expected)
        where TSample : IBenchmarkSample
    {
        int settleEvery = Math.Max(1, updates / 4);
        for (int update = 1; update <= updates; update++)
        {
            platform.Report($"{phase} {size}: update {update}/{updates}");
            Func<Task> write = platform.PrepareUpdate(
                collection, BenchmarkPlan.DocumentId(UpdatedIndex(update, size)), UpdatedVersion(update));
            long written = Stopwatch.GetTimestamp();
            await write().ConfigureAwait(false);
            TSample sample = await NextAsync(platform, phase, size, samples, expected).ConfigureAwait(false);
            // Ends when the snapshot is fully converted: Peerless has no earlier .NET point (its callback entry comes
            // after encoding), so every mode measures to the same place.
            double latency = Stopwatch.GetElapsedTime(written, sample.DoneTimestamp).TotalMilliseconds;
            platform.Record(phase, size, update, "update", sample, latency);
            if (update % settleEvery == 0)
                await platform.SettleAsync(phase, size, $"after-update-{update}").ConfigureAwait(false);
        }
    }

    // Skips snapshots that are not yet the whole collection (for example a partial one from cache, or a missing
    // document), but records them as "partial" under the phase and size they came from. A frame the app was not
    // shown is skipped too, and recorded as "not-raised".
    private static async Task<TSample> NextAsync<TSample>(
        IBenchmarkPlatform<TSample> platform, string phase, int size, ChannelReader<TSample> samples, int expectedDocuments)
        where TSample : IBenchmarkSample
    {
        using var timeout = new CancellationTokenSource(SnapshotTimeout);
        while (true)
        {
            TSample sample = await samples.ReadAsync(timeout.Token).ConfigureAwait(false);
            if (sample.Error is not null)
                throw new InvalidOperationException($"Listener failed: {sample.Error}");
            if (sample.NotRaised)
            {
                // No callback ran, so it is nobody's snapshot. These phases write from outside the measured
                // instance, where the shim has no such frame to send; one that comes all the same has its own row.
                platform.Record(phase, size, -1, "not-raised", sample, writeToDoneMilliseconds: null);
                continue;
            }

            if (sample.Documents == expectedDocuments)
                return sample;
            platform.Record(phase, size, -1, "partial", sample, writeToDoneMilliseconds: null);
        }
    }
}
