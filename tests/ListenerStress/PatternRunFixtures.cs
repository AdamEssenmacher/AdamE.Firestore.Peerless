using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading.Channels;
using AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Runs the pattern phases (<see cref="PatternPhases"/>) as the benchmark apps do, on a platform made of nothing: a
/// collection held in memory, a view of it that gives the snapshots Firestore's gives, and a listener in each of the
/// three ways the phases compare. It writes what an app's run writes: the run file, the samples and the settle points.
/// </summary>
/// <remarks>
/// The files are committed under <c>PatternRuns</c>, and a run of this test must write them again byte for byte. So
/// the lines the apps write for a pattern phase (<c>event:</c>, <c>step:</c>, <c>queryFrames:</c>, <c>patterns:</c>)
/// are held to a text that scripts/test-benchmark-scripts.sh gives to the comparison scripts: a change to a line's
/// wording here that the scripts could not read fails one of the two. Every figure in them is made up from what the
/// snapshot held, so that they are the same on every machine; they say nothing about what anything costs.
/// The listener with changes-only frames gets its frames from <see cref="ChangesBackoff"/>, the rule the phases
/// check it against, so this shows that the phases follow a listener that keeps the rule, not that a shim does.
/// The phases must also take as many turns of the callback thread for a step in every mode: a turn is work on that
/// thread which the step's CPU figure holds, and the figure is there to compare the modes.
/// Set PEERLESS_WRITE_PATTERN_RUNS to the PatternRuns folder to write the files anew after a deliberate change.
/// </remarks>
internal static class PatternRunFixtures
{
    // Small enough to read, large enough for every branch. Of 200 documents, an acknowledgement of 50 is the longest
    // list for a frame the app is not shown (a quarter of the result), and one of 80 is too long. 80 documents that
    // enter under the limit push as many out, which is a large list and starts a back-off. 12 commits of churn end in
    // the middle of a back-off of 4, so the trickle begins with full frames.
    private static readonly PatternPlan Plan = PatternPlan.Parse(
        "local,local-metadata,churn,network,network-metadata,limit", size: 200, changed: "1,50,80", rounds: 2, churn: 12,
        trickle: 10)!;

    public static readonly string[] Modes = ["peered-changes", "peerless-direct", "peerless-changes"];

    /// <summary>Runs every mode and compares with the committed files under <paramref name="directory"/>.</summary>
    public static async Task<int> RunAsync(string directory, string? writeTo)
    {
        int files = 0;
        IReadOnlyList<string>? turnsOfFirst = null;
        foreach (string mode in Modes)
        {
            var platform = new Platform(mode);
            platform.Note("mode", mode);
            platform.Note("patterns", Plan.Describe());
            await PatternPhases.RunAsync(platform, Plan);
            platform.Note("outcome", "completed");
            turnsOfFirst ??= platform.StepTurns;
            if (platform.StepTurns.Count == 0)
                throw new InvalidOperationException($"{mode}: the run has no steps.");
            if (!platform.StepTurns.SequenceEqual(turnsOfFirst, StringComparer.Ordinal))
            {
                throw new InvalidOperationException(
                    "The phases do not take as many turns of the callback thread for a step in every mode. "
                    + $"Only in {mode}: {string.Join("; ", platform.StepTurns.Except(turnsOfFirst).Take(3))}. "
                    + $"Only in {Modes[0]}: {string.Join("; ", turnsOfFirst.Except(platform.StepTurns).Take(3))}.");
            }

            foreach ((string name, string text) in platform.Files())
            {
                files++;
                if (writeTo is not null)
                {
                    Directory.CreateDirectory(Path.Combine(writeTo, mode));
                    File.WriteAllText(Path.Combine(writeTo, mode, name), text);
                    continue;
                }

                string path = Path.Combine(directory, mode, name);
                string committed = File.Exists(path) ? File.ReadAllText(path) : string.Empty;
                if (committed != text)
                {
                    string[] was = committed.Split('\n'), now = text.Split('\n');
                    int line = Enumerable.Range(0, Math.Min(was.Length, now.Length)).FirstOrDefault(index => was[index] != now[index], Math.Min(was.Length, now.Length));
                    throw new InvalidOperationException(
                        $"{mode}/{name} is no longer what the pattern phases write, from line {line + 1}: "
                        + $"'{(line < now.Length ? now[line] : "(nothing)")}', where the committed file has "
                        + $"'{(line < was.Length ? was[line] : "(nothing)")}'. If the change is meant, write the files "
                        + "anew (PEERLESS_WRITE_PATTERN_RUNS=tests/ListenerStress/PatternRuns) and run scripts/test-benchmark-scripts.sh.");
                }
            }
        }

        return files;
    }

