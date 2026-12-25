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
/// through the Objective-C shim.
/// </summary>
internal enum ListenMode
{
    Peered,
    PeeredChanges,
    Peerless,
}

/// <summary>
/// Where the run reaches the Firestore emulator, how it listens and how much it does. Read from the launch arguments,
/// which NSUserDefaults exposes as keys: <c>-mode peerless -port 8181 -sizes 10,100 -updates 5 -verify NO</c>.
/// </summary>
internal sealed record BenchmarkOptions(string Host, int Port, ListenMode Mode, BenchmarkPlan Plan, bool Verify,
    string LaunchId, bool TraceRace, bool FailRace, int StressCycles, int StressSeed, bool Lifecycle, string? Workload)
{
    public bool FailRace { get; } = FailRace && (!TraceRace || !Verify)
        ? throw new ArgumentException("failRace requires traceRace and verification enabled.")
        : FailRace;

    // Options are created on the scene's main thread, before the background runner starts.
    public string Idiom { get; } = UIDevice.CurrentDevice.UserInterfaceIdiom.ToString();

    public string ModeName => Mode switch
    {
        ListenMode.Peered => "peered",
        ListenMode.PeeredChanges => "peered-changes",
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
            Text("workload"));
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
internal sealed partial class BenchmarkRunner(BenchmarkOptions options, Action<string> status) : IBenchmarkPlatform<Sample>
{
    public const string Tag = "PeerlessBench";

    private static readonly TimeSpan VerifyTimeout = TimeSpan.FromSeconds(60);

    private ResultWriter? results;
    private FirebaseFirestore? listening;
    private EmulatorWriter? emulator;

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
                var check = new ListenerLifecycle(
                    (frame, error) => PeerlessListener.Listen(query,
                        snapshot => frame(snapshot.Documents.Count switch
                        {
                            0 when snapshot.Metadata.IsFromCache => -1,
                            1 => snapshot.Documents[0].Fields["version"].AsInteger(),
                            _ => -2,
                        }), error),
                    message => writer.Note("lifecycle", message),
                    () => SettleAsync("lifecycle", 1, "after"));
                await check.Run().ConfigureAwait(false);
            }

            if (options.StressCycles != 0)
                await StressAsync().ConfigureAwait(false);

            if (options.Verify)
            {
                await VerifyAsync().ConfigureAwait(false);
                if (options.Mode == ListenMode.PeeredChanges)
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
                if (options.Mode == ListenMode.PeeredChanges)
                    throw new ArgumentException("Workloads don't support peered-changes.");
                await RunWorkload(profile, writer).ConfigureAwait(false);
            }
            else
                await BenchmarkPhases.RunAsync(this, options.Plan).ConfigureAwait(false);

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
        Func<PeeredSampler, IListenerRegistration> listen, ChangedDocuments? changes = null)
    {
        var sampler = new PeeredSampler { Changes = changes };
        return (new Registration(listen(sampler)), sampler);
    }

    private (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) Listen(Query query)
    {
        if (options.Mode is ListenMode.Peered or ListenMode.PeeredChanges)
        {
            (IDisposable registration, PeeredSampler sampler) = Listen(sampler => query.AddSnapshotListener(sampler.OnQuery),
                options.Mode == ListenMode.PeeredChanges ? new ChangedDocuments() : null);
            return (registration, sampler.Samples, () => sampler.Latest);
        }

        var peerless = new PeerlessSampler();
        return (PeerlessListener.Listen(query, peerless.OnSnapshot, peerless.OnError, peerless), peerless.Samples,
            () => peerless.Latest);
    }

    private (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) Listen(DocumentReference document)
    {
        // A document listener has no DocumentChanges, so both ordinary modes do the same here.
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
                error => peerless.TrySetException(error));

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

    // Only for peered-changes runs: the list built from DocumentChanges must equal a full conversion of every snapshot.
    private async Task VerifyChangesAsync()
    {
        Report("verify changes: seeding");
        string verdict = await ChangedDocumentsCheck.RunAsync(this, (changes, received) =>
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
        }).ConfigureAwait(false);
        results?.Note("verifyChanges", verdict);
        Report($"verify changes: {verdict}");
    }

    private async Task StressAsync()
    {
        const string collection = "listener-stress";
        await Emulator.SeedBatchAsync(collection, 0, 1).ConfigureAwait(false);
        using Query query = Listening.GetCollection(collection);
        static Task OnMain(Action action) => Probes.OnMainQueueAsync(action);
        IDisposable ListenStress(int id, Action<long> frame, Action<Exception> error) =>
            PeerlessListener.Listen(query, snapshot =>
            {
                if (snapshot.Documents.Count == 1)
                    frame(snapshot.Documents[0].Fields["version"].AsInteger());
                else
                    frame(-1);
            }, error);

        var stress = new ListenerStress(OnMain, ListenStress,
            version => PrepareUpdate(collection, BenchmarkPlan.DocumentId(0), version)(),
            point => SettleAsync("stress", options.StressCycles, point),
            message => results!.Note("stress", message));
        await stress.Run(options.StressCycles, options.StressSeed).ConfigureAwait(false);
    }

    private sealed class RaceTrace(string launchId, int listener, Action<string> log) : IFrameObserver
    {
        public void Write(string stage) =>
            log($"race launch={launchId} listener={listener} ns={PeerlessListener.NowNanoseconds()} {stage}");

        public void Arrived(in FrameArrival arrival) => Write($"arrived bytes={arrival.Length}");

        public void Completed() => Write("callback returned");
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
                    observer: trace);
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
        return Listen(Listening.GetCollection(collection));
    }

    public (IDisposable Registration, ChannelReader<Sample> Samples, Func<object?> Latest) ListenToDocument(
        string collection, string documentId)
    {
        return Listen(Listening.GetCollection(collection).GetDocument(documentId));
    }

    public Func<Task> PrepareUpdate(string collection, string documentId, long version) =>
        Emulator.PrepareUpdate(collection, documentId, version);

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
    public void Record(string phase, int size, int sequence, string kind, Sample sample, double? writeToDoneMilliseconds) =>
        results?.Sample(phase, size, sequence, kind, sample, writeToDoneMilliseconds);

    public void Report(string message)
    {
        Log(message);
        status(message);
    }

    private void Log(string message)
    {
        Console.WriteLine($"{Tag} {message}");
        results?.Log(message);
    }
}
