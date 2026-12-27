using System.Threading.Channels;
using AdamE.Firestore.Peerless.iOS;
using Firebase.CloudFirestore;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// One snapshot, measured. Wall and CPU run from the earliest point each mode can see (peered: entry into the .NET
/// listener, after the binding has made the snapshot's own peer; Peerless: entry into the Objective-C listener) to
/// the snapshot fully converted into .NET values.
/// </summary>
internal sealed record Sample(
    bool FromCache,
    int Documents,
    int Values,
    bool OnMainThread,
    long DoneTimestamp,
    double WallMicroseconds,
    double ThreadCpuMicroseconds,
    long AllocatedBytes,
    int PeersBefore,
    int PeersAfter,
    int PeersPeak,
    int PeersCreated,
    int Gen0Collections,
    int Gen1Collections,
    int Gen2Collections,
    double GcPauseMicroseconds,
    NativeSide? Native,
    string? Error) : IPatternSample
{
    /// <summary>
    /// Set for a frame the app was not shown: no callback ran, and the sample is of applying the frame to the result
    /// the listener keeps.
    /// </summary>
    public bool NotRaised { get; init; }

    int? IPatternSample.FrameBytes => Native?.FrameBytes;

    /// <summary>The documents this snapshot converted to (not written to the results; the verify phase compares them).</summary>
    public IReadOnlyList<PlainDocument>? Converted { get; init; }

    /// <summary>Peerless in changes mode only: the listener's frame totals once this callback's frame was applied.</summary>
    public FrameCounts? Frames { get; init; }

    /// <summary>
    /// A peered-changes query listener only: how many <c>DocumentChanges</c> this callback applied to its list.
    /// </summary>
    public int? ChangesApplied { get; init; }

    /// <summary>
    /// Peerless in changes mode only: the result this very callback's frame gave, so the runner checks the callback
    /// it measured and not whatever the listener holds by then.
    /// </summary>
    public FirestoreQuerySnapshot? Rebuilt { get; init; }

    public static Sample Build(
        bool fromCache,
        int documents,
        int values,
        ProbeReading before,
        ProbeReading after,
        int peak,
        string? error,
        NativeSide? native = null,
        double? wallMicroseconds = null,
        double? threadCpuMicroseconds = null,
        FrameCounts? frames = null,
        FirestoreQuerySnapshot? rebuilt = null,
        bool notRaised = false) =>
        new(
            fromCache,
            documents,
            values,
            Probes.IsMainThread,
            after.Timestamp,
            wallMicroseconds ?? Probes.Microseconds(before.Timestamp, after.Timestamp),
            threadCpuMicroseconds ?? (after.ThreadCpuNanos - before.ThreadCpuNanos) / 1000.0,
            after.AllocatedBytes - before.AllocatedBytes,
            before.Peers,
            after.Peers,
            Math.Max(peak, after.Peers),
            after.PeersCreated - before.PeersCreated,
            after.Gen0 - before.Gen0,
            after.Gen1 - before.Gen1,
            after.Gen2 - before.Gen2,
            (after.GcPause - before.GcPause).TotalMicroseconds,
            native,
            error)
        {
            Frames = frames,
            Rebuilt = rebuilt,
            NotRaised = notRaised,
        };
}

/// <summary>Peerless only: what happened before .NET was entered, and the .NET side's share.</summary>
/// <param name="ToDotnetMicroseconds">Objective-C callback entry to .NET entry: encoding and the call.</param>
/// <param name="EncodeMicroseconds">Wall time encoding the frame.</param>
/// <param name="EncodeCpuMicroseconds">Thread CPU time encoding the frame.</param>
/// <param name="DataMicroseconds">Of the encoding, the time inside Firestore's <c>snapshot.data</c>.</param>
/// <param name="DotnetMicroseconds">.NET entry to fully decoded.</param>
/// <param name="FrameBytes">The frame's size.</param>
internal sealed record NativeSide(
    double ToDotnetMicroseconds,
    double EncodeMicroseconds,
    double EncodeCpuMicroseconds,
    double DataMicroseconds,
    double DotnetMicroseconds,
    int FrameBytes);

