using System.Diagnostics;
using System.Globalization;
using System.Threading.Channels;
using AdamE.Firestore.Peerless.Android;
using Android.Content;
using Android.Util;
using Firebase;
using Firebase.Firestore;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// How a run listens: the ordinary peered binding converting every document or only <c>DocumentChanges</c>, or Peerless
/// with full frames through one of its two deliveries, or Peerless as it ships, whose query listeners get the frames
/// the public overloads choose: changes-only frames.
/// </summary>
internal enum ListenMode
{
    Peered,
    PeeredChanges,
    PeerlessDirect,
    PeerlessBytes,
    PeerlessChanges,
}

/// <summary>Where the run reaches the Firestore emulator, how it listens, and how much it does.</summary>
internal sealed record BenchmarkOptions(string Host, int Port, ListenMode Mode, BenchmarkPlan Plan, bool Verify,
    string LaunchId, bool TraceRace, bool FailRace, int StressCycles, int StressSeed, bool Lifecycle, string? Workload,
    string? MemoryStudy, int BulkUpdates = 0, PatternPlan? Patterns = null, bool FullQueryFrames = false)
{
    public bool FailRace { get; } = FailRace && (!TraceRace || !Verify)
        ? throw new ArgumentException("failRace requires traceRace and verification enabled.")
        : FailRace;

    /// <summary>
    /// How many times each bulk-change case runs (<see cref="BenchmarkPhases.RunBulkAsync"/>); 0, the default, leaves
    /// the phase out. Only for the three modes the cases compare.
    /// </summary>
    public int BulkUpdates { get; } = BulkUpdates switch
    {
        0 => 0,
        < 0 => throw new ArgumentException($"Bulk updates must not be negative: {BulkUpdates}."),
        _ when Workload is not null || MemoryStudy is not null =>
            throw new ArgumentException("bulkUpdates can't be combined with a workload or a memory study."),
        _ when Mode is not (ListenMode.PeeredChanges or ListenMode.PeerlessDirect or ListenMode.PeerlessChanges) =>
            throw new ArgumentException("bulkUpdates needs peered-changes, peerless-direct or peerless-changes."),
        _ => BulkUpdates,
    };

    /// <summary>
    /// The opt-in pattern phases (<see cref="PatternPhases"/>); null, the default, leaves them out. Only for the
    /// three modes they compare.
    /// </summary>
    public PatternPlan? Patterns { get; } = Patterns switch
    {
        null => null,
        _ when Workload is not null || MemoryStudy is not null =>
            throw new ArgumentException("pattern can't be combined with a workload or a memory study."),
        _ when Mode is not (ListenMode.PeeredChanges or ListenMode.PeerlessDirect or ListenMode.PeerlessChanges) =>
            throw new ArgumentException("pattern needs peered-changes, peerless-direct or peerless-changes."),
        _ => Patterns,
    };

    public string ModeName => Mode switch
    {
        ListenMode.Peered => "peered",
        ListenMode.PeeredChanges => "peered-changes",
        ListenMode.PeerlessDirect => "peerless-direct",
        ListenMode.PeerlessChanges => "peerless-changes",
        _ => "peerless-bytes",
    };

    public static BenchmarkOptions From(Intent? intent) => new(
        intent?.GetStringExtra("host") ?? "10.0.2.2",
        intent?.GetIntExtra("port", 8181) ?? 8181,
        (intent?.GetStringExtra("mode") ?? "peered") switch
        {
            "peered" => ListenMode.Peered,
            "peered-changes" => ListenMode.PeeredChanges,
            "peerless-direct" => ListenMode.PeerlessDirect,
            "peerless-bytes" => ListenMode.PeerlessBytes,
            "peerless-changes" => ListenMode.PeerlessChanges,
            var other => throw new ArgumentException($"Unknown mode '{other}'."),
        },
        new BenchmarkPlan(
            BenchmarkPlan.ParseSizes(intent?.GetStringExtra("sizes")) ?? BenchmarkPlan.DefaultSizes,
            intent?.GetIntExtra("updates", BenchmarkPlan.DefaultUpdatesPerSize) ?? BenchmarkPlan.DefaultUpdatesPerSize,
            intent?.GetIntExtra("singleUpdates", BenchmarkPlan.DefaultSingleDocumentUpdates)
                ?? BenchmarkPlan.DefaultSingleDocumentUpdates),
        intent?.GetBooleanExtra("verify", true) ?? true,
        intent?.GetStringExtra("launchId") ?? "manual",
        intent?.GetBooleanExtra("traceRace", false) ?? false,
        intent?.GetBooleanExtra("failRace", false) ?? false,
        intent?.GetIntExtra("stressCycles", 0) ?? 0,
        intent?.GetIntExtra("stressSeed", 7501) ?? 7501,
        intent?.GetBooleanExtra("lifecycle", false) ?? false,
        intent?.GetStringExtra("workload"),
        intent?.GetStringExtra("memoryStudy"),
        intent?.GetIntExtra("bulkUpdates", 0) ?? 0,
        PatternPlan.Parse(
            intent?.GetStringExtra("pattern"),
            intent?.GetIntExtra("patternSize", 0) ?? 0,
            ListExtra(intent, "patternChanged"),
            intent?.GetIntExtra("patternRounds", 0) ?? 0,
            intent?.GetIntExtra("patternChurn", 0) ?? 0,
            intent?.GetIntExtra("patternTrickle", 0) ?? 0),
        intent?.GetBooleanExtra("fullQueryFrames", false) ?? false);

    // A list of one number is as easily passed with --ei as with --es, and would otherwise be ignored.
    private static string? ListExtra(Intent? intent, string key) =>
        intent?.GetStringExtra(key) ?? (intent?.HasExtra(key) == true
            ? intent.GetIntExtra(key, 0).ToString(CultureInfo.InvariantCulture)
            : null);
}