    private sealed record Sample(
        int Documents, long DoneTimestamp, bool NotRaised, FrameCounts? Frames, int? FrameBytes, long[] Versions,
        bool FromCache, int Converted, int Listed) : IPatternSample
    {
        public string? Error => null;
    }

    private sealed class Platform(string mode) : IPatternPlatform<Sample>
    {
        private readonly string frames = mode switch
        {
            "peered-changes" => PatternFrames.Binding,
            "peerless-direct" => PatternFrames.Full,
            _ => PatternFrames.Changes,
        };

        // The collections: document id to the document's name and version.
        private readonly Dictionary<string, SortedDictionary<string, (string Name, long Version)>> store = new(StringComparer.Ordinal);
        private readonly StringBuilder run = new();
        private readonly StringBuilder samples = new(
            "phase,size,seq,kind,from_cache,documents,values,main_thread,wall_us,thread_cpu_us,alloc_bytes,"
            + "gref_peak,gref_peak_over_settled,peers_peak,peers_created,gen0,frame_bytes,"
            + "java_encode_us,java_encode_cpu_us,java_to_dotnet_us,native_encode_us,native_encode_cpu_us,"
            + "native_data_us,native_to_dotnet_us,dotnet_us\n");
        private readonly StringBuilder settled = new("phase,size,point,gref,wgref,surfaced_peers,peers,peers_alive,heap_bytes,largest_kinds\n");
        private Listener? listening;

        // What the callback thread has done so far, in made-up milliseconds: so much a snapshot, so much a callback.
        // And what of that was the harness's own work: the watching listener, and the end of a measured callback.
        private double cpu;
        private double harness;

        // Turns of the callback thread the phases have taken since the last step's line.
        private int turns;

        /// <summary>Each step, with the turns of the callback thread the phases took up to its line.</summary>
        public List<string> StepTurns { get; } = [];

        public IEnumerable<(string Name, string Text)> Files() =>
        [
            ($"{mode}-run.txt", run.ToString()),
            ($"{mode}-samples.csv", samples.ToString()),
            ($"{mode}-settled.csv", settled.ToString()),
        ];

        public void Note(string key, string value)
        {
            run.Append(key).Append(": ").Append(value).Append('\n');
            if (key != "step")
                return;
            StepTurns.Add($"{value[..value.IndexOf(':')]}, {turns} turns");
            turns = 0;
        }

        public Task SeedBatchAsync(string collection, int start, int count)
        {
            if (!store.TryGetValue(collection, out SortedDictionary<string, (string Name, long Version)>? documents))
                store[collection] = documents = new SortedDictionary<string, (string Name, long Version)>(StringComparer.Ordinal);
            for (int index = start; index < start + count; index++)
                documents[BenchmarkPlan.DocumentId(index)] = ((string)SeedSpec.Document(index)["name"]!, 1);
            return Task.CompletedTask;
        }

        public Task<PatternListener<Sample>> ListenToPatternAsync(string collection, int limit, bool metadata)
        {
            var listener = new Listener(this, collection, limit, metadata);
            listening = listener;
            listener.Deliver(ViewSnapshot.First(listener.View().Length));
            var registration = new Removed(() =>
            {
                listening = null;
                Note("queryFrames", frames == PatternFrames.Binding
                    ? $"{collection}: {frames}"
                    : PatternFrames.Line(collection, frames, listener.Counts.Full,
                        listener.Counts.Changes - listener.Counts.NotRaised, listener.Counts.NotRaised,
                        listener.Counts.NotRaised));
            });
            return Task.FromResult(new PatternListener<Sample>(
                registration, listener.Samples.Reader, listener.Events.Reader, () => listener.Latest, frames));
        }

        private sealed class Removed(Action removed) : IDisposable
        {
            public void Dispose() => removed();
        }

        // One listener on one query, and the listener that watches the same view.
        private sealed class Listener(Platform owner, string collection, int limit, bool metadata)
        {
            private readonly ChangesBackoff? shim = owner.frames == PatternFrames.Changes ? new ChangesBackoff(metadata) : null;
            private bool first = true;

            public Channel<Sample> Samples { get; } = Channel.CreateUnbounded<Sample>();

            public Channel<ViewEvent> Events { get; } = Channel.CreateUnbounded<ViewEvent>();

            public FrameCounts Counts { get; private set; }

            public object? Latest { get; private set; }

            public bool FromCache { get; private set; }

            public string Collection => collection;

            public bool Limited => limit > 0;

