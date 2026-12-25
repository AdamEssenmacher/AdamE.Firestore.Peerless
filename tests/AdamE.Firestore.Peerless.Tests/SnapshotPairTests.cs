using AdamE.Firestore.Peerless.Tests.Compatibility;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class SnapshotPairTests
{
    private static FirestoreQuerySnapshot Rows(FirestoreSnapshotMetadata metadata, params string[] ids) =>
        new(metadata, ids.Select(id => new FirestoreDocument($"items/{id}", true, metadata, FirestoreMap.Empty)));

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task Data_changes_cannot_skip_unexpected_metadata(bool cache, bool pending)
    {
        using var pair = new SnapshotPair(View.Ordered, _ => { });
        pair.Native(() => Rows(default, "a"));
        pair.Receive(Rows(new(cache, pending), "a"));
        pair.Receive(Rows(default, "a"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => pair.Expect("modify", default, "items/a"));
    }

    [Fact]
    public async Task Paired_cache_transition_during_deletion_must_converge_to_empty_server_result()
    {
        using var pair = new SnapshotPair(View.Ordered, _ => { });
        pair.Native(() => Rows(new(true, false)));
        pair.Receive(Rows(new(true, false)));
        pair.Native(() => Rows(default));
        pair.Receive(Rows(default));
        Assert.Empty(await pair.Expect("delete", default));
    }

    [Fact]
    public async Task Reversed_order_is_a_mismatch_even_with_the_same_document_set()
    {
        using var pair = new SnapshotPair(View.Ordered, _ => { });
        pair.Native(() => Rows(default, "a", "b"));
        pair.Receive(Rows(default, "b", "a"));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pair.Expect("enter", default, "items/a", "items/b"));
        Assert.Contains("document 0", error.Message);
    }
}
