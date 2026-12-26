using System.Diagnostics;
using System.Threading.Channels;
using AdamE.Firestore.Peerless.Android;
using Firebase.Firestore;
using AdamE.Firestore.Peerless.Android.Shim;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// One snapshot, measured. Wall and thread CPU run from the earliest point each mode can see (peered: entry into the
/// .NET listener; peerless: entry into the Java listener) to the snapshot fully converted into .NET values.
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
    int GlobalReferencesBefore,
    int GlobalReferencesAfter,
    int GlobalReferencesPeak,
    int WeakGlobalReferencesBefore,
    int WeakGlobalReferencesAfter,
    int Gen0Collections,
    int Gen1Collections,
    int Gen2Collections,
    double GcPauseMicroseconds,
    JavaSide? Java,
    string? Error,
    FrameCounts? Frames = null,
    int? ChangesApplied = null,
    FirestoreQuerySnapshot? Rebuilt = null) : IBenchmarkSample;

/// <summary>
/// Peerless in changes mode only: the listener's own totals (<see cref="QueryFrameState"/>) once this callback's
/// frame was applied. Never written to the samples file; the runner checks and notes them. Such a sample also has
/// <see cref="Sample.Rebuilt"/>, the result this very callback's frame gave, so the runner checks the callback it
/// measured and not whatever the listener holds by then.
/// </summary>
/// <param name="Full">Full frames applied so far.</param>
/// <param name="Changes">Changes-only frames applied so far.</param>
/// <param name="Applied">Changes those frames have listed so far: documents added, removed, moved or replaced.</param>
internal readonly record struct FrameCounts(long Full, long Changes, long Applied);

/// <summary>Peerless only: what happened before .NET was entered.</summary>
/// <param name="ToDotnetMicroseconds">Java callback entry to .NET entry: encode, copy into the buffer, JNI call.</param>
/// <param name="EncodeMicroseconds">Wall time encoding the frame.</param>
/// <param name="EncodeCpuMicroseconds">Thread CPU time encoding the frame.</param>
/// <param name="DotnetMicroseconds">.NET entry to fully decoded.</param>
/// <param name="FrameBytes">The frame's size.</param>
/// <param name="DispatchMicroseconds">Optional interval from executor submission to Java callback entry.</param>
internal sealed record JavaSide(
    double ToDotnetMicroseconds,
    double EncodeMicroseconds,
    double EncodeCpuMicroseconds,
    double DotnetMicroseconds,
    int FrameBytes,
    double? DispatchMicroseconds);

internal interface ISampler
{
    ChannelReader<Sample> Samples { get; }

    /// <summary>The most recent conversion, kept alive like an app's view model would keep it.</summary>
    object? Latest { get; }
}

/// <summary>
/// The peered listener an ordinary app registers, converting each snapshot eagerly on the callback thread with
/// step 1's conversion (<see cref="PlainValues"/>), so this baseline is the step 1 baseline.
/// </summary>
internal sealed class PeeredSampler : Java.Lang.Object, IEventListener, ISampler
{
    private readonly Channel<Sample> samples = Channel.CreateUnbounded<Sample>();

    // The workload sink reads the version from this exact callback before Latest can change.
    public Action<Sample, object?>? WorkloadSink { get; init; }

    private void Publish(Sample sample)
    {
        if (WorkloadSink is null)
            _ = samples.Writer.TryWrite(sample);
        else
            WorkloadSink(sample, Latest);
    }

    /// <summary>Set to convert only a query snapshot's <c>DocumentChanges</c>, applied to this list.</summary>
    public ChangedDocuments? Changes { get; init; }

    /// <summary>For the check only: after measuring, compares <see cref="Changes"/> with a full conversion.</summary>
    public bool CompareInFull { get; init; }

    // How many changes Changes had applied by the end of the previous callback.
    private int appliedBefore;

    /// <summary>The most recent conversion, kept alive like an app's view model would keep it.</summary>
    public object? Latest { get; private set; }

    public ChannelReader<Sample> Samples => samples.Reader;