            // The query's result: the whole collection by document id, or its first documents by name.
            private IEnumerable<KeyValuePair<string, (string Name, long Version)>> Result() => limit > 0
                ? owner.store[collection].OrderBy(document => document.Value.Name, StringComparer.Ordinal).Take(limit)
                : owner.store[collection];

            public long[] View() => [.. Result().Select(document => document.Value.Version)];

            public string[] Ids() => [.. Result().Select(document => document.Key)];

            // One snapshot of the view: the watching listener hears of it, then the measured one, if it is called.
            public void Deliver(in ViewSnapshot snapshot)
            {
                FromCache = snapshot.FromCache;
                _ = Events.Writer.TryWrite(new ViewEvent(snapshot.Size, snapshot.Pending, snapshot.FromCache));
                owner.cpu += 0.125;
                owner.harness += 0.125;
                FrameDue? due = shim?.Next(snapshot);
                bool called = due is { } frame ? frame != FrameDue.Nothing : snapshot.Raised(metadata, first);
                bool initial = first;
                first = false;
                if (!called)
                {
                    // The shim looked at the snapshot all the same.
                    owner.cpu += shim is null ? 0 : 0.0625;
                    return;
                }

                long[] versions = View();
                int? bytes = null;
                // The changes the shim had the SDK list, for a frame made from them.
                int changesListed = 0;
                // What the callback converted: every document, or the ones the snapshot listed.
                int converted = initial ? snapshot.Size : owner.frames == PatternFrames.Binding
                    ? (snapshot.ChangedWithoutMetadata > 0 ? snapshot.Changes - snapshot.Removed : 0)
                    : snapshot.Size;
                if (due is { } sent)
                {
                    bool listed = sent is FrameDue.ChangesOnly or FrameDue.NotRaised;
                    Counts = new FrameCounts(
                        Counts.Full + (listed ? 0 : 1), Counts.Changes + (listed ? 1 : 0),
                        Counts.Applied + (listed ? snapshot.Changes : 0), Counts.NotRaised + (sent == FrameDue.NotRaised ? 1 : 0));
                    converted = listed ? snapshot.Changes - snapshot.Removed : snapshot.Size;
                    changesListed = listed ? snapshot.Changes : 0;
                    bytes = 64 + (listed ? 40 * snapshot.Removed : 0) + 700 * converted;
                }
                else if (owner.frames == PatternFrames.Full)
                {
                    // Counted for the run file's line only: a listener with full frames has no totals in its samples.
                    Counts = Counts with { Full = Counts.Full + 1 };
                    bytes = 64 + 700 * snapshot.Size;
                }

                owner.cpu += 0.25 + 0.03125 * converted + 0.0078125 * changesListed + 0.0625;
                owner.harness += 0.0625;
                Latest = versions;
                _ = Samples.Writer.TryWrite(new Sample(
                    snapshot.Size, Stopwatch.GetTimestamp(), due == FrameDue.NotRaised, shim is null ? null : Counts, bytes,
                    versions, snapshot.FromCache, converted, changesListed));
            }
        }

        private Listener Listening(string collection) =>
            listening is { } listener && listener.Collection == collection
                ? listener
                : throw new InvalidOperationException($"Nothing listens to {collection}.");

        // A commit from outside: the documents of the result it changed are modified where they are.
        private Func<Task> Commit(string collection, IReadOnlyList<string> documentIds, long version) => () =>
        {
            Listener listener = Listening(collection);
            int changed = Apply(listener, documentIds, version);
            listener.Deliver(new ViewSnapshot(listener.View().Length, Pending: false, listener.FromCache, changed,
                Removed: 0, Structural: 0, ChangedWithoutMetadata: changed));
            return Task.CompletedTask;
        };

        private int Apply(Listener listener, IReadOnlyList<string> documentIds, long version)
        {
            var inView = new HashSet<string>(listener.Ids(), StringComparer.Ordinal);
            foreach (string documentId in documentIds)
                store[listener.Collection][documentId] = store[listener.Collection][documentId] with { Version = version };
            return documentIds.Count(inView.Contains);
        }

        public Func<Task> PrepareUpdate(string collection, string documentId, long version) =>
            Commit(collection, [documentId], version);

        public Func<Task> PrepareBulkUpdate(string collection, IReadOnlyList<string> documentIds, long version) =>
            Commit(collection, documentIds, version);