/// <summary>
/// The peered listener an ordinary app registers, converting each snapshot eagerly on the callback's queue (the main
/// queue, Firestore's default) into the same plain .NET values as Android's peered mode.
/// </summary>
internal sealed class PeeredSampler
{
    private readonly Channel<Sample> samples = Channel.CreateUnbounded<Sample>();

    // The workload sink reads the version from this exact callback before Latest can change.
    public Action<Sample, object?>? WorkloadSink { get; init; }

    private void Publish(Sample sample)
    {
        if (WorkloadSink is null)
            _ = samples.Writer.TryWrite(sample);
        else
            WorkloadSink(sample with { Converted = null }, Latest);
    }

    /// <summary>Set to convert only a query snapshot's <c>DocumentChanges</c>, applied to this list.</summary>
    public ChangedDocuments? Changes { get; init; }

    /// <summary>For the check only: after measuring, compares <see cref="Changes"/> with a full conversion.</summary>
    public bool CompareInFull { get; init; }

    /// <summary>Set to have what a callback does after its last probe counted as the harness's work.</summary>
    public HarnessWork? Harness { get; init; }

    // How many changes Changes had applied by the end of the previous callback.
    private int appliedBefore;

    /// <summary>The most recent conversion, kept alive like an app's view model would keep it.</summary>
    public object? Latest { get; private set; }

    public ChannelReader<Sample> Samples => samples.Reader;

    public void OnQuery(QuerySnapshot? snapshot, NSError? error) => Convert(snapshot, error);

    public void OnDocument(DocumentSnapshot? snapshot, NSError? error) => Convert(snapshot, error);

    private void Convert(NSObject? snapshot, NSError? error)
    {
        ProbeReading before = ProbeReading.Take();
        int peak = before.Peers;
        string? failure = error is null ? null : $"{error.Code}: {error.LocalizedDescription}";
        bool fromCache = false;
        int? applied = null;
        List<PlainDocument>? documents = null;
        try
        {
            switch (snapshot)
            {
                case QuerySnapshot query when Changes is not null:
                    PlainValues.ApplyChanges(query, Changes, ref peak);
                    documents = Changes.Documents;
                    break;
                case QuerySnapshot query:
                    documents = PlainValues.Query(query, ref peak);
                    break;
                case DocumentSnapshot document:
                    documents = [PlainValues.Document(document)];
                    break;
            }
        }
        catch (Exception exception)
        {
            failure = exception.ToString();
        }

        ProbeReading after = ProbeReading.Take();

        // Bookkeeping outside the measured window, as on Android: the metadata and Exists reads are the harness's own
        // native calls, so neither counts as conversion cost.
        try
        {
            fromCache = snapshot switch
            {
                QuerySnapshot query => query.Metadata.IsFromCache,
                DocumentSnapshot document => document.Metadata.IsFromCache,
                _ => false,
            };
            // A missing document converts to none, so NextAsync doesn't take it for the document it waits for.
            if (snapshot is DocumentSnapshot single && documents is not null && !single.Exists)
                documents = [];
            if (Changes is not null && snapshot is QuerySnapshot)
            {
                int total = Changes.Added + Changes.Removed + Changes.Moved + Changes.Replaced;
                applied = total - appliedBefore;
                appliedBefore = total;
            }

            if (CompareInFull && failure is null && Changes is not null && snapshot is QuerySnapshot whole)
            {
                int ignored = 0;
                failure = Changes.Difference(PlainValues.Query(whole, ref ignored));
            }
        }
        catch (Exception exception)
        {
            failure ??= exception.ToString();
        }

        Latest = documents ?? Latest;
        Publish(Sample.Build(
            fromCache,
            documents?.Count ?? 0,
            documents?.Sum(PlainModel.CountValues) ?? 0,
            before,
            after,
            peak,
            failure) with { Converted = documents, ChangesApplied = applied });
        Harness?.Add(after.ThreadCpuNanos, Probes.ThreadCpuNanos());
    }
}

