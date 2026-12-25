using AdamE.Firestore.Peerless.Tests.Compatibility;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class MetadataTraceTests
{
    [Fact]
    public Task Default_listener_cannot_hide_an_unexpected_metadata_event_behind_a_later_change() =>
        MetadataTrace.VerifyDiagnostics();

    private static FirestoreQuerySnapshot Snapshot(bool cache, string? marker = null, bool pending = false)
    {
        var metadata = new FirestoreSnapshotMetadata(cache, pending);
        if (marker is null)
            return new(metadata, []);
        var fields = new FirestoreMap([new("marker", FirestoreValue.FromString(marker))]);
        return new(metadata, [new("items/doc", true, metadata, fields)]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("seed")]
    public async Task Warmup_waits_for_server_even_when_marker_is_cached(string? marker)
    {
        var warm = new WarmQuery("items/doc", _ => { });
        warm.Record(Snapshot(true, marker));
        Task wait = warm.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.False(wait.IsCompleted);
        warm.Record(Snapshot(false, "seed"));
        await wait;
    }

    [Theory]
    [InlineData(false, null, false, "count=0")]
    [InlineData(false, "wrong", false, "Expected marker")]
    [InlineData(true, "wrong", false, "Expected marker")]
    [InlineData(true, null, true, "pending writes")]
    [InlineData(false, "seed", true, "pending writes")]
    public async Task Invalid_warmup_fails_even_if_a_good_seed_follows(
        bool cache, string? marker, bool pending, string diagnostic)
    {
        var warm = new WarmQuery("items/doc", _ => { });
        warm.Record(Snapshot(cache, marker, pending));
        warm.Record(Snapshot(false, "seed"));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => warm.WaitAsync(TimeSpan.Zero));
        Assert.Contains(diagnostic, error.Message);
        Assert.Contains("items/doc", error.Message);
    }

    [Fact]
    public async Task Warmup_timeout_reports_last_cache_state()
    {
        var warm = new WarmQuery("items/doc", _ => { });
        warm.Record(Snapshot(true));
        var error = await Assert.ThrowsAsync<TimeoutException>(() => warm.WaitAsync(TimeSpan.Zero));
        Assert.Contains("cache=True", error.Message);
        Assert.Contains("count=0", error.Message);
    }

    [Fact]
    public async Task Measured_listener_still_rejects_a_cached_seed_in_place_of_server_confirmation()
    {
        var trace = new MetadataTrace("measured", _ => { });
        var seed = new Observation("items/doc", "seed", new(false, false));
        trace.Record(() => seed with { Metadata = new(true, false) });
        trace.Record(() => seed);
        await Assert.ThrowsAsync<InvalidOperationException>(() => trace.Expect(seed));
    }
}
