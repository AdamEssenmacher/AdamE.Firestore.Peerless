using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Channels;
using AdamE.Firestore.Peerless.iOS;
using Firebase.CloudFirestore;
using FirebaseFirestore = Firebase.CloudFirestore.Firestore;
using Firebase.Core;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// How a run listens: the ordinary peered binding converting every document or only <c>DocumentChanges</c>, or Peerless
/// with full frames through the Objective-C shim, or Peerless as it ships, whose query listeners get the frames the
/// public overloads choose: changes-only frames.
/// </summary>
internal enum ListenMode
{
    Peered,
    PeeredChanges,
    Peerless,
    PeerlessChanges,
}

/// <summary>
/// Where the run reaches the Firestore emulator, how it listens and how much it does. Read from the launch arguments,
/// which NSUserDefaults exposes as keys: <c>-mode peerless -port 8181 -sizes 10,100 -updates 5 -verify NO</c>
/// (and <c>-bulkUpdates 20</c> for the opt-in bulk-change phase, <c>-pattern local,churn</c> for the opt-in pattern
/// phases).
/// </summary>
internal sealed record BenchmarkOptions(string Host, int Port, ListenMode Mode, BenchmarkPlan Plan, bool Verify,
    string LaunchId, bool TraceRace, bool FailRace, int StressCycles, int StressSeed, bool Lifecycle, string? Workload,
    int BulkUpdates = 0, PatternPlan? Patterns = null, bool FullQueryFrames = false)
{
    public bool FailRace { get; } = FailRace && (!TraceRace || !Verify)
        ? throw new ArgumentException("failRace requires traceRace and verification enabled.")
        : FailRace;

    /// <summary>
    /// How many times each bulk-change case runs (<see cref="BenchmarkPhases.RunBulkAsync"/>); 0, the default, leaves
    /// the phase out. Only for the three modes the cases compare, and only in a run that is the benchmark alone.
    /// </summary>
    public int BulkUpdates { get; } = BulkUpdates switch
    {
        0 => 0,
        < 0 => throw new ArgumentException($"Bulk updates must not be negative: {BulkUpdates}."),
        _ when Workload is not null || Lifecycle || StressCycles != 0 =>
            throw new ArgumentException("bulkUpdates can't be combined with a workload, a lifecycle check or a stress run."),
        _ when Mode is not (ListenMode.PeeredChanges or ListenMode.Peerless or ListenMode.PeerlessChanges) =>
            throw new ArgumentException("bulkUpdates needs peered-changes, peerless or peerless-changes."),
        _ => BulkUpdates,
    };

    /// <summary>
    /// The opt-in pattern phases (<see cref="PatternPhases"/>); null, the default, leaves them out. Only for the
    /// three modes they compare, and only in a run that is the benchmark alone.
    /// </summary>
    public PatternPlan? Patterns { get; } = Patterns switch
    {
        null => null,
        _ when Workload is not null || Lifecycle || StressCycles != 0 =>
            throw new ArgumentException("pattern can't be combined with a workload, a lifecycle check or a stress run."),
        _ when Mode is not (ListenMode.PeeredChanges or ListenMode.Peerless or ListenMode.PeerlessChanges) =>
            throw new ArgumentException("pattern needs peered-changes, peerless or peerless-changes."),
        _ => Patterns,
    };

    // Options are created on the scene's main thread, before the background runner starts.
    public string Idiom { get; } = UIDevice.CurrentDevice.UserInterfaceIdiom.ToString();

    public string ModeName => Mode switch
    {
        ListenMode.Peered => "peered",
        ListenMode.PeeredChanges => "peered-changes",
        ListenMode.PeerlessChanges => "peerless-changes",
        _ => "peerless",
    };

    public static BenchmarkOptions FromLaunchArguments()
    {
        NSUserDefaults defaults = NSUserDefaults.StandardUserDefaults;
        string? Text(string key) => defaults.StringForKey(key);
        int Number(string key, int fallback) =>
            Text(key) is { } text ? int.Parse(text, CultureInfo.InvariantCulture) : fallback;

        return new BenchmarkOptions(
            Text("host") ?? "127.0.0.1",
            Number("port", 8181),
            (Text("mode") ?? "peered") switch
            {
                "peered" => ListenMode.Peered,
                "peered-changes" => ListenMode.PeeredChanges,
                "peerless" => ListenMode.Peerless,
                "peerless-changes" => ListenMode.PeerlessChanges,
                var other => throw new ArgumentException($"Unknown mode '{other}'."),
            },
            new BenchmarkPlan(
                BenchmarkPlan.ParseSizes(Text("sizes")) ?? BenchmarkPlan.DefaultSizes,
                Number("updates", BenchmarkPlan.DefaultUpdatesPerSize),
                Number("singleUpdates", BenchmarkPlan.DefaultSingleDocumentUpdates)),
            Flag(Text("verify"), "verify", fallback: true),
            Text("launchId") ?? "manual",
            Flag(Text("traceRace"), "traceRace", fallback: false),
            Flag(Text("failRace"), "failRace", fallback: false),
            Number("stressCycles", 0),
            Number("stressSeed", 7501),
            Flag(Text("lifecycle"), "lifecycle", fallback: false),
            Text("workload"),
            Number("bulkUpdates", 0),
            PatternPlan.Parse(Text("pattern"), Number("patternSize", 0), Text("patternChanged"),
                Number("patternRounds", 0), Number("patternChurn", 0), Number("patternTrickle", 0)),
            Flag(Text("fullQueryFrames"), "fullQueryFrames", fallback: false));
    }

    // NSUserDefaults spellings (YES/NO) and the usual ones; anything else is refused rather than silently ignored.
    private static bool Flag(string? text, string key, bool fallback) => text?.Trim().ToUpperInvariant() switch
    {
        null => fallback,
        "YES" or "TRUE" or "1" => true,
        "NO" or "FALSE" or "0" => false,
        _ => throw new ArgumentException($"-{key} must be YES or NO (or true/false, 1/0), not '{text}'."),
    };
}