/// <summary>
/// A Peerless listener: the Objective-C shim encodes each snapshot the app is shown as one frame, which .NET decodes.
/// With changes-only frames the shim may also send a frame the app is not shown, which is a sample of its own
/// (<see cref="Sample.NotRaised"/>), and for some snapshots it sends nothing, which reaches nobody here.
/// </summary>
internal sealed class PeerlessSampler : IFrameObserver
{
    private readonly Channel<Sample> samples = Channel.CreateUnbounded<Sample>();

    // The workload sink reads the version from this exact callback before Latest can change.
    public Action<Sample, object?>? WorkloadSink { get; init; }

    private void Publish(Sample sample)
    {
        if (WorkloadSink is null)
            _ = samples.Writer.TryWrite(sample);
        else
            WorkloadSink(sample with { Converted = null }, Latest);
    }

    /// <summary>
    /// Set for a query listener in changes mode: the state its frames are decoded against, one per registration. The
    /// sampler only reads its counters, after the callback's last probe.
    /// </summary>
    public QueryFrameState? Frames { get; init; }

    /// <summary>Set to have what a callback does after its last probe counted as the harness's work.</summary>
    public HarnessWork? Harness { get; init; }

    /// <summary>Frames that reached .NET, shown to the app or not. Written on the callback thread only.</summary>
    public long FramesArrived { get; private set; }

    /// <summary>Frames the app was not shown, each of which is a callback that did not run.</summary>
    public long SkippedCallbacks { get; private set; }

    private FrameArrival arrival;
    private ProbeReading before;
    private FirestoreSnapshot? pending;
    private string? failure;

    public FirestoreSnapshot? Latest { get; private set; }

    public ChannelReader<Sample> Samples => samples.Reader;

    public void OnSnapshot(FirestoreSnapshot snapshot) => pending = snapshot;

    public void OnError(Exception exception)
    {
        failure = exception is FirestoreListenException listen
            ? $"{listen.Code}: {listen.Message}"
            : $"{exception.GetType().Name}: {exception.Message}";
        Publish(Sample.Build(false, 0, 0, ProbeReading.Take(), ProbeReading.Take(), 0, failure));
    }

    public void Arrived(in FrameArrival frame)
    {
        before = ProbeReading.Take();
        arrival = frame;
        pending = null;
        FramesArrived++;
    }

    // A frame the app isn't shown: no callback ran. It is measured as a callback is, from the Objective-C listener's
    // entry to the frame applied to the result the listener keeps, and published as a sample of its own that says
    // so. A workload counts callbacks through its sink, and this was none.
    public void Skipped()
    {
        ProbeReading after = ProbeReading.Take();
        long done = PeerlessListener.NowNanoseconds();
        long doneCpu = PeerlessListener.ThreadCpuNanoseconds();
        SkippedCallbacks++;
        if (WorkloadSink is null)
            Publish(Measured(after, done, doneCpu, snapshot: null, notRaised: true));
        Harness?.Add(doneCpu, Probes.ThreadCpuNanos());
    }

    public void Completed()
    {
        ProbeReading after = ProbeReading.Take();
        long done = PeerlessListener.NowNanoseconds();
        // Read with done, before the harness counts documents and values below, so that counting isn't billed to
        // Peerless (peered mode also takes its readings before counting).
        long doneCpu = PeerlessListener.ThreadCpuNanoseconds();
        FirestoreSnapshot? snapshot = pending;
        Latest = snapshot ?? Latest;
        Publish(Measured(after, done, doneCpu, snapshot, notRaised: false));
        Harness?.Add(doneCpu, Probes.ThreadCpuNanos());
    }

