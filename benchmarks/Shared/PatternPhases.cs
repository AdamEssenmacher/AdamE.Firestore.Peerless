using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Peerless with a frame state only: the listener's own totals (<c>QueryFrameState</c>) once this callback's frame
/// was applied. Never written to the samples file; the runner checks and notes them.
/// </summary>
/// <param name="Full">Full frames applied so far.</param>
/// <param name="Changes">Changes-only frames applied so far, the ones the app was not shown included.</param>
/// <param name="Applied">Changes those frames have listed so far: documents added, removed, moved or replaced.</param>
/// <param name="NotRaised">Of <paramref name="Changes"/>, the frames the app was not shown.</param>
internal readonly record struct FrameCounts(long Full, long Changes, long Applied, long NotRaised = 0);

/// <summary>
/// One snapshot of a query's view as a listener registered with metadata changes saw it, which is every snapshot the
/// view makes. The pattern phases register one through the ordinary binding beside the measured listener, and it reads
/// nothing but this.
/// </summary>
internal readonly record struct ViewEvent(int Size, bool Pending, bool FromCache, string? Error = null);

/// <summary>What the pattern phases need to know about a measured callback besides <see cref="IBenchmarkSample"/>.</summary>
internal interface IPatternSample : IBenchmarkSample
{
    /// <summary>The listener's frame totals after this callback, when it asked for changes-only frames.</summary>
    FrameCounts? Frames { get; }

    /// <summary>The frame's size, for a Peerless listener.</summary>
    int? FrameBytes { get; }
}

/// <summary>
/// CPU time the harness's own work has taken of the callback thread in a pattern phase, so that a step's figure can
/// leave it out: counting what a snapshot held, building and publishing its sample, and the listener that watches the
/// view. Everything a callback does after its last probe, in other words. Added to and read on that thread only.
/// </summary>
internal sealed class HarnessWork
{
    public long Nanos { get; private set; }

    /// <summary>Adds what the thread used between two readings of its CPU clock.</summary>
    public void Add(long fromNanos, long toNanos) => Nanos += toNanos - fromNanos;
}

/// <summary>What the callback thread has used so far, in milliseconds of CPU time.</summary>
/// <param name="Total">All of it.</param>
/// <param name="Harness">Of that, the harness's own work (<see cref="HarnessWork"/>).</param>
internal readonly record struct CallbackThreadCpu(double Total, double Harness);

/// <summary>A document written into the limit pattern's query: its index (<see cref="SeedSpec.Document"/>) and name.</summary>
internal readonly record struct EnteringDocument(int Index, string Name);

/// <summary>How a pattern phase's measured listener gets its snapshots, in the words the run file uses.</summary>
internal static class PatternFrames
{
    /// <summary>The ordinary binding: no frames at all.</summary>
    public const string Binding = "binding";

    /// <summary>Peerless, every snapshot a full frame.</summary>
    public const string Full = "full";

    /// <summary>Peerless with changes-only frames, backing off as the shim's rule says.</summary>
    public const string Changes = "changes";

    /// <summary>
    /// The run file's <c>queryFrames:</c> line for one Peerless listener, or for many summed: which frames it used
    /// (<paramref name="frames"/>), and how many full frames, changes-only frames the app was shown and changes-only
    /// frames it was not shown it got. Each of the last is one callback that did not run
    /// (<paramref name="skipped"/>).
    /// </summary>
    public static string Line(string label, string frames, long full, long changes, long notRaised, long skipped) =>
        $"{label}: {frames}; full {full}, changes-only {changes}, not raised {notRaised}, skipped callbacks {skipped}";
}

/// <summary>A pattern phase's two listeners on one query: the measured one, and the one that only watches the view.</summary>
/// <param name="Registration">Removes both.</param>
/// <param name="Samples">The measured listener's callbacks, and the frames it was not shown.</param>
/// <param name="Events">Every snapshot of the view, each written before the measured listener is given the same one.</param>
/// <param name="Latest">The measured listener's most recent conversion.</param>
/// <param name="Frames">One of <see cref="PatternFrames"/>: what the measured listener really uses.</param>
internal sealed record PatternListener<TSample>(
    IDisposable Registration, ChannelReader<TSample> Samples, ChannelReader<ViewEvent> Events, Func<object?> Latest,
    string Frames);