    public void OnEvent(Java.Lang.Object? value, FirebaseFirestoreException? error)
    {
        ProbeReading before = ProbeReading.Take();
        int peak = before.GlobalReferences;
        // ToString, not Message: the message can be null, and the type and code say more.
        string? failure = error?.ToString();
        bool fromCache = false;
        int count = 0;
        int? applied = null;
        List<PlainDocument>? documents = null;
        try
        {
            switch (value)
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
                case null:
                    break;
                default:
                    failure = $"Unexpected snapshot type {value.Class.Name}.";
                    break;
            }
        }
        catch (Exception exception)
        {
            failure = exception.ToString();
        }

        ProbeReading after = ProbeReading.Take();

        // Bookkeeping outside the measured window. The metadata and Exists reads are the harness's own JNI calls, and
        // the metadata peer is released straight away, so neither counts as conversion cost.
        try
        {
            using Firebase.Firestore.SnapshotMetadata? metadata =
                (value as QuerySnapshot)?.Metadata ?? (value as DocumentSnapshot)?.Metadata;
            fromCache = metadata?.IsFromCache ?? false;
            // A missing document (for example an initial snapshot from an empty cache) converts to none, as on iOS, so
            // NextAsync doesn't take it for the document it waits for and skips it as partial.
            if (value is DocumentSnapshot single && documents is not null && !single.Exists())
                documents = [];
            count = documents?.Count ?? 0;
            if (Changes is not null && value is QuerySnapshot)
            {
                int total = Changes.Added + Changes.Removed + Changes.Moved + Changes.Replaced;
                applied = total - appliedBefore;
                appliedBefore = total;
            }

            if (CompareInFull && failure is null && Changes is not null && value is QuerySnapshot whole)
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
        Publish(Samplers.Build(
            fromCache,
            count,
            documents?.Sum(PlainModel.CountValues) ?? 0,
            before, after, Math.Max(peak, after.GlobalReferences),
            Probes.Microseconds(before.Timestamp, after.Timestamp),
            (after.ThreadCpuNanos - before.ThreadCpuNanos) / 1000.0, java: null, failure, changesApplied: applied));
    }
}

/// <summary>
/// Converts the first snapshot that is not from the cache into the Peerless model through the peered binding, to check
/// both paths agree. Cache snapshots are skipped: listeners registered at different moments can each see a different
/// one, but their first server snapshot of data that no longer changes is the same.
/// </summary>
internal sealed class ModelListener : Java.Lang.Object, IEventListener
{
    private readonly TaskCompletionSource<FirestoreSnapshot> first = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task<FirestoreSnapshot> First => first.Task;

    public void OnEvent(Java.Lang.Object? value, FirebaseFirestoreException? error)
    {
        int peak = 0;
        try
        {
            switch (value)
            {
                case QuerySnapshot { Metadata.IsFromCache: true }:
                case DocumentSnapshot { Metadata.IsFromCache: true }:
                    break;
                case QuerySnapshot query:
                    first.TrySetResult(PeeredConversion.Query(query, ref peak));
                    break;
                case DocumentSnapshot document:
                    first.TrySetResult(PeeredConversion.DocumentSnapshot(document));
                    break;
                default:
                    first.TrySetException(new InvalidOperationException(error?.Message ?? "No snapshot."));
                    break;
            }
        }
        catch (Exception exception)
        {
            first.TrySetException(exception);
        }
    }
}

/// <summary>A Peerless listener: the Java shim encodes, .NET decodes one frame per snapshot.</summary>
internal sealed class PeerlessSampler : IFrameObserver, ISampler
{
    private readonly Channel<Sample> samples = Channel.CreateUnbounded<Sample>();

    // The workload sink reads the version from this exact callback before Latest can change.
    public Action<Sample, object?>? WorkloadSink { get; init; }

    private void Publish(Sample sample)
    {
        if (WorkloadSink is null)
            _ = samples.Writer.TryWrite(sample);
        else
            WorkloadSink(sample, Latest);
    }

    public bool TimeDispatch { get; init; }

    /// <summary>
    /// Set for a query listener in changes mode: the state its frames are decoded against, one per registration. The
    /// sampler only reads its counters, after the callback's last probe.
    /// </summary>
    public QueryFrameState? Frames { get; init; }

    private FrameArrival arrival;
    private ProbeReading before;
    private FirestoreSnapshot? pending;
    private string? failure;

    public FirestoreSnapshot? Latest { get; private set; }

    object? ISampler.Latest => Latest;

    public ChannelReader<Sample> Samples => samples.Reader;