/// <summary>
/// Seeds and updates the emulator's documents through its REST API (<see cref="EmulatorWriter"/>, shared with iOS), so
/// the writes add no Java objects to the process-wide GREF count and the measured instance's cache starts empty, with
/// every update reaching it from the server. Listens through the default instance and records each snapshot. The
/// phases and settle points are <see cref="BenchmarkPhases"/>, shared with iOS.
/// </summary>
internal sealed partial class BenchmarkRunner(Context context, BenchmarkOptions options, Action<string> status,
    AndroidResultPolicy policy)
    : IPatternPlatform<Sample>
{
    public const string Tag = "PeerlessBench";

    private static readonly TimeSpan VerifyTimeout = TimeSpan.FromSeconds(60);

    private ResultWriter? results;

    // The .NET-side global reference count at the most recent settle point (see ResultWriter's gref_peak_over_settled).
    // A sample's "peak over settled" is measured from here: that removes the references that survive a full GC, but
    // references earlier callbacks left for the GC since this settle still count, so the figure depends on how many
    // callbacks ran since it.
    private int lastSettledGlobal;
    private FirebaseFirestore? listening;
    private EmulatorWriter? emulator;

    // peerless-changes only: the frame counts of the query listener now being measured (see CountFrames), and
    // whether the listener now being measured is one whose samples must come with them.
    private FrameTally? tally;
    private bool framesDue;

    // peerless-changes only: the listener now being measured got a partial snapshot before its initial one. The
    // shim's back-off counts from the listener's first snapshot, so it may already be under way at the initial one.
    private bool partialFirst;

    // The listener now being measured is a pattern phase's, which checks each of its callbacks itself.
    private bool patternListening;

    // What the harness's own work has taken of the callback thread, for the pattern phases' steps.
    private readonly HarnessWork harness = new();

    // What the listeners of the harnesses that listen as an app does were sent (see FrameTotals).
    private readonly FrameTotals workloadFrames = new();

    // Set at the top of RunAsync; a sample written without it is a bug, not something to drop silently.
    private ResultWriter Results => results ?? throw new InvalidOperationException("The result writer is not set.");

    private FirebaseFirestore Listening => listening ?? throw new InvalidOperationException("Not connected.");

    private EmulatorWriter Emulator => emulator ?? throw new InvalidOperationException("Not connected.");

    private static string ResultsDirectory(Context context, AndroidResultPolicy policy) =>
        policy.ResultsDirectory(context.GetExternalFilesDir(null)?.AbsolutePath, () => context.FilesDir?.AbsolutePath);

    /// <summary>
    /// Records a failure before the run could start (bad intent extras) in the files the script reads
    /// (<see cref="StartupFailure"/>, shared with iOS): a run file with the failure and outcome, and the PEERLESS_DONE
    /// line it waits for, which is always logged. The file name comes from the raw <c>mode</c> extra the script passed
    /// (the mode whose files it pulls), even when that extra is what failed. Never throws; a failure to write the run
    /// file is added to the logged line.
    /// </summary>
    public static bool RecordStartupFailure(Context context, Intent? intent, Exception exception,
        AndroidResultPolicy policy) => StartupFailure.Record(
        exception,
        intent?.GetStringExtra("mode"),
        () => ResultsDirectory(context, policy),
        static line => Log.Error(Tag, line));

    public async Task RunAsync()
    {
        string directory = ResultsDirectory(context, policy);
        using var writer = new ResultWriter(directory, options.ModeName);
        results = writer;
        writer.Note("mode", options.ModeName);
        writer.Note("launchId", options.LaunchId);
        writer.Note("traceRace", options.TraceRace.ToString());
        writer.Note("project", BenchmarkPlan.ProjectId);
        writer.Note("emulator", $"{options.Host}:{options.Port}");
        writer.Note("runtime", System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
        writer.Note("nativeAot", (!System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported).ToString());
        writer.Note("device", $"{(global::Android.OS.Build.Model)} API {((int)global::Android.OS.Build.VERSION.SdkInt)} {(global::Android.OS.Build.SupportedAbis?.FirstOrDefault())}");
        writer.Note("byteArrayCopy", "counted"); // the bytes samples include the managed copy (compare-android.py)
        writer.Note("sizes", string.Join(',', options.Plan.Sizes));
        writer.Note("updatesPerSize", options.Plan.UpdatesPerSize.ToString(CultureInfo.InvariantCulture));
        writer.Note("singleUpdates", options.Plan.SingleDocumentUpdates.ToString(CultureInfo.InvariantCulture));
        // Only when asked for, so a run without the phase has the run file it always had.
        if (options.BulkUpdates != 0)
        {
            writer.Note("bulkUpdates", $"{options.BulkUpdates} per case; one commit changes "
                + $"{string.Join(" then ", BenchmarkPhases.BulkChanged)} of {BenchmarkPhases.BulkSize} documents");
        }
        if (options.Patterns is { } asked)
            writer.Note("patterns", asked.Describe());
        if (options.FullQueryFrames)
        {
            // The app's own switch, set as an app sets it: every listener registered through the public overloads,
            // or as they do, gets full frames from here on.
            AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, true);
            writer.Note("fullQueryFramesSwitch", "set");
        }
        writer.Note("stopwatchFrequency", Stopwatch.Frequency.ToString(CultureInfo.InvariantCulture));
        GCMemoryInfo memory = GC.GetGCMemoryInfo();
        writer.Note("gc", $"server={System.Runtime.GCSettings.IsServerGC} latency={System.Runtime.GCSettings.LatencyMode} "
            + $"available={memory.TotalAvailableMemoryBytes}");

        try
        {
            // A build that fell back from NativeAOT would still run, and its numbers would mean something else.
            if (System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported)
                throw new BenchmarkCheckException("Dynamic code is supported: this is not a NativeAOT build.");
            // The restated rule the frames are checked against has its own copy of the format's limit.
            if (ChangesBackoff.MaxStructuralChanges != Wire.MaxStructuralChanges)
            {
                throw new BenchmarkCheckException(
                    $"ChangesBackoff.MaxStructuralChanges is {ChangesBackoff.MaxStructuralChanges}, but the format's "
                    + $"limit is {Wire.MaxStructuralChanges}.");
            }

            listening = Connect(FirebaseApp.DefaultAppName);
            // Created once per run, inside the try: a host it can't make a URL of fails the run with a reason.
            using var emulatorWriter = new EmulatorWriter(options.Host, options.Port);
            emulator = emulatorWriter;

            if (options.Lifecycle)
            {
                if (!Guid.TryParseExact(options.LaunchId, "N", out _))
                    throw new ArgumentException("Lifecycle checks require a runner launch ID.");
                string collection = $"lifecycle-{options.LaunchId}";
                await Emulator.SeedBatchAsync(collection, 0, 1).ConfigureAwait(false);
                using Query query = Listening.Collection(collection);
                var frames = new FrameTotals();
                var check = new ListenerLifecycle(
                    (frame, error) => ListenAsAnApp(query,
                        snapshot => frame(snapshot.Documents.Count switch
                        {
                            0 when snapshot.Metadata.IsFromCache => -1,
                            1 => snapshot.Documents[0].Fields["version"].AsInteger(),
                            _ => -2,
                        }), error, frames),
                    message => writer.Note("lifecycle", message),
                    () => SettleAsync("lifecycle", 1, "after"));
                try
                {
                    await check.Run().ConfigureAwait(false);
                }
                finally
                {
                    writer.Note("queryFrames", frames.Describe("lifecycle"));
                }
            }

            if (options.StressCycles != 0)
                await StressAsync().ConfigureAwait(false);

            if (options.Verify)
            {
                // Every check runs and records its verdict before a failure ends the run, including a check that throws.
                string?[] failures =
                [
                    await CheckAsync("verify", () => VerifyAsync(listening)).ConfigureAwait(false),
                    options.Mode is ListenMode.PeeredChanges or ListenMode.PeerlessChanges
                        ? await CheckAsync("verifyChanges", VerifyChangesAsync).ConfigureAwait(false)
                        : null,
                    await CheckAsync("disposeRace", DisposeRaceAsync).ConfigureAwait(false),
                    await CheckAsync("refusedListen", RefusedListenAsync).ConfigureAwait(false),
                ];
                string[] failed = [.. failures.OfType<string>()];
                if (failed.Length != 0)
                    throw new BenchmarkCheckException($"verification failed: {string.Join("; ", failed)}");
            }
            if (options.MemoryStudy is { } study)
            {
                if (!options.Verify || options.Lifecycle || options.StressCycles != 0 || options.Workload is not null ||
                    options.Mode != ListenMode.PeerlessDirect || !Guid.TryParseExact(options.LaunchId, "N", out _))
                    throw new ArgumentException("Memory studies require a verified, dedicated direct launch.");
                await RunMemoryStudy(study, writer).ConfigureAwait(false);
            }
            else if (options.Workload is { } profile)
            {
                if (!options.Verify || options.Lifecycle || options.StressCycles != 0 ||
                    !Guid.TryParseExact(options.LaunchId, "N", out _))
                    throw new ArgumentException("Workloads require a verified, dedicated runner launch.");
                if (options.Mode is ListenMode.PeeredChanges or ListenMode.PeerlessChanges)
                    throw new ArgumentException($"Workloads don't support {options.ModeName}.");
                if (options.Mode != ListenMode.Peered && profile is "backlog" or "backlog-reverse")
                    writer.Note("dispatch", "android-main");
                await RunWorkload(profile, writer).ConfigureAwait(false);
            }
            else
            {
                await BenchmarkPhases.RunAsync(this, options.Plan).ConfigureAwait(false);
                if (options.BulkUpdates != 0)
                    await BenchmarkPhases.RunBulkAsync(this, options.BulkUpdates).ConfigureAwait(false);
                if (options.Patterns is { } patterns)
                    await PatternPhases.RunAsync(this, patterns).ConfigureAwait(false);
            }

            writer.Note("outcome", "completed");
            Report("PEERLESS_DONE completed");
        }
        catch (Exception exception)
        {
            RunFailure.Publish(exception, writer.Note);
            Report($"PEERLESS_DONE failed: {exception}");
        }
    }

    // Runs one verification check. A check that does not hold records its verdict and throws BenchmarkCheckException,
    // whose message is the failure; any other exception is recorded under the check's note as a failure too. Either
    // way the checks after it still run.
    private async Task<string?> CheckAsync(string name, Func<Task> check)
    {
        try
        {
            await check().ConfigureAwait(false);
            return null;
        }
        catch (BenchmarkCheckException failure)
        {
            return failure.Message;
        }
        catch (Exception exception)
        {
            // One line without the stack trace: compare-android.py copies the verify note into a Markdown table cell.
            string failure = $"THREW {exception.GetType().Name}: {exception.Message}".ReplaceLineEndings(" ");
            Results.Note(name, failure);
            Report($"{name}: THREW {exception}");
            return $"{name}: {failure}";
        }
    }

    private FirebaseFirestore Connect(string appName)
    {
        FirebaseOptions firebaseOptions = new FirebaseOptions.Builder()
            .SetProjectId(BenchmarkPlan.ProjectId)
            .SetApplicationId("1:000000000000:android:0000000000000000")
            .SetApiKey("demo-key-not-used-by-the-emulator")
            .Build();
        FirebaseApp app = FirebaseApp.InitializeApp(context, firebaseOptions, appName);
        FirebaseFirestore firestore = FirebaseFirestore.GetInstance(app);
        firestore.UseEmulator(options.Host, options.Port);
        firestore.FirestoreSettings = new FirebaseFirestoreSettings.Builder()
            .SetLocalCacheSettings(MemoryCacheSettings.NewBuilder().Build())
            .Build();
        return firestore;
    }

    // A measured query listener, in the run's mode. peerless-changes is Peerless as it ships: the frames are the ones
    // the public overloads choose (PeerlessListener.ResolveQueryFrames), and the sampler holds the one state they are
    // decoded against. The other Peerless modes are full frames, asked for by name so that no default decides it.
    // When the listener is removed the run file gets its "queryFrames:" line under `label`: which frames it really
    // used and how many of each kind it got. Frames is one of PatternFrames.
    private (IDisposable Registration, ISampler Sampler, string Frames) Listen(Query query, string label, bool metadata = false)
    {
        if (options.Mode is ListenMode.Peered or ListenMode.PeeredChanges)
        {
            var sampler = new PeeredSampler
            {
                Changes = options.Mode == ListenMode.PeeredChanges ? new ChangedDocuments() : null,
                Harness = harness,
            };
            IListenerRegistration registration = metadata
                ? query.AddSnapshotListener(MetadataChanges.Include!, sampler)
                : query.AddSnapshotListener(sampler);
            return (new NotedRegistration(new PeeredRegistration(registration, sampler),
                () => Results.Note("queryFrames", $"{label}: {PatternFrames.Binding}")), sampler, PatternFrames.Binding);
        }

        QueryFrames frames = options.Mode == ListenMode.PeerlessChanges ? PeerlessListener.ResolveQueryFrames() : QueryFrames.Full;
        if (options.Mode == ListenMode.PeerlessChanges && frames != QueryFrames.Changes)
        {
            // The mode's rows are of changes-only frames; full frames under its name would be another mode's figures.
            throw new BenchmarkCheckException(
                $"peerless-changes: a public query listener gets {FramesName(frames)} frames in this process, not "
                + $"changes-only frames (is the {PeerlessSwitches.FullQueryFramesName} switch set?), so the run can't measure them");
        }

        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        var peerless = new PeerlessSampler { Frames = state, Harness = harness };
        IDisposable listener = PeerlessListener.Listen(query, peerless.OnSnapshot, peerless.OnError, Delivery, peerless,
            includeMetadataChanges: metadata, frames: frames, state: state);
        return (new NotedRegistration(listener, () =>
        {
            // The frame counts first, so they are there whether the listener's phase finished or failed.
            if (state is not null)
                NoteFrames();
            long hidden = state?.NotRaisedFrames ?? 0;
            Results.Note("queryFrames", PatternFrames.Line(label, FramesName(frames),
                state?.FullFrames ?? peerless.FramesArrived, (state?.ChangesFrames ?? 0) - hidden, hidden,
                peerless.SkippedCallbacks));
        }), peerless, FramesName(frames));
    }

    private static string FramesName(QueryFrames frames) => frames switch
    {
        QueryFrames.Full => PatternFrames.Full,
        QueryFrames.Changes => PatternFrames.Changes,
        _ => "changes-always",
    };

    // A listener as an app registers one: with the frames the public overloads choose. It goes through the internal
    // overload only so that the state its frames are applied to is at hand, and what it was sent can be added to
    // `totals` when it is removed.
    private static IDisposable ListenAsAnApp(
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError, FrameTotals totals,
        FrameDelivery delivery = FrameDelivery.DirectBuffer)
    {
        QueryFrames frames = PeerlessListener.ResolveQueryFrames();
        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        IDisposable listener = PeerlessListener.Listen(query, onSnapshot, onError, delivery, observer: null,
            frames: frames, state: state);
        return new NotedRegistration(listener, () => totals.Add(FramesName(frames), state));
    }

    // A document listener has no DocumentChanges and no changes-only frames, so each changes mode does here what its
    // plain mode does.
    private (IDisposable Registration, ISampler Sampler) Listen(DocumentReference document)
    {
        if (options.Mode is ListenMode.Peered or ListenMode.PeeredChanges)
        {
            var sampler = new PeeredSampler();
            return (new PeeredRegistration(document.AddSnapshotListener(sampler), sampler), sampler);
        }

        var peerless = new PeerlessSampler();
        return (PeerlessListener.Listen(document, peerless.OnSnapshot, peerless.OnError, Delivery, peerless), peerless);
    }

    // The frame counters of one measured listener: at its initial snapshot, at its latest callback and at the one
    // before that, with the update callbacks recorded since the initial snapshot. And what its result should hold:
    // each document's path, in the order the initial snapshot (a full frame) had them, and the version its last
    // update gave it.
    private sealed class FrameTally(string phase, int size, FrameCounts initial, FirestoreQuerySnapshot result)
    {
        /// <summary>
        /// Where the shim's back-off stands for this listener, for the bulk phase (BulkArrived). The tally is made
        /// at the listener's initial snapshot, which is its first (the bulk phase fails on a partial one), so this
        /// starts where a new listener's encoder does: with nothing to sit out, and that first snapshot sent in full.
        /// </summary>
        public ChangesBackoff Backoff { get; } = Started(size);

        private static ChangesBackoff Started(int size)
        {
            var rule = new ChangesBackoff();
            _ = rule.Next(ViewSnapshot.First(size));
            return rule;
        }

        /// <summary>
        /// A partial snapshot came before the initial one, so the initial one was not the listener's first and the
        /// shim's rule had a say in it: what it then does with the first updates depends on what the partial one
        /// held, which is not known here.
        /// </summary>
        public bool PartialFirst { get; init; }

        private readonly string[] paths = [.. result.Documents.Select(document => document.Path)];
        private readonly long[] versions = [.. result.Documents.Select(document => document.Fields["version"].AsInteger())];

        public string Phase => phase;

        public int Size => size;

        public FrameCounts Initial { get; } = initial;

        public FrameCounts Previous { get; set; } = initial;

        public FrameCounts Latest { get; set; } = initial;

        public int Updates { get; set; }

        /// <summary>The usual phases' update number <paramref name="update"/> has reached the listener.</summary>
        public void Updated(int update) =>
            versions[BenchmarkPhases.UpdatedIndex(update, size)] = BenchmarkPhases.UpdatedVersion(update);

        /// <summary>
        /// What is wrong with a result the listener rebuilt, or null: every document must be where it was, and
        /// (unless <paramref name="placesOnly"/>) at the version its last update gave it. Allocates nothing when
        /// nothing is wrong, since it runs between measured callbacks.
        /// </summary>
        public string? Wrong(FirestoreQuerySnapshot rebuilt, bool placesOnly = false)
        {
            if (rebuilt.Documents.Count != paths.Length)
                return $"the result has {rebuilt.Documents.Count} documents, not {paths.Length}";
            for (int index = 0; index < paths.Length; index++)
            {
                FirestoreDocument document = rebuilt.Documents[index];
                if (document.Path != paths[index])
                    return $"document {index} is {document.Path}, not {paths[index]}";
                if (placesOnly)
                    continue;
                long version = document.Fields["version"].AsInteger();
                if (version != versions[index])
                    return $"{document.Path} is at version {version}, not {versions[index]}";
            }

            return null;
        }
    }

    // Called for every sample of a changes-mode query listener, after its row is written (so a run that fails here
    // still shows the callback that failed it). In the usual phases every update changes one document, which the shim
    // must send as a changes-only frame: a full frame there means the mode was not measured. A snapshot that is not
    // an update's (a partial one) counts as well, so it fails the next update. The counts say which kind of frame
    // was applied, not that applying it gave the right result, and a document kept when it should have been replaced
    // is the one mistake this mode can make that full frames can't: so the result the callback rebuilt is checked
    // too, document by document.
    private void CountFrames(string phase, int size, int sequence, string kind, FrameCounts counts, FirestoreQuerySnapshot? rebuilt)
    {
        // The bulk phase checks each commit against the shim's back-off, which every snapshot of the listener after
        // its first can move. What a partial snapshot's change list held is not known here, so neither is what the
        // shim will do with the commits after it.
        if (kind == "partial" && phase == BenchmarkPhases.BulkPhase)
        {
            throw new BenchmarkCheckException(
                $"frames: {phase} {size}: a partial snapshot arrived, and the shim's back-off after it can't be told, so the bulk frames can't be checked");
        }

        if (kind == "initial")
        {
            if (rebuilt is null)
                throw new BenchmarkCheckException($"frames: {phase} {size}: the initial snapshot's sample has no result to check later ones against");
            // The usual phases pick the document to update by its place in ID order, which is the order a query
            // without one of its own gives.
            for (int index = 0; index < rebuilt.Documents.Count; index++)
            {
                if (rebuilt.Documents[index].Id != BenchmarkPlan.DocumentId(index))
                    throw new BenchmarkCheckException($"frames: {phase} {size}: document {index} of the initial snapshot is {rebuilt.Documents[index].Path}");
            }

            tally = new FrameTally(phase, size, counts, rebuilt) { PartialFirst = partialFirst };
            return;
        }

        if (tally is not { } current)
        {
            // Before the initial snapshot there is nothing to count from, but the shim has started counting.
            partialFirst |= kind == "partial";
            return;
        }

        current.Previous = current.Latest;
        current.Latest = counts;
        // A frame the app was not shown is no update's callback either. Nothing here writes through the measured
        // instance, so the shim has none to send; one that comes all the same has its own row and is not counted
        // with the updates.
        if (kind is "partial" or "not-raised")
            return;
        current.Updates++;
        // A bulk update is a changes-only frame, or a full one while the shim backs off; BulkArrived checks and
        // notes each one instead.
        if (kind != "update")
            return;
        long full = counts.Full - current.Initial.Full;
        long changes = counts.Changes - counts.NotRaised - (current.Initial.Changes - current.Initial.NotRaised);
        if (full != 0 || changes != current.Updates)
        {
            // Not the shim's mistake when the listener's first snapshot was a partial one: see PartialFirst.
            throw new BenchmarkCheckException(
                $"frames: {phase} {size}: {current.Updates} update callbacks since the initial snapshot, but "
                + $"{changes} changes-only frames and {full} full frames; each update should be one changes-only frame"
                + (current.PartialFirst
                    ? ". A partial snapshot came before the initial one, so the initial one was not the listener's "
                      + "first and the shim may be backing off as its rule says: run again"
                    : string.Empty));
        }

        current.Updated(sequence);
        string? wrong = rebuilt is null ? "the sample has no result" : current.Wrong(rebuilt);
        if (wrong is not null)
            throw new BenchmarkCheckException($"frames: {phase} {size}: after update {sequence} {wrong}");
    }

    private void NoteFrames()
    {
        if (tally is not { } ended)
            return;
        tally = null;
        Results.Note("frames",
            $"{ended.Phase} {ended.Size}: full {ended.Initial.Full}, changes {ended.Initial.Changes} at the initial snapshot; "
            + $"{ended.Updates} update callbacks: full +{ended.Latest.Full - ended.Initial.Full}, "
            + $"changes +{ended.Latest.Changes - ended.Initial.Changes}");
    }

    private FrameDelivery Delivery =>
        options.Mode == ListenMode.PeerlessBytes ? FrameDelivery.ByteArray : FrameDelivery.DirectBuffer;

    // Removes the peered listener, then releases the registration's and the sampler's peers, so the process-wide GREF
    // count at the after-remove settle holds neither. Remove mutes the listener synchronously, so no later event reaches
    // the disposed sampler. Its latest conversion is kept alive by the shared phase, through that settle.
    private sealed class PeeredRegistration(IListenerRegistration registration, PeeredSampler sampler) : IDisposable
    {
        public void Dispose()
        {
            try
            {
                registration.Remove();
            }
            finally
            {
                registration.Dispose();
                sampler.Dispose();
            }
        }
    }

    /// <summary>
    /// Proves the two paths agree on real Firestore data: the same snapshot through the peered conversion and through
    /// both Peerless deliveries must decode to equal values. Covers every value kind, including ones the benchmark
    /// documents don't use.
    /// </summary>
    private async Task VerifyAsync(FirebaseFirestore listening)
    {
        const string collection = "verify";
        Report("verify: seeding");
        await BenchmarkPhases.SeedVerifyAsync(this, collection).ConfigureAwait(false);

        var direct = new TaskCompletionSource<FirestoreSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        var bytes = new TaskCompletionSource<FirestoreSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        Query query = listening.Collection(collection).OrderBy(FieldPath.DocumentId());
        var peered = new ModelListener();
        IListenerRegistration peeredRegistration = query.AddSnapshotListener(peered);
        try
        {
            // Like the peered listener, each takes its first snapshot that is not from the cache: the three register
            // at different moments, so any cache snapshots they see can legitimately differ.
            // Full frames by name: this check is of the full frame against the binding, whatever an app's listener gets.
            using IDisposable directRegistration = PeerlessListener.Listen(query, snapshot => FirstFromServer(direct, snapshot),
                error => direct.TrySetException(error), FrameDelivery.DirectBuffer, observer: null, frames: QueryFrames.Full);
            using IDisposable bytesRegistration = PeerlessListener.Listen(query, snapshot => FirstFromServer(bytes, snapshot),
                error => bytes.TrySetException(error), FrameDelivery.ByteArray, observer: null, frames: QueryFrames.Full);
            FirestoreSnapshot expected = await peered.First.WaitAsync(VerifyTimeout).ConfigureAwait(false);
            string? directDifference = SnapshotAssertions.Difference(expected, await direct.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false));
            string? bytesDifference = SnapshotAssertions.Difference(expected, await bytes.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false));
            string verdict = directDifference is null && bytesDifference is null
                ? $"identical ({SnapshotAssertions.DocumentCount(expected)} documents, {PeeredConversion.CountValues(expected)} values)"
                : $"DIFFERENT direct: {directDifference ?? "same"} | bytes: {bytesDifference ?? "same"}";
            Results.Note("verify", verdict.ReplaceLineEndings(" | "));
            Report($"verify: {verdict}");
            if (directDifference is not null || bytesDifference is not null)
                throw new BenchmarkCheckException($"verify: {verdict.ReplaceLineEndings(" | ")}");
        }
        finally
        {
            peeredRegistration.Remove();
        }
    }

    // Only for the two changes modes. The verdict is noted whether or not the check holds.
    private async Task VerifyChangesAsync()
    {
        Report("verify changes: seeding");
        string verdict;
        try
        {
            verdict = await (options.Mode == ListenMode.PeerlessChanges ? ChangesFramesAsync() : ChangedDocumentsAsync())
                .ConfigureAwait(false);
        }
        catch (BenchmarkCheckException failure)
        {
            // The message starts with the check's name, which the note has already.
            string why = failure.Message.StartsWith("verifyChanges: ", StringComparison.Ordinal)
                ? failure.Message["verifyChanges: ".Length..]
                : failure.Message;
            Results.Note("verifyChanges", $"FAILED: {why}");
            Report($"verify changes: FAILED: {why}");
            throw;
        }

        Results.Note("verifyChanges", verdict);
        Report($"verify changes: {verdict}");
    }

    // peered-changes: the list built from DocumentChanges must equal a full conversion of every snapshot.
    private Task<string> ChangedDocumentsAsync() => ChangedDocumentsCheck.RunAsync(this, (changes, received) =>
    {
        using CollectionReference collection = Listening.Collection(ChangedDocumentsCheck.Collection);
        using Query ordered = collection.OrderBy("version", Query.Direction.Descending!);
        using Query query = ordered.Limit(ChangedDocumentsCheck.Limit);
        var sampler = new PeeredSampler
        {
            Changes = changes,
            CompareInFull = true,
            WorkloadSink = (sample, _) => received(sample.Error),
        };
        return new PeeredRegistration(query.AddSnapshotListener(sampler), sampler);
    });

    // peerless-changes: two Peerless listeners on the scenario's query, one with full frames and one with changes-only
    // frames, must report the same snapshot for every event: documents, order, each document's metadata and the
    // snapshot's. The changes listener never backs off here, so every event that can be a changes-only frame is one,
    // however much of the five-document result it changes.
    private async Task<string> ChangesFramesAsync()
    {
        var state = new QueryFrameState();
        // All written on the callback (main) thread only, and read here once both listeners are removed.
        FirestoreQuerySnapshot? full = null;
        FirestoreQuerySnapshot? latest = null;
        int callbacks = 0;
        int compared = 0;
        int kept = 0;

        void OnChanges(FirestoreQuerySnapshot snapshot, Action<string?> received)
        {
            string? difference = null;
            // The first callbacks may differ: the second listener's comes from what Firestore holds for the query at
            // the moment it joins. From then on both are raised every event, the full listener first.
            if (++callbacks > 1)
            {
                compared++;
                difference = full is null
                    ? "the full-frame listener had no snapshot yet"
                    : SnapshotAssertions.Difference(full, snapshot);
                if (difference is not null)
                    difference = $"snapshot {callbacks}, full frames vs changes-only frames: {difference}";
            }

            if (latest is { } previous)
            {
                kept += snapshot.Documents.Count(document =>
                    previous.Documents.Any(before => ReferenceEquals(before, document)));
            }

            latest = snapshot;
            received(difference);
        }

        int snapshots = await ChangedDocumentsScenario.RunAsync(
            this,
            "verifyChanges",
            async received =>
            {
                IDisposable? fullListener = null;
                IDisposable? changesListener = null;
                // Both in one main-thread turn, the full listener first: no event can come between the two
                // registrations, and Firestore then calls them in that order for each event, so the full listener
                // already holds an event's snapshot when the changes listener is given the same event.
                await OnUi(() =>
                {
                    using CollectionReference collection = Listening.Collection(ChangedDocumentsScenario.Collection);
                    using Query ordered = collection.OrderBy("version", Query.Direction.Descending!);
                    using Query query = ordered.Limit(ChangedDocumentsScenario.Limit);
                    fullListener = PeerlessListener.Listen(query, snapshot => full = snapshot,
                        error => received($"the full-frame listener failed: {error.GetType().Name}: {error.Message}"),
                        FrameDelivery.DirectBuffer, observer: null, frames: QueryFrames.Full);
                    try
                    {
                        changesListener = PeerlessListener.Listen(query, snapshot => OnChanges(snapshot, received),
                            error => received($"the changes listener failed: {error.GetType().Name}: {error.Message}"),
                            FrameDelivery.DirectBuffer, observer: null, frames: QueryFrames.ChangesAlways, state: state);
                    }
                    catch
                    {
                        fullListener.Dispose();
                        throw;
                    }
                }).ConfigureAwait(false);
                return new ListenerPair(fullListener!, changesListener!);
            },
            (path, version) => latest is { } held && held.Documents.Count == ChangedDocumentsScenario.Limit
                && (path is null || held.Documents.Any(document =>
                    document.Path == path && document.Fields["version"].AsInteger() == version))).ConfigureAwait(false);

        string counts =
            $"{snapshots} snapshots, {compared} compared; {state.FullFrames} full and {state.ChangesFrames} changes-only "
            + $"frames; {state.Added} added, {state.Removed} removed, {state.Moved} moved, {state.Replaced} replaced, "
            + $"{state.Rewrapped} rewrapped; {kept} documents kept as the same object";
        // A check that never saw one of the cases, or never kept a document, would prove less than it says.
        if (state.Removed == 0 || state.Moved == 0 || state.Replaced == 0 || state.ChangesFrames < 3 || kept == 0)
            throw new BenchmarkCheckException($"verifyChanges: not every kind of change was seen in changes-only frames ({counts})");
        return $"same as the full frames ({counts})";
    }

    private sealed class ListenerPair(IDisposable first, IDisposable second) : IDisposable
    {
        public void Dispose()
        {
            try
            {
                second.Dispose();
            }
            finally
            {
                first.Dispose();
            }
        }
    }

    private static void FirstFromServer(TaskCompletionSource<FirestoreSnapshot> first, FirestoreSnapshot snapshot)
    {
        if (!snapshot.Metadata.IsFromCache)
            first.TrySetResult(snapshot);
    }

    private async Task StressAsync()
    {
        const string collection = "listener-stress";
        await Emulator.SeedBatchAsync(collection, 0, 1).ConfigureAwait(false);
        using Query query = Listening.Collection(collection);
        using var handler = new global::Android.OS.Handler(global::Android.OS.Looper.MainLooper!);
        Task OnMain(Action action)
        {
            var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            if (!handler.Post(() =>
                {
                    try { action(); done.TrySetResult(); }
                    catch (Exception error) { done.TrySetException(error); }
                }))
                throw new InvalidOperationException("Could not post stress registration.");
            return done.Task;
        }
        // Listeners as an app registers them, so the stress run is of the frames an app gets, through both deliveries.
        var frames = new FrameTotals();
        IDisposable ListenStress(int id, Action<long> frame, Action<Exception> error) =>
            ListenAsAnApp(query, snapshot =>
            {
                if (snapshot.Documents.Count == 1)
                    frame(snapshot.Documents[0].Fields["version"].AsInteger());
                else
                    frame(-1);
            }, error, frames, id % 4 < 2 ? FrameDelivery.DirectBuffer : FrameDelivery.ByteArray);

        var stress = new ListenerStress(OnMain, ListenStress,
            version => PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), version)(),
            point => SettleAsync("stress", options.StressCycles, point),
            message => Results.Note("stress", message));
        try
        {
            await stress.Run(options.StressCycles, options.StressSeed).ConfigureAwait(false);
        }
        finally
        {
            Results.Note("queryFrames", frames.Describe("stress"));
        }
    }

    // Opt in only for the race self-check. No document data, no change to production listeners or measured samples.
    private sealed class RaceTrace(string launchId, int listener) : IFrameObserver
    {
        public void Write(string stage) =>
            Log.Info(Tag, $"race launch={launchId} listener={listener} ticks={Stopwatch.GetTimestamp()} {stage}");

        public void Arrived(in FrameArrival arrival) =>
            Write($"arrived javaStartNs={arrival.StartNanos} encodeNs={arrival.EncodeNanos} bytes={arrival.Length}");

        public void Completed() => Write("callback returned");

        public void Skipped() => Write("frame not raised");
    }

    /// <summary>
    /// Checks PeerlessListener's removal contract under load: disposed from a thread-pool thread while frames keep
    /// arriving (both deliveries), no callback may still be running when Dispose returns, and none may start after it.
    /// Then one listener disposes itself from inside its callback, which must neither deadlock nor see another frame.
    /// (Step 3's check, carried onto the shared phases.)
    /// </summary>
    private async Task DisposeRaceAsync()
    {
        const string collection = "dispose-race";
        const int iterations = 20;
        Report("dispose race: seeding");
        await BenchmarkPhases.SeedAsync(this, collection, 50).ConfigureAwait(false);
        Query query = Listening.Collection(collection);
        int violations = 0;
        int disposedMidCallback = 0;

        try
        {
            for (int iteration = 0; iteration < iterations; iteration++)
            {
                int inside = 0;
                int returned = 0;
                int frames = 0;
                bool forceMidCallback = iteration % 2 == 0; // every other round disposes while a callback is certainly running
                var flowing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var delivery = iteration % 4 < 2 ? FrameDelivery.DirectBuffer : FrameDelivery.ByteArray;
                RaceTrace? trace = options.TraceRace ? new RaceTrace(options.LaunchId, iteration) : null;
                trace?.Write($"registering delivery={delivery} midCallback={forceMidCallback}");
                if (trace is not null)
                    Java.Lang.JavaSystem.SetProperty("peerless.race", $"race launch={options.LaunchId} listener={iteration}");
                IDisposable registration;
                try
                {
                    registration = PeerlessListener.Listen(
                        query,
                        _ =>
                        {
                            if (Volatile.Read(ref returned) == 1)
                                Interlocked.Increment(ref violations); // started after Dispose returned
                            Volatile.Write(ref inside, 1);
                            int frame = Interlocked.Increment(ref frames);
                            trace?.Write($"delivered frame={frame}");
                            if (forceMidCallback && frame >= 2)
                            {
                                started.TrySetResult();
                                Thread.Sleep(50); // Dispose is called during this sleep and must wait for it
                            }
                            else
                            {
                                Thread.Sleep(3); // widen the window a disposal can land in
                            }

                            if (frame >= 2)
                                flowing.TrySetResult();
                            Volatile.Write(ref inside, 0);
                        },
                        error =>
                        {
                            trace?.Write($"error={error.GetType().Name}");
                            // Both, since forced mid-callback rounds wait on started: an error must not become a timeout.
                            flowing.TrySetException(error);
                            started.TrySetException(error);
                        },
                        delivery,
                        observer: trace,
                        // The removal contract is the same for every kind of frame; full ones are asked for by name.
                        frames: QueryFrames.Full);
                }
                finally
                {
                    if (trace is not null)
                        Java.Lang.JavaSystem.ClearProperty("peerless.race");
                }
                trace?.Write("registered");

                using var stop = new CancellationTokenSource();
                Exception? bodyFailure = null;
                Task writes = Task.Run(async () =>
                {
                    for (int write = 0; !stop.IsCancellationRequested; write++)
                    {
                        await PrepareUpdate(collection, BenchmarkPlan.DocumentId(write % 50), write)().ConfigureAwait(false);
                        if (write == 0)
                            trace?.Write("first write completed");
                        // For each write the Firestore emulator sends the whole result again. Written without a pause, the
                        // documents change faster than those answers arrive, and now and then the backlog grows until a new
                        // listener's first result waits behind a minute's worth of older ones and the check times out.
                        // Paced, frames still arrive faster than a callback here returns.
                        await Task.Delay(5).ConfigureAwait(false);
                    }
                });

                try
                {
                    await (forceMidCallback ? started.Task : flowing.Task).WaitAsync(VerifyTimeout).ConfigureAwait(false);
                    if (trace is not null && options.FailRace)
                        throw new InvalidOperationException("Injected dispose-race failure after frame delivery.");
                    await Task.Run(() =>
                    {
                        if (Volatile.Read(ref inside) == 1)
                            Interlocked.Increment(ref disposedMidCallback);
                        trace?.Write("disposing");
                        registration.Dispose();
                        if (Volatile.Read(ref inside) == 1)
                            Interlocked.Increment(ref violations); // still running after Dispose returned
                        Volatile.Write(ref returned, 1);
                        trace?.Write("disposed");
                    }).ConfigureAwait(false);

                    await Task.Delay(300).ConfigureAwait(false); // writes continue: frames for the removed listener must not arrive
                }
                catch (Exception exception)
                {
                    trace?.Write($"failed={exception.GetType().Name} frames={Volatile.Read(ref frames)} writer={writes.Status}");
                    bodyFailure = exception;
                    throw;
                }
                finally
                {
                    // A timeout must not leave the listener or the writes running into the checks that follow. A write
                    // fault is observed here (and, as the likely cause, replaces a timeout it led to); the bound keeps a
                    // stalled write from hanging the run. The writes are cancelled first, so a Dispose that throws can't
                    // leave them running.
                    await stop.CancelAsync().ConfigureAwait(false);
                    registration.Dispose();
                    trace?.Write("cleanup disposed");
                    try
                    {
                        await writes.WaitAsync(VerifyTimeout).ConfigureAwait(false);
                    }
                    catch (Exception writeFailure) when (bodyFailure is not null && !(bodyFailure is TimeoutException && writes.IsFaulted))
                    {
                        // Any other failure of the body (a listener error, say) is the real one: keep it, report this.
                        Report($"dispose race: writes also failed: {writeFailure.GetType().Name}: {writeFailure.Message}");
                    }
                }
            }

            // Disposal from inside a callback, on the callback thread.
            int selfCallbacks = 0;
            var selfDisposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            IDisposable? self = null;
            IDisposable listener = PeerlessListener.Listen(
                query,
                _ =>
                {
                    // Off the main thread the first frame can arrive before Listen returns and assigns the handle (allowed
                    // by PeerlessListener's contract); skip it and dispose on the next one, which the write below causes.
                    IDisposable? handle = Volatile.Read(ref self);
                    if (handle is null)
                        return;
                    if (Interlocked.Increment(ref selfCallbacks) > 1)
                        Interlocked.Increment(ref violations);
                    handle.Dispose();
                    selfDisposed.TrySetResult();
                },
                error => selfDisposed.TrySetException(error));
            Volatile.Write(ref self, listener); // published to the callback thread, which reads it with Volatile.Read
            try
            {
                if (!selfDisposed.Task.IsCompleted)
                    await PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), 999)().ConfigureAwait(false);
                await selfDisposed.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false);
            }
            finally
            {
                listener.Dispose(); // already disposed from its callback unless that never happened
            }

            for (int write = 0; write < 5; write++)
                await PrepareUpdate(collection, BenchmarkPlan.DocumentId(write), 1000 + write)().ConfigureAwait(false);

            await Task.Delay(300).ConfigureAwait(false);
            int observed = Volatile.Read(ref violations); // read once, so the recorded verdict and the result agree
            string verdict = observed == 0
                ? $"ok ({iterations} disposals from the thread pool while frames arrived, {disposedMidCallback} of them while a callback was running; one from inside a callback)"
                : $"VIOLATED {observed} times";
            Results.Note("disposeRace", verdict);
            Report($"dispose race: {verdict}");
            if (observed != 0)
                throw new BenchmarkCheckException($"disposeRace: {verdict}");
        }
        catch (Exception exception) when (exception is not BenchmarkCheckException
            && Volatile.Read(ref violations) is int counted and > 0)
        {
            // Keep the contract violations already found: they are what this check exists to catch. CheckAsync records
            // this under the check's note.
            throw new InvalidOperationException(
                $"VIOLATED {counted} times, then threw {exception.GetType().Name}: {exception.Message}", exception);
        }
    }

    /// <summary>
    /// A listen Firestore refuses (here: on a terminated instance) must throw InvalidOperationException with the Java
    /// exception inside, as on iOS, and leave nothing behind: the settled global reference count is compared before
    /// and after ten refused listens (a leak of one reference each would show as ten).
    /// </summary>
    private async Task RefusedListenAsync()
    {
        FirebaseFirestore terminated = Connect("terminated");
        await terminated.Terminate().AsTask().ConfigureAwait(false);
        Query query = terminated.Collection("refused");
        (int before, _, _) = await Probes.SettleAsync().ConfigureAwait(false);

        string? failure = null;
        string? refusal = null;
        for (int attempt = 0; attempt < 10 && failure is null; attempt++)
        {
            try
            {
                using IDisposable registration = PeerlessListener.Listen(query, _ => { }, _ => { });
                failure = "Listen on a terminated instance did not throw";
            }
            catch (InvalidOperationException exception) when (exception.InnerException is Java.Lang.IllegalStateException inner)
            {
                refusal ??= $"{inner.GetType().Name}: {exception.Message}";
            }
            catch (Exception exception)
            {
                failure = $"{exception.GetType().Name}: {exception.Message}";
            }
        }

        (int after, _, _) = await Probes.SettleAsync().ConfigureAwait(false);
        if (failure is null && after - before >= 5)
            failure = $"settled GREFs grew from {before} to {after} across 10 refused listens";
        string verdict = failure is null
            ? $"ok ({refusal}); settled GREFs before {before}, after 10 refused listens {after}"
            : $"FAILED: {failure}";
        Results.Note("refusedListen", verdict.ReplaceLineEndings(" "));
        Report($"refused listen: {verdict}");
        if (failure is not null)
            throw new BenchmarkCheckException($"refusedListen: {verdict.ReplaceLineEndings(" ")}");
    }

    // IBenchmarkPlatform: the shared phases drive these.

    public Task SeedBatchAsync(string collection, int start, int count) =>
        Emulator.SeedBatchAsync(collection, start, count);

    public Task SeedEveryKindAsync(string collection, string documentId) =>
        Emulator.SeedEveryKindAsync(collection, documentId);

    // The collection and document references are released once the listen is registered, and disposing the
    // registration removes the listener and, in peered mode, then disposes the sampler, so none of their GREFs is left
    // for the after-remove settle.
    public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToCollection(string collection)
    {
        framesDue = options.Mode == ListenMode.PeerlessChanges;
        partialFirst = false;
        patternListening = false;
        using CollectionReference target = Listening.Collection(collection);
        (IDisposable registration, ISampler sampler, _) = Listen(target, collection);
        return (registration, sampler.Samples, () => sampler.Latest);
    }

    public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToDocument(
        string collection, string documentId)
    {
        framesDue = false;
        patternListening = false;
        using CollectionReference parent = Listening.Collection(collection);
        using DocumentReference target = parent.Document(documentId);
        (IDisposable registration, ISampler sampler) = Listen(target);
        return (registration, sampler.Samples, () => sampler.Latest);
    }

    public Func<Task> PrepareUpdate(string collection, string documentId, long version) =>
        Emulator.PrepareUpdate(collection, documentId, version);

    public Func<Task> PrepareBulkUpdate(string collection, IReadOnlyList<string> documentIds, long version) =>
        Emulator.PrepareUpdates(collection, documentIds, version);

    // IPatternPlatform: the pattern phases drive these.

    public async Task<PatternListener<Sample>> ListenToPatternAsync(string collection, int limit, bool metadata)
    {
        framesDue = false;
        partialFirst = false;
        tally = null;
        patternListening = true;
        PatternListener<Sample>? pattern = null;
        // Both in one main-thread turn, the watching listener first: no snapshot can come between the two
        // registrations, and Firestore then calls them in that order for each one.
        await OnUi(() =>
        {
            using CollectionReference target = Listening.Collection(collection);
            using Query? ordered = limit > 0 ? target.OrderBy("name") : null;
            using Query? limited = ordered?.Limit(limit);
            Query query = limited ?? target;
            var watcher = new ViewWatcher(harness);
            IListenerRegistration watching = query.AddSnapshotListener(MetadataChanges.Include!, watcher);
            var watched = new PeeredWatch(watching, watcher);
            try
            {
                (IDisposable registration, ISampler sampler, string frames) = Listen(query, collection, metadata);
                pattern = new PatternListener<Sample>(new ListenerPair(watched, registration), sampler.Samples,
                    watcher.Events, () => sampler.Latest, frames);
            }
            catch
            {
                watched.Dispose();
                throw;
            }
        }).ConfigureAwait(false);
        return pattern!;
    }

    // Removes the watching listener and releases its peers, as PeeredRegistration does for a measured one.
    private sealed class PeeredWatch(IListenerRegistration registration, ViewWatcher watcher) : IDisposable
    {
        public void Dispose()
        {
            try
            {
                registration.Remove();
            }
            finally
            {
                registration.Dispose();
                watcher.Dispose();
            }
        }
    }

    public Func<Task> PrepareLocalUpdate(string collection, IReadOnlyList<string> documentIds, long version)
    {
        // Everything but handing the batch over happens here, and every peer but the batch's is released here, so the
        // write adds one global reference to the counts the samples take, for as long as it takes to commit.
        WriteBatch batch = Listening.Batch();
        try
        {
            using CollectionReference parent = Listening.Collection(collection);
            using Java.Lang.Long value = Java.Lang.Long.ValueOf(version);
            var fields = new Dictionary<string, Java.Lang.Object>(StringComparer.Ordinal) { ["version"] = value };
            foreach (string documentId in documentIds)
            {
                using DocumentReference document = parent.Document(documentId);
                // Update returns the batch itself, which is not to be released yet.
                _ = batch.Update(document, fields);
            }
        }
        catch
        {
            batch.Dispose();
            throw;
        }

        return () =>
        {
            using (batch)
            {
                using global::Android.Gms.Tasks.Task commit = batch.Commit();
                // The listener is added before this returns, so the task's peer can go at once.
                return commit.AsTask();
            }
        };
    }

    public Func<Task> PrepareEnter(string collection, IReadOnlyList<EnteringDocument> documents, long version) =>
        Emulator.PrepareEntering(collection, documents, version);

    public Task SetNetworkAsync(bool enabled) => SetNetwork(enabled);

    public async Task<CallbackThreadCpu> CallbackThreadCpuAsync()
    {
        (long total, long own) = (0, 0);
        await OnUi(() => (total, own) = (Probes.ThreadCpuNanos(), harness.Nanos)).ConfigureAwait(false);
        return new CallbackThreadCpu(total / 1_000_000.0, own / 1_000_000.0);
    }

    // Counted in what the listener now holds, so it means the same in every mode: had a commit come as two snapshots,
    // the first would still have some of its documents at their old version. With changes-only frames the sample has
    // the very result its callback rebuilt, which is counted instead.
    public int AtVersion(Sample sample, object? latest, long version) => (sample.Rebuilt ?? latest) switch
    {
        FirestoreQuerySnapshot snapshot =>
            snapshot.Documents.Count(document => document.Fields["version"].AsInteger() == version),
        List<PlainDocument> documents =>
            documents.Count(document => document.Fields["version"] is long current && current == version),
        _ => -1,
    };

    public void Note(string key, string value) => Results.Note(key, value);

    public void BulkArrived(int size, string kind, int sequence, int changed, long version, Sample sample, object? latest)
    {
        int arrived = AtVersion(sample, latest, version);

        const string split = ", so the commit did not arrive as one snapshot";
        string? wrong = arrived == changed ? null : $"{arrived} documents were at version {version}, not {changed}{split}";

        // What the listener itself was told, where the mode can say.
        string how;
        if (sample.ChangesApplied is int applied)
        {
            how = $"{applied} DocumentChanges";
            if (applied != changed)
                wrong ??= $"the snapshot listed {applied} changes, not {changed}{split}";
        }
        else if (sample.Frames is not null && tally is { } current)
        {
            long full = current.Latest.Full - current.Previous.Full;
            long changes = current.Latest.Changes - current.Previous.Changes;
            long listed = current.Latest.Applied - current.Previous.Applied;
            // The shim's rule, restated (ChangesBackoff). Nothing here writes through the measured instance, so
            // every commit is a snapshot with nothing pending that the app is shown, and each change is a document
            // modified where it is: the list has one entry per changed document and no removals. The rule's state carries from one case to the next, as the
            // listener's does. A frame of the other kind is a shim that does not follow the rule, and its row would
            // be counted with the wrong kind's.
            int sittingOut = current.Backoff.Quiet;
            FrameDue due = current.Backoff.Next(changed, removed: 0, size);
            how = (full, changes) switch
            {
                (0, 1) => $"changes-only frame listing {listed} changes",
                // Why the rule sends a full frame here. That the shim did not ask what changed while backing off
                // is what the rule says; the frame can't show it, and only its encode time hints at it.
                (1, 0) when due == FrameDue.FullNotAsked => "full frame (backing off)",
                (1, 0) when due == FrameDue.FullTooLong => "full frame (too many changes to list)",
                (1, 0) => "full frame",
                _ => $"{full} full and {changes} changes-only frames",
            };
            if (full + changes != 1)
            {
                wrong ??= $"{full + changes} frames were applied, not one{split}";
            }
            else if (changes == 1 && listed != changed)
            {
                wrong ??= $"the frame listed {listed} changes, not {changed}{split}";
            }
            else if ((changes == 1) != (due == FrameDue.ChangesOnly))
            {
                wrong ??= due switch
                {
                    FrameDue.ChangesOnly =>
                        "it arrived as a full frame, where the shim should have asked what changed and sent a "
                        + "changes-only frame (it had no snapshots left to send in full without asking)",
                    FrameDue.FullNotAsked =>
                        "it arrived as a changes-only frame, where the shim should have been backing off: a full "
                        + $"frame, sent without asking what changed (it still had {sittingOut} to send that way)",
                    _ => "it arrived as a changes-only frame, which may remove, add or move at most "
                        + $"{Wire.MaxStructuralChanges} documents",
                };
            }

            // The frame may only have replaced documents where they were.
            if (sample.Rebuilt is { } rebuilt && current.Wrong(rebuilt, placesOnly: true) is string misplaced)
                wrong ??= misplaced;
        }
        else
        {
            how = "full frame";
        }

        // A callback that fails the run says so on its own line too, whatever the reason and whichever kind of
        // frame it was: compare-android.py reads these lines to tell which kind of frame a row measured, and must
        // not take a failed run's row for one the rule sent.
        Results.Note("bulk",
            $"{kind} {sequence}: {arrived} of {size} documents changed in the callback; {how}"
            + (sample.Java is { } java ? $"; {java.FrameBytes} bytes" : string.Empty)
            + (wrong is null ? string.Empty : "; failed the check"));
        if (wrong is not null)
            throw new BenchmarkCheckException($"bulk: {kind} {sequence}: {wrong}");
    }

    public async Task SettleAsync(string phase, int size, string point)
    {
        (int global, int weak, int peers) = await Probes.SettleAsync().ConfigureAwait(false);
        lastSettledGlobal = global;
        Results.Settled(phase, size, point, global, weak, peers);
        Log.Info(Tag, $"settled {phase} {size} {point}: gref={global} wgref={weak} peers={peers}");
        Probes.DumpArtReferenceTables($"{phase},{size},{point}");
    }

    public void Unsettled(string phase, int size, string point) => Probes.DumpArtReferenceTables($"{phase},{size},{point}");

    public void Record(string phase, int size, int sequence, string kind, Sample sample, double? writeToDoneMilliseconds)
    {
        Results.Sample(phase, size, sequence, kind, sample, writeToDoneMilliseconds, lastSettledGlobal);
        // A pattern phase checks each of its callbacks itself, against the shim's whole rule.
        if (patternListening)
            return;
        if (sample.Frames is { } counts)
            CountFrames(phase, size, sequence, kind, counts, sample.Rebuilt);
        else if (framesDue)
            // Without them nothing shows which kind of frame the row measured, and every check on them would pass.
            throw new BenchmarkCheckException($"frames: {phase} {size}: a query listener's sample came without its frame counts");
    }

    public void Report(string message)
    {
        Progress(message);
        status(message);
    }

    public void Progress(string message) => Log.Info(Tag, message);
}