    private Sample Measured(ProbeReading after, long done, long doneCpu, FirestoreSnapshot? snapshot, bool notRaised)
    {
        var native = new NativeSide(
            (arrival.ArrivedNanos - arrival.StartNanos) / 1000.0,
            arrival.EncodeNanos / 1000.0,
            arrival.EncodeCpuNanos / 1000.0,
            arrival.DataNanos / 1000.0,
            (done - arrival.ArrivedNanos) / 1000.0,
            arrival.Length);
        // Read after the last probe and both clocks, like everything from here on, so neither the time nor the
        // allocation recorded for the callback includes it. The frame has been applied by now: decoding commits to
        // the state before the snapshot is handed over.
        FrameCounts? frames = Frames is { } state
            ? new FrameCounts(state.FullFrames, state.ChangesFrames,
                state.Added + state.Removed + state.Moved + state.Replaced, state.NotRaisedFrames)
            : null;
        // A workload keeps its samples, and must not keep every result with them.
        FirestoreQuerySnapshot? rebuilt = Frames is null || WorkloadSink is not null ? null : snapshot as FirestoreQuerySnapshot;
        if (notRaised)
        {
            // The result the listener keeps, which the frame has just changed, is all there is to count.
            return Sample.Build(
                Frames?.UniformFromCache ?? false, Frames?.Documents?.Length ?? 0, 0,
                before,
                after,
                after.Peers,
                error: null,
                native,
                wallMicroseconds: (done - arrival.StartNanos) / 1000.0,
                threadCpuMicroseconds: (doneCpu - arrival.StartCpuNanos) / 1000.0,
                frames,
                notRaised: true);
        }

        return Sample.Build(
            snapshot?.Metadata.IsFromCache ?? false,
            // As in peered mode, a missing document counts as no documents, so the phase skips it as partial.
            snapshot switch
            {
                null => 0,
                FirestoreDocumentSnapshot document => document.Document.Exists ? 1 : 0,
                _ => SnapshotAssertions.DocumentCount(snapshot),
            },
            snapshot is null ? 0 : PeeredConversion.CountValues(snapshot),
            before,
            after,
            after.Peers,
            snapshot is null ? failure ?? "The frame did not decode." : null,
            native,
            wallMicroseconds: (done - arrival.StartNanos) / 1000.0,
            threadCpuMicroseconds: (doneCpu - arrival.StartCpuNanos) / 1000.0,
            frames,
            rebuilt);
    }
}

/// <summary>
/// The pattern phases' second listener (<see cref="IPatternPlatform{TSample}.ListenToPatternAsync"/>): registered
/// with metadata changes through the ordinary binding, it hears every snapshot of the query's view and reads only
/// its size and metadata. Both peers are released before it returns, so it leaves none behind. What it does is the
/// harness's work.
/// </summary>
internal sealed class ViewWatcher(HarnessWork harness)
{
    private readonly Channel<ViewEvent> events = Channel.CreateUnbounded<ViewEvent>();

    public ChannelReader<ViewEvent> Events => events.Reader;

    public void OnQuery(QuerySnapshot? snapshot, NSError? error)
    {
        long entered = Probes.ThreadCpuNanos();
        try
        {
            if (snapshot is null)
            {
                _ = events.Writer.TryWrite(new ViewEvent(0, false, false,
                    error is null ? "No snapshot." : $"{error.Code}: {error.LocalizedDescription}"));
                return;
            }

            using SnapshotMetadata metadata = snapshot.Metadata;
            _ = events.Writer.TryWrite(new ViewEvent((int)snapshot.Count, metadata.HasPendingWrites, metadata.IsFromCache));
            snapshot.Dispose();
        }
        catch (Exception exception)
        {
            _ = events.Writer.TryWrite(new ViewEvent(0, false, false, exception.ToString()));
        }
        finally
        {
            harness.Add(entered, Probes.ThreadCpuNanos());
        }
    }
}
