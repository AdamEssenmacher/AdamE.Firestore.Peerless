using AdamE.Firestore.Peerless.Tests.Compatibility;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class MetadataTraceTests
{
    [Fact]
    public async Task Default_listener_cannot_hide_an_unexpected_metadata_event_behind_a_later_change()
    {
        var trace = new MetadataTrace("query default", _ => { });
        var change = new Observation("items/doc", "change", new(false, false));
        trace.Record(() => new("items/doc", "seed", new(true, false)));
        trace.Record(() => change);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => trace.Expect(change));
        Assert.Contains("query default", error.Message);
        Assert.Contains("seed", error.Message);
        Assert.Contains("change", error.Message);
    }
}
