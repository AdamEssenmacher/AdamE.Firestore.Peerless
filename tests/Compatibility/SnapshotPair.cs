using System.Threading.Channels;
using AdamE.Firestore.Peerless.Benchmarks;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

internal enum View { Document, Ordered, First }
internal enum Transition { Strict, Initial, Reconnect }

/// <summary>Each subscription pair receives the same target through the binding and through Peerless.
/// Compare complete snapshots at observable milestones, independently of callback scheduling.</summary>
internal sealed class SnapshotPair(View view, Action<string> log) : IDisposable
{
    private readonly Channel<FirestoreSnapshot> binding = Channel.CreateUnbounded<FirestoreSnapshot>();
    private readonly Channel<FirestoreSnapshot> peerless = Channel.CreateUnbounded<FirestoreSnapshot>();

    public IDisposable? Peerless { private get; set; }
    public Action? Remove { private get; set; }

    public void Dispose()
    {
        try { Peerless?.Dispose(); }
        finally { Remove?.Invoke(); }
    }

    public void Receive(FirestoreSnapshot snapshot) => peerless.Writer.TryWrite(snapshot);

    public void Native(Func<FirestoreSnapshot> read)
    {
        try { binding.Writer.TryWrite(read()); }
        catch (Exception error) { Fail(error); }
    }

    public void Fail(Exception error)
    {
        binding.Writer.TryComplete(error);
        peerless.Writer.TryComplete(error);
    }

    /// <summary>
    /// Every snapshot the two listeners have been shown and nobody has read, which must be the same number of
    /// snapshots and equal one for one: for a step the SDK may take in more than one way (a reconnect, a limit
    /// query filling up again), where what matters is that Peerless is shown exactly what the binding is, callback
    /// for callback. <paramref name="settle"/> lets whatever Firestore has already raised reach its listeners. It
    /// runs before each read, and again when the two counts differ, since a snapshot raised meanwhile may have
    /// reached one listener and not yet the other; counts that still differ after that are a failure.
    /// </summary>
    public async Task<List<FirestoreSnapshot>> Drain(string phase, Func<Task> settle)
    {
        List<FirestoreSnapshot> control = [];
        List<FirestoreSnapshot> actual = [];
        int compared = 0;
        for (int attempt = 0; ; attempt++)
        {
            await settle();
            Read(binding.Reader, control, "binding");
            Read(peerless.Reader, actual, "Peerless");
            for (; compared < Math.Min(control.Count, actual.Count); compared++)
            {
                if (SnapshotAssertions.Difference(control[compared], actual[compared]) is string difference)
                    throw new InvalidOperationException($"{phase} {view} mismatch at snapshot {compared + 1}: {difference}");
            }

            if (control.Count == actual.Count)
                return actual;
            if (attempt == 2)
            {
                throw new InvalidOperationException(
                    $"{phase} {view}: the binding was shown {control.Count} snapshots and Peerless {actual.Count}");
            }
        }

        void Read(ChannelReader<FirestoreSnapshot> reader, List<FirestoreSnapshot> into, string source)
        {
            while (reader.TryRead(out FirestoreSnapshot? snapshot))
            {
                log($"{phase} {source} {view}: {snapshot.Metadata}");
                into.Add(snapshot);
            }

            if (reader.Completion.IsFaulted)
                throw new InvalidOperationException($"{phase} {source} {view} failed", reader.Completion.Exception);
        }
    }

    /// <summary>
    /// Fails if either listener has delivered a snapshot no <see cref="Expect(string, FirestoreSnapshotMetadata, string[])"/>
    /// has read, or has failed: for a step that must reach neither. The caller first lets whatever the step could
    /// have caused be delivered.
    /// </summary>
    public void AssertQuiet(string phase)
    {
        Require(binding.Reader, "binding");
        Require(peerless.Reader, "Peerless");

        void Require(ChannelReader<FirestoreSnapshot> reader, string source)
        {
            if (reader.TryRead(out FirestoreSnapshot? unexpected))
                throw new InvalidOperationException($"{phase} {source} {view}: unexpected snapshot {unexpected.Metadata}");
            if (reader.Completion.IsFaulted)
                throw new InvalidOperationException($"{phase} {source} {view} failed", reader.Completion.Exception);
        }
    }

    /// <summary>
    /// The next snapshot of each listener, which must be equal, whatever its metadata: for a step the SDK may
    /// deliver in more than one way, where the caller decides afterwards which it was.
    /// </summary>
    public async Task<FirestoreSnapshot> Next(string phase)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        async Task<FirestoreSnapshot> Read(ChannelReader<FirestoreSnapshot> reader, string source)
        {
            try
            {
                FirestoreSnapshot snapshot = await reader.ReadAsync(timeout.Token);
                log($"{phase} {source} {view}: {snapshot.Metadata}");
                return snapshot;
            }
            catch (Exception error) { throw new InvalidOperationException($"{phase} {source} {view} waiting for a snapshot", error); }
        }

        FirestoreSnapshot control = await Read(binding.Reader, "binding");
        FirestoreSnapshot actual = await Read(peerless.Reader, "Peerless");
        if (SnapshotAssertions.Difference(control, actual) is string difference)
            throw new InvalidOperationException($"{phase} {view} mismatch: {difference}");
        return actual;
    }

    public Task<FirestoreDocument[]> Expect(string phase, FirestoreSnapshotMetadata expected, params string[] paths) =>
        Expect(Transition.Strict, phase, expected, paths);

    public async Task<FirestoreDocument[]> Expect(
        Transition transition, string phase, FirestoreSnapshotMetadata expected, params string[] paths)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        async Task<FirestoreSnapshot> Next(ChannelReader<FirestoreSnapshot> reader, string source)
        {
            while (true)
            {
                FirestoreSnapshot snapshot;
                try
                {
                    timeout.Token.ThrowIfCancellationRequested();
                    snapshot = await reader.ReadAsync(timeout.Token);
                }
                catch (Exception error) { throw new InvalidOperationException($"{phase} {source} {view} waiting for {expected}", error); }
                log($"{phase} {source} {view}: {snapshot.Metadata}");
                if (transition == Transition.Strict || snapshot.Metadata == expected)
                    return snapshot;
                // Initial registration and reconnect can deliver cache and pending states in either order.
                if (transition == Transition.Initial && snapshot.Metadata.HasPendingWrites)
                    throw new InvalidOperationException($"{phase} {source} {view} expected {expected}, got {snapshot.Metadata}");
            }
        }

        FirestoreSnapshot actual;
        do
        {
            var control = await Next(binding.Reader, "binding");
            actual = await Next(peerless.Reader, "Peerless");
            if (SnapshotAssertions.Difference(control, actual) is string difference)
                throw new InvalidOperationException($"{phase} {view} mismatch: {difference}");
            // Overlapping query targets can briefly return to cache while resolving a deletion.
            // Demand an exact pair for every such event before the final server snapshot.
            if (actual.Metadata != expected &&
                (expected != default || actual.Metadata != new FirestoreSnapshotMetadata(true, false)))
                throw new InvalidOperationException($"{phase} {view} expected {expected}, got {actual.Metadata}");
        } while (actual.Metadata != expected);

        FirestoreDocument[] docs = actual is FirestoreQuerySnapshot query
            ? [.. query.Documents] : [((FirestoreDocumentSnapshot)actual).Document];
        if (!docs.Select(d => d.Path).SequenceEqual(paths))
            throw new InvalidOperationException($"{phase} {view} expected [{string.Join(", ", paths)}], got [{string.Join(", ", docs.Select(d => d.Path))}]");
        return docs;
    }
}
