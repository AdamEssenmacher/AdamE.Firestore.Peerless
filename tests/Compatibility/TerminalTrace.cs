using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

/// <summary>Retain every callback, even after an error. Completing the queue on error would
/// hide duplicate errors or a registration that unexpectedly started delivering again.</summary>
internal sealed class TerminalTrace(string name, Action<string> log)
{
    private readonly Channel<object> events = Channel.CreateUnbounded<object>();

    public void Snapshot(FirestoreSnapshot snapshot) => events.Writer.TryWrite(snapshot);
    public void Error(Exception error) => events.Writer.TryWrite(error);

    public void AssertQuiet()
    {
        if (events.Reader.TryRead(out object? unexpected))
            throw new InvalidOperationException($"{name} had an unexpected callback: {unexpected}");
    }

    private async Task<object> Next(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try { return await events.Reader.ReadAsync(token); }
        catch (OperationCanceledException ex) { throw new TimeoutException($"{name} did not deliver the expected callback", ex); }
    }

    public async Task<FirestoreListenException> Denied()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            object next = await Next(timeout.Token);
            // A cache-only view can arrive before Firestore evaluates access on the server.
            if (next is FirestoreSnapshot { Metadata: { IsFromCache: true, HasPendingWrites: false } })
                continue;
            if (next is not FirestoreListenException { Code: FirestoreListenErrorCode.PermissionDenied } error ||
                string.IsNullOrWhiteSpace(error.NativeErrorMessage))
                throw new InvalidOperationException($"{name} expected terminal PermissionDenied, got {next}");
            log($"{name}: {error.Code} ({error.NativeErrorDomain} {error.NativeErrorCode})");
            return error;
        }
    }

    public async Task Expect(string path, int rank, bool cached = false, bool initial = false)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            object next = await Next(timeout.Token);
            if (next is Exception error)
                throw new InvalidOperationException($"{name} unexpectedly stopped", error);
            var snapshot = (FirestoreSnapshot)next;
            if (initial && snapshot.Metadata == new FirestoreSnapshotMetadata(true, false))
                continue;
            FirestoreDocument doc = snapshot switch
            {
                FirestoreDocumentSnapshot single => single.Document,
                FirestoreQuerySnapshot { Documents.Count: 1 } query => query.Documents[0],
                _ => throw new InvalidOperationException($"{name} expected one document at {path}"),
            };
            if (snapshot.Metadata != new FirestoreSnapshotMetadata(cached, false) ||
                doc.Path != path || !doc.Exists || doc.Fields["rank"].AsInteger() != rank)
                throw new InvalidOperationException($"{name} expected {path} rank={rank} cache={cached}, got {doc} {snapshot.Metadata}");
            log($"{name}: rank={rank} cache={cached}");
            return;
        }
    }
}