    public void OnSnapshot(FirestoreSnapshot snapshot) => pending = snapshot;

    public void OnError(Exception exception)
    {
        failure = exception is FirestoreListenException firestore
            ? $"{firestore.Code}: {firestore.Message}"
            : $"{exception.GetType().Name}: {exception.Message}";
        Publish(Samplers.Build(false, 0, 0, ProbeReading.Take(), ProbeReading.Take(), 0, 0, 0, null, failure));
    }

    public void Arrived(in FrameArrival frame)
    {
        before = ProbeReading.Take();
        arrival = frame;
        pending = null;
    }

    // A frame the app isn't shown: no callback ran, so it gives no sample, and what encoding, decoding and applying it
    // cost is in no row. Its changes are in the state's counters, so the next sample's FrameCounts include them.
    public void Skipped()
    {
    }

    public void Completed()
    {
        ProbeReading after = ProbeReading.Take();
        double startToArrival = (Samplers.Nanoseconds(arrival.ArrivedTimestamp) - arrival.StartNanos) / 1000.0;
        double startToDone = (Samplers.Nanoseconds(after.Timestamp) - arrival.StartNanos) / 1000.0;
        var java = new JavaSide(
            startToArrival,
            arrival.EncodeNanos / 1000.0,
            arrival.EncodeCpuNanos / 1000.0,
            Probes.Microseconds(arrival.ArrivedTimestamp, after.Timestamp),
            arrival.Length,
            TimeDispatch ? (arrival.StartNanos - PeerlessListeners.DispatchStartNanos()) / 1000.0 : null);
        // Read after the last probe, like everything from here on, so neither the time nor the allocation recorded for
        // the callback includes it. The frame has been applied by now: decoding commits to the state before the
        // snapshot is handed over.
        FrameCounts? frames = Frames is { } state
            ? new FrameCounts(state.FullFrames, state.ChangesFrames,
                state.Added + state.Removed + state.Moved + state.Replaced)
            : null;
        FirestoreQuerySnapshot? rebuilt = Frames is null ? null : pending as FirestoreQuerySnapshot;
        Latest = pending ?? Latest;
        Publish(Samplers.Build(
            pending?.Metadata.IsFromCache ?? false,
            // As in peered mode, a missing document counts as no documents, so the phase skips it as partial.
            pending switch
            {
                null => 0,
                FirestoreDocumentSnapshot document => document.Document.Exists ? 1 : 0,
                _ => SnapshotAssertions.DocumentCount(pending),
            },
            pending is null ? 0 : PeeredConversion.CountValues(pending),
            before, after, after.GlobalReferences, startToDone,
            (after.ThreadCpuNanos - arrival.StartCpuNanos) / 1000.0, java,
            pending is null ? failure ?? "The frame did not decode." : null, frames, rebuilt: rebuilt));
    }
}

internal static class Samplers
{
    private static readonly double NanosecondsPerTick = 1_000_000_000.0 / Stopwatch.Frequency;

    // Stopwatch and Java's System.nanoTime both read CLOCK_MONOTONIC on Android, so the two can be subtracted.
    public static long Nanoseconds(long stopwatchTimestamp) => (long)(stopwatchTimestamp * NanosecondsPerTick);

    public static Sample Build(
        bool fromCache,
        int documents,
        int values,
        ProbeReading before,
        ProbeReading after,
        int peak,
        double wallMicroseconds,
        double threadCpuMicroseconds,
        JavaSide? java,
        string? error,
        FrameCounts? frames = null,
        int? changesApplied = null,
        FirestoreQuerySnapshot? rebuilt = null) =>
        new(
            fromCache,
            documents,
            values,
            Probes.IsMainThread,
            after.Timestamp,
            wallMicroseconds,
            threadCpuMicroseconds,
            after.AllocatedBytes - before.AllocatedBytes,
            before.GlobalReferences,
            after.GlobalReferences,
            Math.Max(peak, after.GlobalReferences),
            before.WeakGlobalReferences,
            after.WeakGlobalReferences,
            after.Gen0 - before.Gen0,
            after.Gen1 - before.Gen1,
            after.Gen2 - before.Gen2,
            (after.GcPause - before.GcPause).TotalMicroseconds,
            java,
            error,
            frames,
            changesApplied,
            rebuilt);
}