        // The app's own write: a snapshot with pending writes, then the one that acknowledges it, in which only the
        // documents' pending state changed.
        public Func<Task> PrepareLocalUpdate(string collection, IReadOnlyList<string> documentIds, long version) => () =>
        {
            Listener listener = Listening(collection);
            int changed = Apply(listener, documentIds, version);
            int size = listener.View().Length;
            listener.Deliver(new ViewSnapshot(size, Pending: true, listener.FromCache, changed, 0, 0, ChangedWithoutMetadata: changed));
            listener.Deliver(new ViewSnapshot(size, Pending: false, listener.FromCache, changed, 0, 0, ChangedWithoutMetadata: 0));
            return Task.CompletedTask;
        };

        // New documents that enter a limited query's result, each pushing one out at its end: one snapshot, which is
        // all the SDKs give for it. A document that is in the collection already, or that sorts past the limit, would
        // give another (a result a document leaves by itself comes from the cache first, and again once the document
        // has been looked up), so those are refused here and not made up.
        public Func<Task> PrepareEnter(string collection, IReadOnlyList<EnteringDocument> documents, long version) => () =>
        {
            Listener listener = Listening(collection);
            string[] before = listener.Ids();
            foreach (EnteringDocument document in documents)
            {
                if (!store[collection].TryAdd(BenchmarkPlan.DocumentId(document.Index), (document.Name, version)))
                    throw new InvalidOperationException($"{collection} already has a document {document.Index}.");
            }

            string[] after = listener.Ids();
            int removed = before.Except(after, StringComparer.Ordinal).Count();
            int added = after.Except(before, StringComparer.Ordinal).Count();
            if (!listener.Limited || added != documents.Count || removed != documents.Count)
            {
                throw new InvalidOperationException(
                    $"Of {documents.Count} new documents of {collection}, {added} entered the result and {removed} left it.");
            }

            listener.Deliver(new ViewSnapshot(after.Length, Pending: false, listener.FromCache, removed + added, removed,
                Structural: removed + added, ChangedWithoutMetadata: removed + added));
            return Task.CompletedTask;
        };

        public Task SetNetworkAsync(bool enabled)
        {
            Listener listener = listening ?? throw new InvalidOperationException("Nothing listens.");
            listener.Deliver(new ViewSnapshot(listener.View().Length, Pending: false, FromCache: !enabled, Changes: 0,
                Removed: 0, Structural: 0, ChangedWithoutMetadata: 0));
            return Task.CompletedTask;
        }

        public Task<CallbackThreadCpu> CallbackThreadCpuAsync()
        {
            turns++;
            return Task.FromResult(new CallbackThreadCpu(cpu, harness));
        }

        public int AtVersion(Sample sample, object? latest, long version) => sample.Versions.Count(held => held == version);

        public Task SettleAsync(string phase, int size, string point)
        {
            settled.Append(CultureInfo.InvariantCulture, $"{phase},{size},{point},500,0,0,7,7,1048576,\n");
            return Task.CompletedTask;
        }

        public void Unsettled(string phase, int size, string point)
        {
        }

        // Made-up figures that follow from what the callback did, the same on every machine. The time from the write
        // is left out: it is the one thing here a clock would decide.
        public void Record(string phase, int size, int sequence, string kind, Sample sample, double? writeToDoneMilliseconds)
        {
            int encode = sample.FrameBytes is null ? 0 : 10 + 12 * sample.Converted + 10 * sample.Listed;
            int wall = (sample.NotRaised ? 15 : 40) + 30 * sample.Converted + 10 * sample.Listed;
            string native = sample.FrameBytes is int bytes
                ? string.Create(CultureInfo.InvariantCulture, $"{bytes},{encode},{encode},{encode + 5},{encode},{encode},{encode / 2},{encode + 5},{wall - encode - 5}")
                : ",,,,,,,,";
            samples.Append(CultureInfo.InvariantCulture,
                $"{phase},{size},{sequence},{kind},{(sample.FromCache ? 1 : 0)},{sample.Documents},{sample.Converted * 15},1,"
                + $"{wall},{wall - 2},{sample.Converted * 900},{500 + sample.Converted},{sample.Converted},"
                + $"{7 + sample.Converted},{sample.Converted},0,{native}\n");
        }

        public void Report(string message)
        {
        }

        public void Progress(string message)
        {
        }

        // The usual phases' side of the platform, which the pattern phases never call.
        public Task SeedEveryKindAsync(string collection, string documentId) => throw new NotSupportedException();

        public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToCollection(string collection) =>
            throw new NotSupportedException();

        public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToDocument(
            string collection, string documentId) => throw new NotSupportedException();

        public void BulkArrived(int size, string kind, int sequence, int changed, long version, Sample sample, object? latest) =>
            throw new NotSupportedException();
    }
}