/// <summary>
/// Seeds and updates the emulator's documents through its REST API (<see cref="EmulatorWriter"/>, shared with
/// Android), so the writes add no Objective-C peers to the process-wide peer table and the measured instance's cache
/// starts empty, with every update reaching it from the server. Listens through the default app and records each
/// snapshot. The phases and settle points are <see cref="BenchmarkPhases"/>, shared with Android.
/// </summary>
internal sealed partial class BenchmarkRunner(BenchmarkOptions options, Action<string> status) : IPatternPlatform<Sample>
{
    public const string Tag = "PeerlessBench";

    private static readonly TimeSpan VerifyTimeout = TimeSpan.FromSeconds(60);

    private ResultWriter? results;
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

    // Set at the top of RunAsync. The frame and bulk lines are what shows which kind of frame a row measured, so one
    // written without it is a bug, not something to drop silently.
    private ResultWriter Results => results ?? throw new InvalidOperationException("The result writer is not set.");

    private FirebaseFirestore Listening => listening ?? throw new InvalidOperationException("Not connected.");

    private EmulatorWriter Emulator => emulator ?? throw new InvalidOperationException("Not connected.");

    /// <summary>Where the run's files go: the app's Library/Caches/peerless, which the host reads back with simctl.</summary>
    public static string ResultsDirectory => Path.Combine(
        NSSearchPath.GetDirectories(NSSearchPathDirectory.CachesDirectory, NSSearchPathDomain.User).FirstOrDefault()
            ?? throw new InvalidOperationException("The app has no caches directory."),
        "peerless");

    /// <summary>
    /// Records a failure before the run could start (for example, bad launch arguments) in the files the script reads
    /// (<see cref="StartupFailure"/>, shared with Android): a run file with the failure and outcome, and the console
    /// file with the PEERLESS_DONE line it waits for. The file names come from <c>-runFiles</c>, which the script
    /// always passes (the mode whose files it watches), not from <c>-mode</c>, which may be the very argument that
    /// failed. The PEERLESS_DONE line always reaches the console and nothing is thrown; returns false when the files
    /// could not be written.
    /// </summary>
    public static bool RecordStartupFailure(Exception exception) => StartupFailure.Record(
        exception,
        NSUserDefaults.StandardUserDefaults.StringForKey("runFiles"),
        static () => ResultsDirectory,
        static line => Console.WriteLine($"{Tag} {line}"),
        consoleFileTag: Tag);