/// <summary>
/// What the opt-in pattern phases (<see cref="PatternPhases"/>) need besides the usual phases' platform.
/// </summary>
internal interface IPatternPlatform<TSample> : IBulkChangePlatform<TSample>
    where TSample : IPatternSample
{
    /// <summary>
    /// Starts two listeners on one query of <paramref name="collection"/>, both in one turn of the callback thread
    /// so no snapshot comes between them: first one through the ordinary binding with metadata changes that reads
    /// only each snapshot's size and metadata, then the measured one, registered as the run's mode does and with or
    /// without metadata changes as <paramref name="metadata"/> says. Firestore calls a query's listeners in the order
    /// they registered, so each snapshot is in <see cref="PatternListener{TSample}.Events"/> before the measured
    /// listener hears of it. The query is the whole collection, or with a <paramref name="limit"/> above zero its
    /// first that many documents ordered by <c>name</c>.
    /// </summary>
    Task<PatternListener<TSample>> ListenToPatternAsync(string collection, int limit, bool metadata);

    /// <summary>
    /// Prepares setting <c>version</c> on many documents in one batch written through the measured instance, as an
    /// app writes: the listener gets a snapshot with pending writes at once and another when the server has
    /// acknowledged them. The returned function hands the batch to the SDK, from the calling thread, and returns the
    /// task that completes when the server has acknowledged it.
    /// </summary>
    Func<Task> PrepareLocalUpdate(string collection, IReadOnlyList<string> documentIds, long version);

    /// <summary>
    /// Prepares writing documents the collection does not have yet in one commit, outside the measured instance:
    /// each is its index's <see cref="SeedSpec.Document"/> under the name given, at <paramref name="version"/>.
    /// </summary>
    Func<Task> PrepareEnter(string collection, IReadOnlyList<EnteringDocument> documents, long version);

    /// <summary>Disables or enables the measured instance's network.</summary>
    Task SetNetworkAsync(bool enabled);

    /// <summary>
    /// Takes one turn of the callback thread and returns the CPU time that thread has used so far. Everything queued
    /// on the thread before the call has run when the task completes.
    /// </summary>
    Task<CallbackThreadCpu> CallbackThreadCpuAsync();

    /// <summary>
    /// How many documents of what the listener holds are at <paramref name="version"/>: counted in the result this
    /// very callback gave where the sample has it, else in <paramref name="latest"/>. -1 when neither can say.
    /// </summary>
    int AtVersion(TSample sample, object? latest, long version);

    /// <summary>Writes a line to the run file.</summary>
    void Note(string key, string value);

    /// <summary>
    /// Writes a progress line to the log only. <see cref="IBenchmarkPlatform{TSample}.Report"/> also shows it on
    /// screen, and laying that out and drawing it is work of the callback thread, which a step's CPU figure would hold.
    /// </summary>
    void Progress(string message);
}

