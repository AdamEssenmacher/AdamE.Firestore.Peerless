using AdamE.Firestore.Peerless.Tests.Compatibility;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class MetadataTraceTests
{
    [Fact]
    public Task Default_listener_cannot_hide_an_unexpected_metadata_event_behind_a_later_change() =>
        MetadataTrace.VerifyDiagnostics();
}