    public async Task RunAsync()
    {
        using var writer = new ResultWriter(ResultsDirectory, options.ModeName);
        results = writer;
        // Everything after the writer exists runs inside the try, so a startup failure is recorded as outcome: failed
        // (which the script reads) instead of leaving it to time out.
        try
        {
            writer.Note("mode", options.ModeName);
            writer.Note("launchId", options.LaunchId);
            writer.Note("traceRace", options.TraceRace.ToString());
            writer.Note("project", BenchmarkPlan.ProjectId);
            writer.Note("emulator", $"{options.Host}:{options.Port}");
            writer.Note("runtime", RuntimeInformation.FrameworkDescription);
            writer.Note("nativeAot", (!RuntimeFeature.IsDynamicCodeSupported).ToString());
            writer.Note("microsoftIos", typeof(NSObject).Assembly.GetName().Version?.ToString() ?? "unknown");
            writer.Note("firebase", App.FirebaseVersion);
            writer.Note("shimCompiledAgainstFirebase", PeerlessListener.CompiledFirebaseVersion);
            writer.Note("idiom", options.Idiom);
            writer.Note("device", $"{UIDevice.CurrentDevice.Model} {UIDevice.CurrentDevice.SystemName} "
                + $"{UIDevice.CurrentDevice.SystemVersion} {RuntimeInformation.ProcessArchitecture} "
                + $"simulator={ObjCRuntime.Runtime.Arch == ObjCRuntime.Arch.SIMULATOR} "
                + $"model={Environment.GetEnvironmentVariable("SIMULATOR_MODEL_IDENTIFIER") ?? "device"}");
            writer.Note("processors", Environment.ProcessorCount.ToString(CultureInfo.InvariantCulture));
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
                // The app's own switch, set as an app sets it: every listener registered through the public
                // overloads, or as they do, gets full frames from here on.
                AppContext.SetSwitch(PeerlessSwitches.FullQueryFramesName, true);
                writer.Note("fullQueryFramesSwitch", "set");
            }
            writer.Note("stopwatchFrequency", Stopwatch.Frequency.ToString(CultureInfo.InvariantCulture));
            GCMemoryInfo memory = GC.GetGCMemoryInfo();
            writer.Note("gc", $"server={System.Runtime.GCSettings.IsServerGC} latency={System.Runtime.GCSettings.LatencyMode} "
                + $"available={memory.TotalAvailableMemoryBytes}");
            writer.Note("gcConfig", string.Join(' ', GC.GetConfigurationVariables()
                .Where(static pair => pair.Key.Contains("Gen0", StringComparison.Ordinal) || pair.Key is "GCRegionSize" or "GCConserveMem")
                .Select(static pair => $"{pair.Key}={pair.Value}")));

            // A build that fell back from NativeAOT to Mono would still run, and its numbers would mean something else.
            if (RuntimeFeature.IsDynamicCodeSupported)
                throw new BenchmarkCheckException("Dynamic code is supported: this is not a NativeAOT build.");
            // The restated rule the frames are checked against has its own copy of the format's limit.
            if (ChangesBackoff.MaxStructuralChanges != Wire.MaxStructuralChanges)
            {
                throw new BenchmarkCheckException(
                    $"ChangesBackoff.MaxStructuralChanges is {ChangesBackoff.MaxStructuralChanges}, but the format's "
                    + $"limit is {Wire.MaxStructuralChanges}.");
            }

            // On the main queue: NSObject_Disposer drains there, so no finalized peer can leave the table mid-count.
            (int live, int liveAfterDispose, int created, int createdAfterDispose) = (0, 0, 0, 0);
            await Probes.OnMainQueueAsync(() => (live, liveAfterDispose, created, createdAfterDispose) = PeerCensus.Calibrate())
                .ConfigureAwait(false);
            writer.Note("peerCounterCalibration", $"100 new NSObject: live {live:+0;-0}, created {created:+0;-0}; "
                + $"then disposed: live {liveAfterDispose:+0;-0}, created {createdAfterDispose:+0;-0}");
            // Every peer number in the run rests on the counter; one that doesn't count known peers exactly is useless.
            if (live != 100 || created != 100 || liveAfterDispose != -100 || createdAfterDispose != 0)
                throw new BenchmarkCheckException("The peer counter failed its calibration.");

            // A peer re-registered over a stale entry must count as created too (issue #29). Null: the probe peer
            // wasn't collected, so there was nothing to check; that is recorded rather than failed.
            (int Created, int Live)? reregistration = null;
            await Probes.OnMainQueueAsync(() => reregistration = PeerCensus.CalibrateReregistration()).ConfigureAwait(false);
            writer.Note("peerCounterReregistration", reregistration is { } rewrap
                ? $"stale entry re-wrapped: created {rewrap.Created:+0;-0}, live {rewrap.Live:+0;-0}"
                : "not checked (the probe peer was not collected)");
            if (reregistration is { } result && (result.Created != 1 || result.Live != 0))
                throw new BenchmarkCheckException("The peer counter missed a re-registered peer.");

            listening = Connect();
            // Created once per run, inside the try: a host it can't make a URL of fails the run with a reason.
            using var emulatorWriter = new EmulatorWriter(options.Host, options.Port);
            emulator = emulatorWriter;

            if (options.Lifecycle)
            {
                if (!Guid.TryParseExact(options.LaunchId, "N", out _))
                    throw new ArgumentException("Lifecycle checks require a runner launch ID.");
                string collection = $"lifecycle-{options.LaunchId}";
                await Emulator.SeedBatchAsync(collection, 0, 1).ConfigureAwait(false);
                using Query query = Listening.GetCollection(collection);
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
                await VerifyAsync().ConfigureAwait(false);
                if (options.Mode is ListenMode.PeeredChanges or ListenMode.PeerlessChanges)
                    await VerifyChangesAsync().ConfigureAwait(false);
                await DisposeRaceAsync().ConfigureAwait(false);
            }
            else
                writer.Note("verify", "skipped (-verify NO)"); // the script refuses such a run unless told to accept it
            if (options.Workload is { } profile)
            {
                if (!options.Verify || options.Lifecycle || options.StressCycles != 0 ||
                    !Guid.TryParseExact(options.LaunchId, "N", out _))
                    throw new ArgumentException("Workloads require a verified, dedicated runner launch.");
                if (options.Mode is ListenMode.PeeredChanges or ListenMode.PeerlessChanges)
                    throw new ArgumentException($"Workloads don't support {options.ModeName}.");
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
            // The failure first: the script stops reading at the outcome line.
            RunFailure.Publish(exception, writer.Note);
            Report($"PEERLESS_DONE failed: {exception}");
        }
    }