/// <summary>
/// Which pattern phases a run has and how much each does. No run has any unless it asks (<c>pattern</c>).
/// </summary>
/// <param name="Patterns">The phases, in the order they run.</param>
/// <param name="Size">How many documents the listened query holds.</param>
/// <param name="Changed">How many documents one step changes, case by case; null for each pattern's own cases.</param>
/// <param name="Rounds">How many times each case runs; 0 for each pattern's own number.</param>
/// <param name="Churn">The churn pattern: how many wholesale commits come before the trickle.</param>
/// <param name="Trickle">The churn pattern: how many single-document updates follow them.</param>
internal sealed record PatternPlan(
    IReadOnlyList<string> Patterns, int Size, IReadOnlyList<int>? Changed, int Rounds, int Churn, int Trickle)
{
    /// <summary>The app's own writes, heard by a listener that did not ask for metadata changes.</summary>
    public const string Local = "local";

    /// <summary>The same with metadata changes asked for, so each acknowledgement is a callback too.</summary>
    public const string LocalMetadata = "local-metadata";

    /// <summary>Commits that change most of the result, then single-document updates.</summary>
    public const string ChurnPattern = "churn";

    /// <summary>The network disabled and enabled again, then one update, without metadata changes.</summary>
    public const string Network = "network";

    /// <summary>The same with metadata changes asked for, so each change of isFromCache is a callback.</summary>
    public const string NetworkMetadata = "network-metadata";

    /// <summary>New documents that enter a query ordered by <c>name</c> and limited to its size, pushing others out.</summary>
    public const string Limit = "limit";

    public static readonly string[] Known = [Local, LocalMetadata, ChurnPattern, Network, NetworkMetadata, Limit];

    public const int DefaultSize = 1000;

    // The shim asks about commits 1, 3, 6, 11 and 16 of the churn and sends the four after 16 in full without
    // asking. A churn of 18 ends in the middle of those, so two of the trickle's updates go in full, about the average
    // over churns of every length; one of 20 would show none.
    public const int DefaultChurn = 18;
    public const int DefaultTrickle = 24;

    /// <summary>
    /// Reads the launch arguments; null when <paramref name="patterns"/> is not given. Texts are lists separated by
    /// commas; a number of 0 means the default.
    /// </summary>
    public static PatternPlan? Parse(string? patterns, int size, string? changed, int rounds, int churn, int trickle)
    {
        if (string.IsNullOrWhiteSpace(patterns))
        {
            if (size != 0 || !string.IsNullOrWhiteSpace(changed) || rounds != 0 || churn != 0 || trickle != 0)
                throw new ArgumentException("patternSize, patternChanged, patternRounds, patternChurn and patternTrickle need a pattern.");
            return null;
        }

        string[] names = patterns.Split(',', StringSplitOptions.TrimEntries);
        foreach (string name in names)
        {
            if (!Known.Contains(name))
                throw new ArgumentException($"Unknown pattern '{name}': the patterns are {string.Join(", ", Known)}.");
        }

        if (names.Distinct().Count() != names.Length)
            throw new ArgumentException($"Patterns must not repeat: '{patterns}'.");
        if (size < 0 || rounds < 0 || churn < 0 || trickle < 0)
            throw new ArgumentException("patternSize, patternRounds, patternChurn and patternTrickle must not be negative.");
        size = size == 0 ? DefaultSize : size;
        // A result of one document is sent in full after every change to it, by the shim's own rule.
        if (size < 4)
            throw new ArgumentException($"patternSize must be at least 4: {size}.");
        int[]? counts = BenchmarkPlan.ParseSizes(changed);
        if (counts is not null && counts.Any(count => count > size))
            throw new ArgumentException($"patternChanged can't change more than patternSize ({size}) documents: '{changed}'.");
        return new PatternPlan(names, size, counts, rounds, churn == 0 ? DefaultChurn : churn,
            trickle == 0 ? DefaultTrickle : trickle);
    }

    /// <summary>
    /// How many documents one step of <paramref name="pattern"/> changes, case by case. <c>patternChanged</c> sets
    /// the cases of the patterns that have them: the local writes, and the documents that enter under a limit.
    /// </summary>
    public IReadOnlyList<int> ChangedFor(string pattern) => pattern switch
    {
        Local or LocalMetadata => Changed ?? [.. new[] { 1, 50, 250, 750 }.Where(count => count <= Size)],
        Limit => Changed ?? [.. new[] { 1, 50 }.Where(count => count <= Size)],
        // Every document: nothing is more wholesale.
        ChurnPattern => [Size],
        _ => [1],
    };

    /// <summary>How many times each case of <paramref name="pattern"/> runs.</summary>
    public int RoundsFor(string pattern) => Rounds != 0 ? Rounds : pattern switch
    {
        ChurnPattern => 2,
        Network or NetworkMetadata => 5,
        _ => 10,
    };

    /// <summary>
    /// The run file's line: runs whose lines differ did different things under the same names, and the comparison
    /// scripts refuse to pool them.
    /// </summary>
    public string Describe() => string.Join("; ", Patterns.Select(pattern => pattern switch
    {
        ChurnPattern => $"{pattern}: {RoundsFor(pattern)} rounds of {Churn} commits changing {ChangedFor(pattern)[0]} "
            + $"of {Size} documents, then {Trickle} single-document updates",
        Network or NetworkMetadata => $"{pattern}: {RoundsFor(pattern)} rounds of network off, on and one update, "
            + $"{Size} documents",
        Limit => $"{pattern}: {RoundsFor(pattern)} commits each of {string.Join(", ", ChangedFor(pattern))} new documents "
            + $"that enter the first {Size} by name",
        _ => $"{pattern}: {RoundsFor(pattern)} writes each of {string.Join(", ", ChangedFor(pattern))} of {Size} documents",
    }));
}

/// <summary>
/// Extra phases no run has unless it asks: patterns of change other than one document updated from outside. Each
/// listens to one query through the run's mode, drives it step by step, and records every callback under the phase's
/// name with a kind that says which step it was. A frame the app is not shown is a sample of kind <c>not-raised</c>.
/// </summary>
/// <remarks>
/// <para>
/// A second listener, registered first and with metadata changes through the ordinary binding, hears every snapshot
/// the query's view makes and reads only its size and metadata. That is how a step knows a snapshot came for which
/// the measured listener is not called (the acknowledgement of a write, or a change of isFromCache, to a listener
/// that did not ask for metadata changes), and when the measured listener must have heard of it. It is there in every
/// mode alike, and its callback is in no sample.
/// </para>
/// <para>
/// Each step says what snapshots it must give, and the view has to give exactly those. For a listener with
/// changes-only frames the shim's rule, restated in <see cref="ChangesBackoff"/>, then says how each must arrive, and
/// a frame of another kind fails the run. The run file gets an <c>event:</c> line per snapshot of the view (what it
/// was, and how the measured listener got it) and a <c>step:</c> line per step with the CPU time the callback thread
/// used over the whole step, less the harness's own work there (<see cref="HarnessWork"/>, which the line gives apart).
/// What is left is the callbacks, the shim's work for snapshots it sent nothing for, which no sample has, and the
/// SDK's and the binding's own part in handing each snapshot to both listeners. It also holds the thread's turns the
/// driver takes, to read that clock and to see that nothing follows a snapshot the app is not shown. Those are as many
/// in every mode, whether or not the mode's listener gets a frame for such a snapshot. The comparison scripts replay
/// the <c>event:</c> lines through their own statement of the rule.
/// </para>
/// <para>
/// Settle points: before listening, after the initial snapshot, after the last step of each case
/// (<c>after-step-N</c>, N being the number of the view's last snapshot; in the churn pattern a case is one round of
/// churn and trickle), after removal. A forced collection makes the callback that follows it cheaper or dearer than
/// the rest, so there are few of them, and the comparison scripts keep the callback straight after one apart.
/// </para>
/// </remarks>
internal static class PatternPhases
{
    private static readonly TimeSpan SnapshotTimeout = TimeSpan.FromSeconds(60);

