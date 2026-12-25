using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

/// <summary>Normalize a single-document fixture across bindings. Each listener owns an ordered
/// queue so an unexpected default metadata callback fails the next assertion without a sleep.</summary>
internal sealed record Observation(string Path, string? Value, FirestoreSnapshotMetadata Metadata);

internal sealed class MetadataTrace(string name, Action<string> log)
{
    private readonly Channel<Observation> events = Channel.CreateUnbounded<Observation>();

    public void Record(Func<Observation> read)
    {
        try
        {
            Observation value = read();
            log($"{name} received {value}");
            events.Writer.TryWrite(value);
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    public void Fail(Exception error) => events.Writer.TryComplete(error);

    public async Task Expect(Observation expected)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        Observation actual;
        try
        {
            actual = await events.Reader.ReadAsync(timeout.Token);
        }
        catch (Exception error)
        {
            throw new InvalidOperationException($"{name} waiting for {expected}", error);
        }
        if (actual != expected)
            throw new InvalidOperationException($"{name} expected {expected}, got {actual}");
    }

    // Exercise the failure path inside each mobile app, including trimmed Release builds.
    public static async Task VerifyDiagnostics()
    {
        var trace = new MetadataTrace("query default", _ => { });
        var expected = new Observation("items/doc", "change", new(false, false));
        trace.Record(() => new("items/doc", "seed", new(true, false)));
        trace.Record(() => expected);
        try
        {
            await trace.Expect(expected);
        }
        catch (InvalidOperationException error) when (
            error.Message.Contains("query default") && error.Message.Contains("seed") && error.Message.Contains("change"))
        {
            return;
        }
        throw new InvalidOperationException("Unexpected metadata event was skipped.");
    }
}

/// <summary>The first callback can be an empty local view while the SDK contacts
/// the server. Only the warm listener accepts this, never the measured listeners.</summary>
internal sealed class WarmQuery(string path, Action<string> log)
{
    private readonly TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private volatile string last = "no callbacks";

    public void Fail(Exception error) => ready.TrySetException(error);

    public void Record(FirestoreQuerySnapshot snapshot)
    {
        if (ready.Task.IsCompleted)
            return;
        try
        {
            var metadata = snapshot.Metadata;
            int count = snapshot.Documents.Count;
            last = $"cache={metadata.IsFromCache} pending={metadata.HasPendingWrites} count={count}";
            log($"Warm query {path} {last}");
            if (metadata.HasPendingWrites)
                throw new InvalidOperationException($"Unexpected pending writes warming {path}: {last}");
            if (metadata.IsFromCache && count == 0)
                return;
            if (count != 1)
                throw new InvalidOperationException($"Expected one seed document at {path}: {last}");

            var doc = snapshot.Documents[0];
            if (doc.Path != path || !doc.Fields.TryGetValue("marker", out var marker) ||
                marker != FirestoreValue.FromString("seed"))
                throw new InvalidOperationException($"Expected marker 'seed' at {path}, got {doc}: {last}");
            if (!metadata.IsFromCache)
                ready.TrySetResult();
        }
        catch (Exception error)
        {
            Fail(error);
        }
    }

    public async Task WaitAsync(TimeSpan timeout)
    {
        try
        {
            await ready.Task.WaitAsync(timeout);
        }
        catch (TimeoutException error) when (!ready.Task.IsCompleted)
        {
            throw new TimeoutException($"Timed out waiting for server seed at {path}. Last warm query: {last}", error);
        }
    }
}
