using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

/// <summary>Normalize a single-document fixture across bindings. Each listener owns an ordered
/// queue so an unexpected default metadata callback fails the next assertion without a sleep.</summary>
internal sealed record Observation(string Path, string? Value, SnapshotMetadata Metadata);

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