    // How long a step waits, between two turns of the callback thread, before it takes a callback that should not
    // run for one that did not.
    private static readonly TimeSpan QuietDelay = TimeSpan.FromMilliseconds(25);

    public static async Task RunAsync<TSample>(IPatternPlatform<TSample> platform, PatternPlan plan)
        where TSample : class, IPatternSample
    {
        foreach (string pattern in plan.Patterns)
        {
            await (pattern switch
            {
                PatternPlan.Local => LocalAsync(platform, plan, pattern, metadata: false),
                PatternPlan.LocalMetadata => LocalAsync(platform, plan, pattern, metadata: true),
                PatternPlan.ChurnPattern => ChurnAsync(platform, plan),
                PatternPlan.Network => NetworkAsync(platform, plan, pattern, metadata: false),
                PatternPlan.NetworkMetadata => NetworkAsync(platform, plan, pattern, metadata: true),
                _ => LimitAsync(platform, plan),
            }).ConfigureAwait(false);
        }
    }

    // The app's own writes. Each is one batch that sets `version` on some of the documents, through the measured
    // instance: the view gives a snapshot with pending writes, in which those documents changed, and when the server
    // has acknowledged the batch one without, in which only their pending state did. A listener that did not ask
    // for metadata changes is not called for the second.
    private static Task LocalAsync<TSample>(IPatternPlatform<TSample> platform, PatternPlan plan, string phase, bool metadata)
        where TSample : class, IPatternSample =>
        ListenAsync(platform, phase, plan.Size, limit: 0, metadata, async driver =>
        {
            int size = plan.Size;
            int rounds = plan.RoundsFor(phase);
            long version = 1;
            foreach (int changed in plan.ChangedFor(phase))
            {
                for (int round = 1; round <= rounds; round++)
                {
                    version++;
                    Func<Task> write = platform.PrepareLocalUpdate(driver.Collection, Spread(changed, size, round), version);
                    await driver.StepAsync($"write-{changed}", round, settle: round == rounds, write,
                        new PatternEvent($"write-{changed}", new ViewSnapshot(size, Pending: true, FromCache: false,
                            changed, Removed: 0, Structural: 0, ChangedWithoutMetadata: changed), version, changed),
                        new PatternEvent($"ack-{changed}", new ViewSnapshot(size, Pending: false, FromCache: false,
                            changed, Removed: 0, Structural: 0, ChangedWithoutMetadata: 0), version, changed))
                        .ConfigureAwait(false);
                }
            }
        });

    // Churn, then a trickle: commits from outside that each change most of the result, then updates of one
    // document. When the churn ends while the shim is backing off, the first updates of the trickle are sent in
    // full however little they hold; how many that can be is what the back-off's maximum decides. No settle point
    // comes between the two, so the first updates of the trickle are measured as an app would meet them.
    private static Task ChurnAsync<TSample>(IPatternPlatform<TSample> platform, PatternPlan plan)
        where TSample : class, IPatternSample
    {
        const string phase = PatternPlan.ChurnPattern;
        return ListenAsync(platform, phase, plan.Size, limit: 0, metadata: false, async driver =>
        {
            int size = plan.Size;
            int changed = plan.ChangedFor(phase)[0];
            long version = 1;
            int rounds = plan.RoundsFor(phase);
            for (int round = 1; round <= rounds; round++)
            {
                for (int commit = 1; commit <= plan.Churn; commit++)
                {
                    version++;
                    Func<Task> write = platform.PrepareBulkUpdate(driver.Collection, Spread(changed, size, commit), version);
                    await driver.StepAsync("churn", (round - 1) * plan.Churn + commit, settle: false, write,
                        new PatternEvent("churn", InPlace(size, changed), version, changed)).ConfigureAwait(false);
                }

                for (int update = 1; update <= plan.Trickle; update++)
                {
                    version++;
                    string documentId = BenchmarkPlan.DocumentId(BenchmarkPhases.UpdatedIndex(update, size));
                    Func<Task> write = platform.PrepareUpdate(driver.Collection, documentId, version);
                    await driver.StepAsync("trickle", (round - 1) * plan.Trickle + update, settle: update == plan.Trickle, write,
                        new PatternEvent("trickle", InPlace(size, 1), version, 1)).ConfigureAwait(false);
                }
            }
        });
    }