    // A demo- project needs no real credentials; these only have to be well formed.
    private FirebaseFirestore Connect()
    {
        var firebaseOptions = new Options("1:000000000000:ios:0000000000000000", "000000000000")
        {
            ApiKey = "demo-key-not-used-by-the-emulator",
            ProjectId = BenchmarkPlan.ProjectId,
        };
        App.Configure(firebaseOptions);
        App app = App.DefaultInstance ?? throw new InvalidOperationException("The default Firebase app was not configured.");

        FirebaseFirestore firestore = FirebaseFirestore.Create(app);
        firestore.UseEmulatorWithHost(options.Host, options.Port);
        // UseEmulatorWithHost sets only the host; the emulator speaks plain HTTP. Callbacks stay on the main queue.
        FirestoreSettings settings = firestore.Settings;
        settings.SslEnabled = false;
        settings.CacheSettings = new MemoryCacheSettings();
        firestore.Settings = settings;
        return firestore;
    }

    private static (IDisposable Registration, PeeredSampler Sampler) Listen(
        Func<PeeredSampler, IListenerRegistration> listen, ChangedDocuments? changes = null, HarnessWork? harness = null)
    {
        var sampler = new PeeredSampler { Changes = changes, Harness = harness };
        return (new Registration(listen(sampler)), sampler);
    }

