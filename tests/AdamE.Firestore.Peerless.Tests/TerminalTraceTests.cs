using AdamE.Firestore.Peerless.Tests.Compatibility;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class TerminalTraceTests
{
    private static FirestoreListenException Denial() =>
        new(FirestoreListenErrorCode.PermissionDenied, "access denied");

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Denial_is_terminal_even_when_the_sdk_sends_a_cache_view_first(bool duplicateError)
    {
        var trace = new TerminalTrace("query", _ => { });
        trace.Snapshot(new FirestoreQuerySnapshot(new(true, false), []));
        var denial = Denial();
        trace.Error(denial);
        Assert.Same(denial, await trace.Denied());
        trace.AssertQuiet();

        if (duplicateError)
            trace.Error(Denial());
        else
            trace.Snapshot(new FirestoreQuerySnapshot(default, []));
        Assert.Throws<InvalidOperationException>(trace.AssertQuiet);
    }

    [Fact]
    public async Task A_server_snapshot_before_denial_means_the_fixture_was_not_protected()
    {
        var trace = new TerminalTrace("query", _ => { });
        trace.Snapshot(new FirestoreQuerySnapshot(default, []));
        trace.Error(Denial());
        await Assert.ThrowsAsync<InvalidOperationException>(trace.Denied);
    }

    [Fact]
    public async Task Connectivity_errors_cannot_satisfy_a_permission_denial()
    {
        var trace = new TerminalTrace("document", _ => { });
        trace.Error(new FirestoreListenException(FirestoreListenErrorCode.Unavailable, "offline"));
        await Assert.ThrowsAsync<InvalidOperationException>(trace.Denied);
    }
}