    // The network disabled and enabled again: the view gives a snapshot from the cache, then one from the server,
    // and in neither did a document change. A listener that did not ask for metadata changes is called for neither.
    // Then one update from outside, to show what the first change after it costs.
    private static Task NetworkAsync<TSample>(IPatternPlatform<TSample> platform, PatternPlan plan, string phase, bool metadata)
        where TSample : class, IPatternSample =>
        ListenAsync(platform, phase, plan.Size, limit: 0, metadata, async driver =>
        {
            int size = plan.Size;
            int rounds = plan.RoundsFor(phase);
            for (int round = 1; round <= rounds; round++)
            {
                await driver.StepAsync("offline", round, settle: false, () => platform.SetNetworkAsync(false),
                    new PatternEvent("offline", new ViewSnapshot(size, Pending: false, FromCache: true, Changes: 0,
                        Removed: 0, Structural: 0, ChangedWithoutMetadata: 0))).ConfigureAwait(false);
                await driver.StepAsync("online", round, settle: false, () => platform.SetNetworkAsync(true),
                    new PatternEvent("online", new ViewSnapshot(size, Pending: false, FromCache: false, Changes: 0,
                        Removed: 0, Structural: 0, ChangedWithoutMetadata: 0))).ConfigureAwait(false);
                long version = round + 1;
                string documentId = BenchmarkPlan.DocumentId(BenchmarkPhases.UpdatedIndex(round, size));
                await driver.StepAsync("update", round, settle: round == rounds,
                    platform.PrepareUpdate(driver.Collection, documentId, version),
                    new PatternEvent("update", InPlace(size, 1), version, 1)).ConfigureAwait(false);
            }
        });

    // Documents that enter an ordered query with a limit. The query is the first `size` documents by name. Each
    // commit writes documents that are new to the collection and whose names sort inside that result, so the limit
    // pushes as many out at its end, and the view gives one snapshot of the same size whose change list has a removal
    // and an addition for each document: nothing is replaced where it is.
    //
    // Nothing is ever taken out of the result. When a document leaves it by itself (deleted, or moved past the
    // limit), the view first gives the old result from the cache and the new one only once the SDK has looked that
    // document up, and for several documents in as many snapshots as the lookups happen to take.
    private static Task LimitAsync<TSample>(IPatternPlatform<TSample> platform, PatternPlan plan)
        where TSample : class, IPatternSample
    {
        const string phase = PatternPlan.Limit;
        return ListenAsync(platform, phase, plan.Size, plan.Size, metadata: false, async driver =>
        {
            int size = plan.Size;
            int rounds = plan.RoundsFor(phase);
            var window = new LimitWindow(size);
            // Counted over all cases: no commit writes a document or a version another one did.
            int commit = 0;
            foreach (int changed in plan.ChangedFor(phase))
            {
                for (int round = 1; round <= rounds; round++)
                {
                    commit++;
                    long version = commit + 1;
                    Func<Task> write = platform.PrepareEnter(driver.Collection, window.Enter(changed, commit), version);
                    await driver.StepAsync($"enter-{changed}", round, settle: round == rounds, write,
                        new PatternEvent($"enter-{changed}", new ViewSnapshot(size, Pending: false, FromCache: false,
                            Changes: 2 * changed, Removed: changed, Structural: 2 * changed,
                            ChangedWithoutMetadata: 2 * changed), version, changed)).ConfigureAwait(false);
                }
            }
        });
    }

    /// <summary>
    /// The names in the limit pattern's result, in order: the first <paramref name="size"/> of the collection. The
    /// collection starts with exactly that many documents, and every one written after them enters the result.
    /// </summary>
    internal sealed class LimitWindow(int size)
    {
        private readonly List<string> names =
            [.. Enumerable.Range(0, size).Select(index => (string)SeedSpec.Document(index)["name"]!)];

        private int nextIndex = size;