    // A measured query listener, in the run's mode. peerless-changes is Peerless as it ships: the frames are the ones
    // the public overloads choose (PeerlessListener.ResolveQueryFrames), and the sampler holds the one state they are
    // decoded against. Its callbacks arrive on the main queue (Connect), which is where the shim sends changes-only
    // frames. The peerless mode is full frames, asked for by name so that no default decides it. When the listener
    // is removed the run file gets its "queryFrames:" line under `label`: which frames it really used and how many of
    // each kind it got. Frames is one of PatternFrames.
    private (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest, string Frames) Listen(
        Query query, string label, bool metadata = false)
    {
        if (options.Mode is ListenMode.Peered or ListenMode.PeeredChanges)
        {
            (IDisposable registration, PeeredSampler sampler) = Listen(
                sampler => metadata ? query.AddSnapshotListener(true, sampler.OnQuery) : query.AddSnapshotListener(sampler.OnQuery),
                options.Mode == ListenMode.PeeredChanges ? new ChangedDocuments() : null, harness);
            return (new NotedRegistration(registration, () => Results.Note("queryFrames", $"{label}: {PatternFrames.Binding}")),
                sampler.Samples, () => sampler.Latest, PatternFrames.Binding);
        }

        QueryFrames frames = options.Mode == ListenMode.PeerlessChanges ? PeerlessListener.ResolveQueryFrames(query) : QueryFrames.Full;
        if (options.Mode == ListenMode.PeerlessChanges && frames != QueryFrames.Changes)
        {
            // The mode's rows are of changes-only frames; full frames under its name would be another mode's figures.
            throw new BenchmarkCheckException(
                $"peerless-changes: a public query listener gets {FramesName(frames)} frames in this process, not "
                + $"changes-only frames (is the {PeerlessSwitches.FullQueryFramesName} switch set?), so the run can't measure them");
        }

        // Both Peerless modes share the sampler variable, and so this method's closure: whatever that keeps alive
        // while the listener lives (the query's peer) is then the same in both, and their settled peer counts differ
        // only by what the frames do.
        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        var peerless = new PeerlessSampler { Frames = state, Harness = harness };
        IDisposable listener = PeerlessListener.Listen(query, peerless.OnSnapshot, peerless.OnError, peerless,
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
        }), peerless.Samples, () => peerless.Latest, FramesName(frames));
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
        Query query, Action<FirestoreQuerySnapshot> onSnapshot, Action<Exception> onError, FrameTotals totals)
    {
        QueryFrames frames = PeerlessListener.ResolveQueryFrames(query);
        QueryFrameState? state = frames == QueryFrames.Full ? null : new QueryFrameState();
        IDisposable listener = PeerlessListener.Listen(query, onSnapshot, onError, observer: null,
            includeMetadataChanges: false, frames: frames, state: state);
        return new NotedRegistration(listener, () => totals.Add(FramesName(frames), state));
    }

    private (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) Listen(DocumentReference document)
    {
        // A document listener has no DocumentChanges and no changes-only frames, so each changes mode does here what
        // its plain mode does.
        if (options.Mode is ListenMode.Peered or ListenMode.PeeredChanges)
        {
            (IDisposable registration, PeeredSampler sampler) = Listen(sampler => document.AddSnapshotListener(sampler.OnDocument));
            return (registration, sampler.Samples, () => sampler.Latest);
        }

        var peerless = new PeerlessSampler();
        return (PeerlessListener.Listen(document, peerless.OnSnapshot, peerless.OnError, peerless), peerless.Samples,
            () => peerless.Latest);
    }

    // Removes the listener. The sampler's latest conversion is kept alive by the shared phase, through the after-remove
    // settle, as an app's view model would keep it.
    private sealed class Registration(IListenerRegistration registration) : IDisposable
    {
        public void Dispose() => registration.Remove();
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

    /// <summary>
    /// Proves both paths are complete and exact on real Firestore data, covering every value kind, including ones the
    /// benchmark documents don't use: what the peered listener reads back must equal <see cref="SeedSpec"/>, which
    /// wrote it, and the same snapshot through Peerless must equal the peered binding's, value for value (as on
    /// Android).
    /// </summary>
    private async Task VerifyAsync()
    {
        const string collection = "verify";
        Report("verify: seeding");
        await BenchmarkPhases.SeedVerifyAsync(this, collection).ConfigureAwait(false);
        Dictionary<string, Dictionary<string, object?>> expected = BenchmarkPhases.VerifyExpected(collection);

        Query query = Listening.GetCollection(collection).OrderedBy(FieldPath.GetDocumentId());
        var model = new TaskCompletionSource<FirestoreSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        var peerless = new TaskCompletionSource<FirestoreSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
        // Every listener registers inside the try, so if one fails to register (Listen throwing, say) the ones before it
        // are still removed.
        IDisposable? registration = null;
        IListenerRegistration? modelRegistration = null;
        IDisposable? peerlessRegistration = null;
        try
        {
            (registration, PeeredSampler sampler) = Listen(sampler => query.AddSnapshotListener(sampler.OnQuery));
            // The two listeners compared below register separately, so their first snapshots needn't be the same one:
            // one may come from the cache before the target is current, the other after. Each keeps its first snapshot
            // from the server instead, which is the same data with the same metadata.
            modelRegistration = query.AddSnapshotListener((snapshot, error) =>
            {
                try
                {
                    if (snapshot is null)
                        model.TrySetException(new InvalidOperationException(error?.LocalizedDescription ?? "No snapshot."));
                    else if (!snapshot.Metadata.IsFromCache)
                        model.TrySetResult(PeeredConversion.Query(snapshot));
                }
                catch (Exception exception)
                {
                    model.TrySetException(exception);
                }
            });
            peerlessRegistration = PeerlessListener.Listen(
                query,
                snapshot =>
                {
                    if (!snapshot.Metadata.IsFromCache)
                        peerless.TrySetResult(snapshot);
                },
                error => peerless.TrySetException(error),
                // Full frames by name: this check is of the full frame against the binding, whatever an app's
                // listener gets.
                observer: null, includeMetadataChanges: false, frames: QueryFrames.Full);

            using var timeout = new CancellationTokenSource(VerifyTimeout);
            // As BenchmarkPhases.NextAsync does, skip a partial snapshot from cache; a server snapshot is compared
            // whatever it holds. The documents compared are that sample's own conversion, not whatever came later.
            Sample sample;
            do
            {
                sample = await sampler.Samples.ReadAsync(timeout.Token).ConfigureAwait(false);
                if (sample.Error is not null)
                    throw new InvalidOperationException($"Verify listener failed: {sample.Error}");
            }
            while (sample.FromCache && sample.Documents != expected.Count);

            IReadOnlyList<PlainDocument> documents = sample.Converted ?? [];
            string? difference = documents.Count != expected.Count
                ? $"{documents.Count} documents, expected {expected.Count}"
                : documents
                    .Select(document => expected.TryGetValue(document.Path, out Dictionary<string, object?>? fields)
                        ? PlainModel.Difference(fields, document.Fields, document.Path)
                        : $"unexpected document {document.Path}")
                    .FirstOrDefault(static difference => difference is not null);
            string verdict = difference is null
                ? $"read back as written ({documents.Count} documents, {documents.Sum(PlainModel.CountValues)} values)"
                : $"DIFFERENT {difference}";
            results?.Note("verify", verdict.ReplaceLineEndings(" | "));
            Report($"verify: {verdict}");
            if (difference is not null)
                throw new BenchmarkCheckException($"verify: {verdict}");

            FirestoreSnapshot expectedModel = await model.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false);
            FirestoreSnapshot actual = await peerless.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false);
            string? peerlessDifference = SnapshotAssertions.Difference(expectedModel, actual);
            string comparison = peerlessDifference is null
                ? $"identical ({SnapshotAssertions.DocumentCount(expectedModel)} documents, {PeeredConversion.CountValues(expectedModel)} values)"
                : $"DIFFERENT {peerlessDifference}";
            results?.Note("verifyPeerless", comparison.ReplaceLineEndings(" | "));
            Report($"verify peered vs Peerless: {comparison}");
            if (peerlessDifference is not null)
                throw new BenchmarkCheckException($"verify peered vs Peerless: {comparison}");
        }
        finally
        {
            // Each in its own finally, so one that throws can't leave the others running into the later checks.
            try
            {
                registration?.Dispose();
            }
            finally
            {
                try
                {
                    modelRegistration?.Remove();
                }
                finally
                {
                    peerlessRegistration?.Dispose();
                }
            }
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
            results?.Note("verifyChanges", $"FAILED: {why}");
            Report($"verify changes: FAILED: {why}");
            throw;
        }

        results?.Note("verifyChanges", verdict);
        Report($"verify changes: {verdict}");
    }

    // peered-changes: the list built from DocumentChanges must equal a full conversion of every snapshot.
    private Task<string> ChangedDocumentsAsync() => ChangedDocumentsCheck.RunAsync(this, (changes, received) =>
    {
        Query query = Listening.GetCollection(ChangedDocumentsCheck.Collection)
            .OrderedBy("version", descending: true)
            .LimitedTo(ChangedDocumentsCheck.Limit);
        var sampler = new PeeredSampler
        {
            Changes = changes,
            CompareInFull = true,
            WorkloadSink = (sample, _) => received(sample.Error),
        };
        return new Registration(query.AddSnapshotListener(sampler.OnQuery));
    });

    // peerless-changes: two Peerless listeners on the scenario's query, one with full frames and one with changes-only
    // frames, must report the same snapshot for every event: documents, order, each document's metadata and the
    // snapshot's. The changes listener never backs off here, so every event that can be a changes-only frame is one,
    // however much of the five-document result it changes.
    private async Task<string> ChangesFramesAsync()
    {
        var state = new QueryFrameState();
        // All written on the callback thread (the main queue's) only, and read here once both listeners are removed.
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
                // Both in one turn of the main queue, the full listener first: Firestore then calls them in that
                // order for each event, on that queue, so the full listener already holds an event's snapshot when
                // the changes listener is given the same event. The main queue is also where the shim sends
                // changes-only frames at all.
                await Probes.OnMainQueueAsync(() =>
                {
                    Query query = Listening.GetCollection(ChangedDocumentsScenario.Collection)
                        .OrderedBy("version", descending: true)
                        .LimitedTo(ChangedDocumentsScenario.Limit);
                    fullListener = PeerlessListener.Listen(query, snapshot => full = snapshot,
                        error => received($"the full-frame listener failed: {error.GetType().Name}: {error.Message}"),
                        observer: null, includeMetadataChanges: false, frames: QueryFrames.Full);
                    try
                    {
                        changesListener = PeerlessListener.Listen(query, snapshot => OnChanges(snapshot, received),
                            error => received($"the changes listener failed: {error.GetType().Name}: {error.Message}"),
                            observer: null, includeMetadataChanges: false, frames: QueryFrames.ChangesAlways, state: state);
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

    private async Task StressAsync()
    {
        const string collection = "listener-stress";
        await Emulator.SeedBatchAsync(collection, 0, 1).ConfigureAwait(false);
        using Query query = Listening.GetCollection(collection);
        static Task OnMain(Action action) => Probes.OnMainQueueAsync(action);
        // Listeners as an app registers them, so the stress run is of the frames an app gets.
        var frames = new FrameTotals();
        IDisposable ListenStress(int id, Action<long> frame, Action<Exception> error) =>
            ListenAsAnApp(query, snapshot =>
            {
                if (snapshot.Documents.Count == 1)
                    frame(snapshot.Documents[0].Fields["version"].AsInteger());
                else
                    frame(-1);
            }, error, frames);

        var stress = new ListenerStress(OnMain, ListenStress,
            version => PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), version)(),
            point => SettleAsync("stress", options.StressCycles, point),
            message => results!.Note("stress", message));
        try
        {
            await stress.Run(options.StressCycles, options.StressSeed).ConfigureAwait(false);
        }
        finally
        {
            Results.Note("queryFrames", frames.Describe("stress"));
        }
    }

    private sealed class RaceTrace(string launchId, int listener, Action<string> log) : IFrameObserver
    {
        public void Write(string stage) =>
            log($"race launch={launchId} listener={listener} ns={PeerlessListener.NowNanoseconds()} {stage}");

        public void Arrived(in FrameArrival arrival) => Write($"arrived bytes={arrival.Length}");

        public void Completed() => Write("callback returned");

        public void Skipped() => Write("frame not raised");
    }

    /// <summary>
    /// Checks PeerlessListener's removal contract under load, as on Android: disposed from a thread-pool thread while
    /// frames keep arriving, no callback may still be running when Dispose returns, and none may start after it. Every
    /// other round disposes while a callback is certainly running (Dispose must wait for it). Then one listener disposes
    /// itself from inside its callback, which must neither deadlock nor see another frame.
    /// </summary>
    private async Task DisposeRaceAsync()
    {
        const string collection = "dispose-race";
        const int iterations = 20;
        Report("dispose race: seeding");
        await BenchmarkPhases.SeedAsync(this, collection, 50).ConfigureAwait(false);
        Query query = Listening.GetCollection(collection);
        int violations = 0;
        int disposedMidCallback = 0;

        for (int iteration = 0; iteration < iterations; iteration++)
        {
            int inside = 0;
            int returned = 0;
            int frames = 0;
            bool forceMidCallback = iteration % 2 == 0;
            var flowing = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            RaceTrace? trace = options.TraceRace ? new RaceTrace(options.LaunchId, iteration, Log) : null;
            trace?.Write($"registering midCallback={forceMidCallback}");
            if (trace is not null)
            {
                // A crash during registration must not tag callbacks from a later process.
                using var identity = NSDictionary.FromObjectAndKey(
                    new NSString($"race launch={options.LaunchId} listener={iteration}"), new NSString("identity"));
                NSUserDefaults.StandardUserDefaults.SetVolatileDomain(identity, "peerless.race");
            }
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
                    observer: trace,
                    // The removal contract is the same for every kind of frame; full ones are asked for by name.
                    includeMetadataChanges: false,
                    frames: QueryFrames.Full);
            }
            finally
            {
                if (trace is not null)
                    NSUserDefaults.StandardUserDefaults.RemoveVolatileDomain("peerless.race");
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

        // Disposal from inside a callback, on the callback thread (the main queue).
        int selfCallbacks = 0;
        var selfDisposed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        IDisposable? self = null;
        await Probes.OnMainQueueAsync(() => self = PeerlessListener.Listen(
            query,
            _ =>
            {
                if (Interlocked.Increment(ref selfCallbacks) > 1)
                    Interlocked.Increment(ref violations);
                self?.Dispose();
                selfDisposed.TrySetResult();
            },
            error => selfDisposed.TrySetException(error))).ConfigureAwait(false);
        await selfDisposed.Task.WaitAsync(VerifyTimeout).ConfigureAwait(false);
        for (int write = 0; write < 5; write++)
            await PrepareUpdate(collection, BenchmarkPlan.DocumentId(write), 1000 + write)().ConfigureAwait(false);

        await Task.Delay(300).ConfigureAwait(false);
        string verdict = violations == 0
            ? $"ok ({iterations} disposals from the thread pool while frames arrived, {disposedMidCallback} of them while a callback was running; one from inside a callback)"
            : $"VIOLATED {violations} times";
        results?.Note("disposeRace", verdict);
        Report($"dispose race: {verdict}");
        if (violations != 0)
            throw new BenchmarkCheckException($"dispose race: {verdict}");
    }

    // IBenchmarkPlatform: the shared phases drive these.

    public Task SeedBatchAsync(string collection, int start, int count) =>
        Emulator.SeedBatchAsync(collection, start, count);

    public Task SeedEveryKindAsync(string collection, string documentId) =>
        Emulator.SeedEveryKindAsync(collection, documentId);

    public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToCollection(string collection)
    {
        framesDue = options.Mode == ListenMode.PeerlessChanges;
        partialFirst = false;
        patternListening = false;
        (IDisposable registration, ChannelReader<Sample> samples, Func<object?> latest, _) =
            Listen(Listening.GetCollection(collection), collection);
        return (registration, samples, latest);
    }

    public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToDocument(
        string collection, string documentId)
    {
        framesDue = false;
        patternListening = false;
        return Listen(Listening.GetCollection(collection).GetDocument(documentId));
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
        // Both in one turn of the main queue, the watching listener first: Firestore then calls them in that order
        // for each snapshot, on that queue.
        await Probes.OnMainQueueAsync(() =>
        {
            Query query = Listening.GetCollection(collection);
            if (limit > 0)
                query = query.OrderedBy("name").LimitedTo(limit);
            var watcher = new ViewWatcher(harness);
            var watched = new Registration(query.AddSnapshotListener(true, watcher.OnQuery));
            try
            {
                (IDisposable registration, ChannelReader<Sample> samples, Func<object?> latest, string frames) =
                    Listen(query, collection, metadata);
                pattern = new PatternListener<Sample>(new ListenerPair(watched, registration), samples, watcher.Events,
                    latest, frames);
            }
            catch
            {
                watched.Dispose();
                throw;
            }
        }).ConfigureAwait(false);
        return pattern!;
    }

    public Func<Task> PrepareLocalUpdate(string collection, IReadOnlyList<string> documentIds, long version)
    {
        // Everything but handing the batch over happens here, so the step measures the write's snapshots and not
        // the making of the batch.
        WriteBatch batch = Listening.CreateBatch();
        try
        {
            using CollectionReference parent = Listening.GetCollection(collection);
            using NSNumber value = NSNumber.FromInt64(version);
            var fields = new Dictionary<object, object> { ["version"] = value };
            foreach (string documentId in documentIds)
            {
                using DocumentReference document = parent.GetDocument(documentId);
                batch.UpdateData(fields, document);
            }
        }
        catch
        {
            batch.Dispose();
            throw;
        }

        return () =>
        {
            var acknowledged = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using (batch)
            {
                batch.Commit(error =>
                {
                    if (error is null)
                        acknowledged.TrySetResult();
                    else
                        acknowledged.TrySetException(new NSErrorException(error));
                });
            }

            return acknowledged.Task;
        };
    }

    public Func<Task> PrepareEnter(string collection, IReadOnlyList<EnteringDocument> documents, long version) =>
        Emulator.PrepareEntering(collection, documents, version);

    public Task SetNetworkAsync(bool enabled) => SetNetwork(enabled);

    public async Task<CallbackThreadCpu> CallbackThreadCpuAsync()
    {
        (long total, long own) = (0, 0);
        await Probes.OnMainQueueAsync(() => (total, own) = (Probes.ThreadCpuNanos(), harness.Nanos)).ConfigureAwait(false);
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
        // frame it was: compare-ios.py reads these lines to tell which kind of frame a row measured, and must not
        // take a failed run's row for one the rule sent.
        Results.Note("bulk",
            $"{kind} {sequence}: {arrived} of {size} documents changed in the callback; {how}"
            + (sample.Native is { } native ? $"; {native.FrameBytes} bytes" : string.Empty)
            + (wrong is null ? string.Empty : "; failed the check"));
        if (wrong is not null)
            throw new BenchmarkCheckException($"bulk: {kind} {sequence}: {wrong}");
    }

    public async Task SettleAsync(string phase, int size, string point)
    {
        SettledReading reading = await Probes.SettleAsync().ConfigureAwait(false);
        results?.Settled(phase, size, point, reading);
        Log($"settled {phase} {size} {point}: peers={reading.Peers} alive={reading.AlivePeers} "
            + $"heap={reading.HeapBytes} [{reading.LargestKinds}]");
    }

    public void Unsettled(string phase, int size, string point)
    {
        (int entries, int alive, string largest) = PeerCensus.Take();
        Log($"unsettled {phase} {size} {point}: peers={entries} alive={alive} [{largest}]");
    }

    // Its column keeps the name write_to_callback_ms that the committed iOS runs use; it ends when the snapshot is fully
    // converted, as on Android (write_to_done_ms).
    public void Record(string phase, int size, int sequence, string kind, Sample sample, double? writeToDoneMilliseconds)
    {
        results?.Sample(phase, size, sequence, kind, sample, writeToDoneMilliseconds);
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
        Log(message);
        status(message);
    }

    public void Progress(string message) => Log(message);

    private void Log(string message)
    {
        Console.WriteLine($"{Tag} {message}");
        results?.Log(message);
    }
}