        /// <summary>
        /// The documents of commit number <paramref name="commit"/> (from 1, each number once): <paramref name="count"/>
        /// new ones, spread evenly over the documents that stay. Those are all but the last <paramref name="count"/>,
        /// which the limit pushes out.
        /// </summary>
        public EnteringDocument[] Enter(int count, int commit)
        {
            int kept = names.Count - count;
            names.RemoveRange(kept, count);
            var entering = new EnteringDocument[count];
            for (int index = 0; index < count; index++)
            {
                // Straight after the document it is put behind: a name sorts before every other that begins with it,
                // and the number falls from commit to commit, so it also sorts before the ones earlier commits put
                // there. With nothing kept, before every seeded name.
                string behind = kept == 0
                    ? string.Empty
                    : names[(int)(((long)index * kept / count + BenchmarkPhases.UpdatedIndex(commit, kept)) % kept)];
                entering[index] = new EnteringDocument(nextIndex++,
                    string.Create(CultureInfo.InvariantCulture, $"{behind}.{99999 - commit:D5}.{index:D5}"));
            }

            names.AddRange(entering.Select(document => document.Name));
            // Firestore orders strings by their UTF-8 bytes, which for these is this order.
            names.Sort(StringComparer.Ordinal);
            return entering;
        }
    }

    // A commit from outside that changes documents where they are: nothing pending, from the server.
    private static ViewSnapshot InPlace(int size, int changed) =>
        new(size, Pending: false, FromCache: false, changed, Removed: 0, Structural: 0, ChangedWithoutMetadata: changed);

    // Spread evenly over the result, and a different set each round (as the bulk phase picks them).
    private static int SpreadIndex(int index, int changed, int size, int round) =>
        (int)(((long)index * size / changed + round) % size);

    private static string[] Spread(int changed, int size, int round) =>
        [.. Enumerable.Range(0, changed).Select(index => BenchmarkPlan.DocumentId(SpreadIndex(index, changed, size, round)))];

    // One phase: seed, listen, take the initial snapshot, run the steps, remove the listeners. The usual phases'
    // settle points around it.
    private static async Task ListenAsync<TSample>(
        IPatternPlatform<TSample> platform, string phase, int size, int limit, bool metadata,
        Func<Driver<TSample>, Task> steps)
        where TSample : class, IPatternSample
    {
        string collection = $"{phase}-{size}";
        platform.Report($"{phase} {size}: seeding");
        await BenchmarkPhases.SeedAsync(platform, collection, size).ConfigureAwait(false);
        await platform.SettleAsync(phase, size, "before-listen").ConfigureAwait(false);

        platform.Report($"{phase} {size}: listening");
        PatternListener<TSample> listener = await platform.ListenToPatternAsync(collection, limit, metadata).ConfigureAwait(false);
        object? latest;
        using (listener.Registration)
        {
            var driver = new Driver<TSample>(platform, listener, phase, size, collection, metadata);
            await driver.InitialAsync().ConfigureAwait(false);
            platform.Unsettled(phase, size, "after-initial-unsettled");
            await platform.SettleAsync(phase, size, "after-initial").ConfigureAwait(false);
            await steps(driver).ConfigureAwait(false);
            await driver.EndAsync().ConfigureAwait(false);
            latest = listener.Latest();
        }

        await platform.SettleAsync(phase, size, "after-remove").ConfigureAwait(false);
        GC.KeepAlive(latest);
    }

    /// <summary>
    /// One snapshot a step must give: the kind its sample is recorded under, what the view's snapshot must be, and,
    /// with <paramref name="AtVersion"/> at zero or more, how many documents the listener must then hold at
    /// <paramref name="Version"/>.
    /// </summary>
    private readonly record struct PatternEvent(string Kind, ViewSnapshot Expected, long Version = 0, int AtVersion = -1);

    // Drives one phase's listeners: takes each snapshot of the view, and with it what the measured listener got.
    private sealed class Driver<TSample>(
        IPatternPlatform<TSample> platform, PatternListener<TSample> listener, string phase, int size, string collection,
        bool metadata)
        where TSample : class, IPatternSample
    {
        // The shim's rule for this listener, when it has changes-only frames.
        private readonly ChangesBackoff? rule =
            listener.Frames == PatternFrames.Changes ? new ChangesBackoff(appMetadata: metadata) : null;

        // The measured listener's frame totals at its last sample.
        private FrameCounts counts;
        private bool first = true;

        // The number of the view's last snapshot: 0 is the initial one.
        private int sequence = -1;

        public string Collection => collection;

        public Task InitialAsync() => EventAsync(new PatternEvent("initial", ViewSnapshot.First(size)), written: null);

        /// <summary>
        /// One step: <paramref name="action"/>, then the snapshots it must give, in order. Writes the step's line
        /// and, when <paramref name="settle"/> says so, a settle point after it.
        /// </summary>
        public async Task StepAsync(string name, int number, bool settle, Func<Task> action, params PatternEvent[] events)
        {
            platform.Progress($"{phase} {size}: {name} {number}");
            NothingWaiting($"before {name} {number}");
            int from = sequence + 1;
            CallbackThreadCpu before = await platform.CallbackThreadCpuAsync().ConfigureAwait(false);
            long written = Stopwatch.GetTimestamp();
            // Not awaited yet: a write through the measured instance completes when the server has acknowledged it,
            // which is after the snapshots it gives.
            Task done = action();
            try
            {
                foreach (PatternEvent step in events)
                    await EventAsync(step, written).ConfigureAwait(false);
            }
            catch when (done.IsFaulted)
            {
                // The write's own failure is why no snapshot came.
                await done.ConfigureAwait(false);
                throw;
            }

            await done.WaitAsync(SnapshotTimeout).ConfigureAwait(false);
            CallbackThreadCpu after = await platform.CallbackThreadCpuAsync().ConfigureAwait(false);
            double harness = after.Harness - before.Harness;
            double used = after.Total - before.Total - harness;
            platform.Note("step", string.Create(CultureInfo.InvariantCulture,
                $"{phase} {size} {name} {number}: events {from}-{sequence}; callback-thread CPU {used:F3} ms "
                + $"without the harness's {harness:F3} ms"));
            if (settle)
            {
                await platform.SettleAsync(phase, size, $"after-step-{sequence}").ConfigureAwait(false);
                NothingWaiting($"after the settle that follows {name} {number}");
            }
        }

        /// <summary>After the last step: nothing may still arrive that no step asked for.</summary>
        public async Task EndAsync()
        {
            await QuietAsync().ConfigureAwait(false);
            NothingWaiting("after the last step");
        }

        private async Task EventAsync(PatternEvent step, long? written)
        {
            sequence++;
            ViewSnapshot expected = step.Expected;
            ViewEvent seen = await ReadAsync(listener.Events, $"a snapshot of the view for {step.Kind}").ConfigureAwait(false);
            if (seen.Error is not null)
                throw new InvalidOperationException($"The listener that watches the view failed: {seen.Error}");
            if (seen.Size != expected.Size || seen.Pending != expected.Pending || seen.FromCache != expected.FromCache)
            {
                string gave = $"{seen.Size} documents, {Words(seen.Pending, seen.FromCache)}";
                Note(step.Kind, $"size {seen.Size}, {Words(seen.Pending, seen.FromCache)}; not the snapshot {step.Kind} should give; failed the check");
                throw new BenchmarkCheckException(
                    $"{phase} {size}: snapshot {sequence} of the view held {gave}, where {step.Kind} should give "
                    + $"{expected.Size} documents, {Words(expected.Pending, expected.FromCache)}"
                    + (sequence == 0
                        ? ". The shim's rule counts from a listener's first snapshot, so a partial one can't be measured: run again"
                        : string.Empty));
            }

            // What the rule does with it, or for a listener without changes-only frames whether the SDK calls it.
            FrameDue? due = rule?.Next(expected);
            bool shown = expected.Raised(metadata, first);
            bool called = due is { } frame ? frame != FrameDue.Nothing : shown;
            first = false;

            TSample? sample = null;
            string? wrong = null;
            if (called)
            {
                sample = await ReadAsync(listener.Samples, $"the listener's callback for {step.Kind}").ConfigureAwait(false);
                if (sample.Error is not null)
                    throw new InvalidOperationException($"Listener failed: {sample.Error}");
            }

            // A listener with changes-only frames can get a frame for a snapshot the app is not shown, where the other
            // modes' gets nothing. All of them wait it out, so that a step has as many of these turns in every mode.
            if (!shown)
                await QuietAsync().ConfigureAwait(false);
            if (!called && listener.Samples.TryRead(out sample))
                wrong = "the listener was given it, where the app is not shown such a snapshot and nothing is sent for it";

            string how;
            if (sample is null)
            {
                how = rule is null ? "no callback" : "nothing sent";
            }
            else
            {
                double? latency = written is { } start && !sample.NotRaised
                    ? Stopwatch.GetElapsedTime(start, sample.DoneTimestamp).TotalMilliseconds
                    : null;
                platform.Record(phase, size, sequence, sample.NotRaised ? "not-raised" : step.Kind, sample, latency);
                how = Arrived(sample, expected, due, ref wrong);
                if (sample.Documents != expected.Size)
                    wrong ??= $"the listener held {sample.Documents} documents after it, not {expected.Size}";
                if (step.AtVersion >= 0 && !sample.NotRaised
                    && platform.AtVersion(sample, listener.Latest(), step.Version) is int at && at != step.AtVersion)
                {
                    wrong ??= $"{at} documents were at version {step.Version} after it, not {step.AtVersion}";
                }
            }

            // A snapshot that fails the run says so on its own line: the comparison scripts read these lines to
            // tell how a row's callback arrived, and must not take a failed run's row for one the rule sent.
            Note(step.Kind, string.Create(CultureInfo.InvariantCulture,
                $"size {expected.Size}, {Words(expected.Pending, expected.FromCache)}; list {expected.Changes} "
                + $"({expected.Removed} removed, {expected.Structural} structural), "
                + $"{expected.ChangedWithoutMetadata} without metadata changes; {how}")
                + (sample?.FrameBytes is int bytes ? string.Create(CultureInfo.InvariantCulture, $"; {bytes} bytes") : string.Empty)
                + (wrong is null ? string.Empty : "; failed the check"));
            if (wrong is not null)
                throw new BenchmarkCheckException($"{phase} {size}: snapshot {sequence} ({step.Kind}): {wrong}");
        }

        // How the sample's snapshot arrived, in the run file's words, and what is wrong with that.
        private string Arrived(TSample sample, in ViewSnapshot expected, FrameDue? due, ref string? wrong)
        {
            if (rule is null)
            {
                if (sample.NotRaised)
                    wrong ??= "a frame the app is not shown arrived at a listener without changes-only frames";
                return "callback";
            }

            if (sample.Frames is not { } now)
            {
                // Without them nothing shows which kind of frame the row measured.
                wrong ??= "the sample came without its frame counts";
                return "callback";
            }

            long full = now.Full - counts.Full;
            long changes = now.Changes - counts.Changes;
            long hidden = now.NotRaised - counts.NotRaised;
            long listed = now.Applied - counts.Applied;
            counts = now;
            // Why the rule sends a full frame is the rule's to say: the frame can't show it.
            FrameDue? arrived = (full, changes, hidden, sample.NotRaised) switch
            {
                (1, 0, 0, false) => due is FrameDue.FullNotAsked or FrameDue.FullTooLong ? due : FrameDue.Full,
                (0, 1, 0, false) => FrameDue.ChangesOnly,
                (0, 1, 1, true) => FrameDue.NotRaised,
                _ => null,
            };
            if (arrived is null)
                wrong ??= $"{full} full and {changes} changes-only frames ({hidden} of them not raised) were applied for it, not one";
            else if (arrived != due)
                wrong ??= $"it arrived as a {Name(arrived.Value)}, where the shim's rule {(due == FrameDue.Nothing ? "sends nothing" : $"sends a {Name(due!.Value)}")}";
            else if (arrived is FrameDue.ChangesOnly or FrameDue.NotRaised && listed != expected.Changes)
                wrong ??= $"the frame listed {listed} changes, not {expected.Changes}";
            return arrived switch
            {
                FrameDue.ChangesOnly => $"changes-only frame listing {listed} changes",
                FrameDue.NotRaised => $"changes-only frame, not raised, listing {listed} changes",
                null => "frames that are not one snapshot's",
                { } whole => Name(whole),
            };
        }

        private static string Name(FrameDue due) => due switch
        {
            FrameDue.ChangesOnly => "changes-only frame",
            FrameDue.NotRaised => "changes-only frame, not raised",
            FrameDue.FullNotAsked => "full frame (backing off)",
            FrameDue.FullTooLong => "full frame (too many changes to list)",
            FrameDue.Full => "full frame",
            _ => "nothing sent",
        };

        private static string Words(bool pending, bool fromCache) =>
            $"{(pending ? "pending" : "settled")}, {(fromCache ? "cache" : "server")}";

        private void Note(string kind, string text) => platform.Note("event", $"{phase} {size} {sequence} {kind}: {text}");

        // Two turns of the callback thread with a pause between: a callback Firestore queued for the snapshot the
        // watching listener has just been given has run by then.
        private async Task QuietAsync()
        {
            await platform.CallbackThreadCpuAsync().ConfigureAwait(false);
            await Task.Delay(QuietDelay).ConfigureAwait(false);
            await platform.CallbackThreadCpuAsync().ConfigureAwait(false);
        }

        // Between steps neither listener may have anything waiting: a snapshot no step asked for would be taken
        // for the next step's, and its callback counted with that step's.
        private void NothingWaiting(string when)
        {
            if (listener.Events.TryRead(out ViewEvent stray))
            {
                throw new BenchmarkCheckException(
                    $"{phase} {size}: the view gave a snapshot no step asked for ({stray.Size} documents, "
                    + $"{Words(stray.Pending, stray.FromCache)}) {when}");
            }

            if (listener.Samples.TryRead(out _))
                throw new BenchmarkCheckException($"{phase} {size}: the listener was called for no snapshot of a step, {when}");
        }

        private async Task<T> ReadAsync<T>(ChannelReader<T> reader, string what)
        {
            using var timeout = new CancellationTokenSource(SnapshotTimeout);
            try
            {
                return await reader.ReadAsync(timeout.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (timeout.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"{phase} {size}: {what} (snapshot {sequence}) did not come within {SnapshotTimeout.TotalSeconds:0}s.");
            }
        }
    }
}
