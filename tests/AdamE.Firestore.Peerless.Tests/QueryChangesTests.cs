using CsCheck;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

/// <summary>
/// The stateful query decoder behind <see cref="QueryFrameState"/> (docs/wire-format.md, version 1.1): query frames
/// that carry a sequence number, and changes-only frames (kind 3), which are applied to the previous result. A frame
/// it rejects must be a <see cref="PeerlessFormatException"/> and must leave the state exactly as it was.
/// </summary>
public sealed class QueryChangesTests
{
    private static readonly FirestoreSnapshotMetadata Live = new(false, false);
    private static readonly FirestoreSnapshotMetadata Cached = new(true, false);

    // Section 3 of a full frame with sequence 0. Appended to a 1.0 query frame, it makes that frame one a state accepts.
    private static readonly byte[] SequenceZero = [3, 4, 0, 0, 0, 0, 0, 0, 0];

    private static string FixturePath(string name) => Path.Combine(FixturesDirectoryAttribute.Resolve(), name + ".bin");

    // What fixtures/wire/README.md describes for query-changes.bin.
    private static byte[] ChangesFixture() => TestFrameEncoder.Changes(
        Live, [Doc("items/c", Live, 1)], sequence: 1, baseCount: 2, newCount: 2, [(1, -1), (-1, 0)]);

    [Fact]
    public void The_test_encoder_reproduces_the_checked_in_changes_frame()
    {
        byte[] encoded = ChangesFixture();
        string path = FixturePath("query-changes");

        if (Environment.GetEnvironmentVariable("PEERLESS_REGENERATE_FIXTURES") == "1")
            File.WriteAllBytes(path, encoded);

        Assert.True(File.Exists(path), $"Missing fixture {path}; run with PEERLESS_REGENERATE_FIXTURES=1.");
        Assert.Equal(Convert.ToHexString(File.ReadAllBytes(path)), Convert.ToHexString(encoded));
        Assert.Equal(Convert.ToHexString(SequenceZero), Convert.ToHexString(new TestFrameEncoder().Sequence(0).ToArray()));
    }

    [Fact]
    public void The_changes_fixture_applies_to_the_nested_fixture()
    {
        var state = new QueryFrameState();
        long totalBefore = QueryFrameState.TotalChangesFrames;

        FirestoreQuerySnapshot first = state.Decode([.. File.ReadAllBytes(FixturePath("query-nested")), .. SequenceZero]);
        SnapshotAssert.Equal(GoldenFixtures.All["query-nested"], first);
        Assert.Null(state.Uniform);
        Assert.Equal(1u, state.Applied);
        FirestoreDocument[] earlier = [.. first.Documents];

        FirestoreQuerySnapshot second = state.Decode(File.ReadAllBytes(FixturePath("query-changes")));

        Assert.Equal(Live, second.Metadata);
        Assert.Equal(["items/c", "items/a"], second.Documents.Select(static document => document.Path));
        Assert.Equal(Live, second.Documents[0].Metadata);
        Assert.Equal(1, second.Documents[0].Fields["n"].AsInteger());

        // items/a was not in the frame: it had pending writes and the new snapshot has none, so it is a new document
        // around the same fields.
        Assert.Equal(new FirestoreSnapshotMetadata(false, true), earlier[0].Metadata);
        Assert.Equal(Live, second.Documents[1].Metadata);
        Assert.NotSame(earlier[0], second.Documents[1]);
        Assert.Same(earlier[0].Fields, second.Documents[1].Fields);

        // The snapshot the app already has is not touched.
        Assert.Equal(earlier, first.Documents);
        SnapshotAssert.Equal(GoldenFixtures.All["query-nested"], first);

        Assert.Equal(Live, state.Uniform);
        Assert.Equal(2u, state.Applied);
        Assert.Equal((1, 1, 1, 1, 0, 0, 1), Counters(state));
        Assert.True(QueryFrameState.TotalChangesFrames > totalBefore);
    }

    [Fact]
    public void Truncated_and_bit_flipped_changes_fixtures_decode_or_are_rejected_and_never_anything_else()
    {
        byte[] full = [.. File.ReadAllBytes(FixturePath("query-nested")), .. SequenceZero];
        byte[] bytes = File.ReadAllBytes(FixturePath("query-changes"));
        QueryFrameState Base()
        {
            var state = new QueryFrameState();
            _ = state.Decode(full);
            return state;
        }

        for (int length = 0; length < bytes.Length; length++)
            AssertRejected(Base(), bytes[..length]);

        int decoded = 0;
        for (int bit = 0; bit < bytes.Length * 8; bit++)
        {
            byte[] mutated = [.. bytes];
            mutated[bit / 8] ^= (byte)(1 << (bit % 8));
            QueryFrameState state = Base();
            var before = new Remembered(state);
            FirestoreQuerySnapshot snapshot;
            try
            {
                snapshot = state.Decode(mutated);
            }
            catch (PeerlessFormatException error)
            {
                Assert.InRange(error.Offset, 0, mutated.Length);
                before.AssertUnchanged(state);
                continue;
            }

            // Some changes are legal (a newer minor version, a reserved bit, another path or value): the result must
            // still be a sound snapshot that the state now holds.
            decoded++;
            SnapshotAssert.Equal(snapshot, SnapshotDecoder.Decode(TestFrameEncoder.Encode(snapshot)));
            Assert.Equal(snapshot.Documents, state.Documents);
            Assert.Equal(2u, state.Applied);
            Assert.All(snapshot.Documents, document => Assert.Equal(snapshot.Metadata, document.Metadata));
        }

        Assert.InRange(decoded, 1, bytes.Length * 8 - 1);
    }

    [Fact]
    public void The_stateless_entries_still_refuse_a_changes_only_frame()
    {
        byte[] frame = ChangesFixture();

        PeerlessFormatException[] failures =
        [
            Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.Decode(frame)),
            Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.DecodeQuery(frame)),
            Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.DecodeDocument(frame)),
        ];

        Assert.All(failures, static failure =>
        {
            Assert.StartsWith("Frame kind 3 is not supported.", failure.Message, StringComparison.Ordinal);
            Assert.Equal(6, failure.Offset);
        });
    }

    [Fact]
    public void The_stateless_entries_skip_the_sequence_section()
    {
        FirestoreQuerySnapshot snapshot = Query(Cached, Doc("a/1", Cached, 1), Doc("a/2", new(false, true), 2));
        byte[] frame = TestFrameEncoder.EncodeSequenced(snapshot, 7);

        SnapshotAssert.Equal(snapshot, SnapshotDecoder.Decode(frame));
        SnapshotAssert.Equal(snapshot, SnapshotDecoder.DecodeQuery(frame));
    }

    // Version 1.1 means nothing to the public decoders: whatever section 3 holds, in either kind of frame they read
    // and wherever it comes in the frame, it is a section they don't know and skip, as 1.0 says to.
    public static TheoryData<string, byte[]> SectionThreeContents => new()
    {
        { "nothing", [] },
        { "one byte", [7] },
        { "a sequence", [7, 0, 0, 0] },
        { "five bytes", [1, 2, 3, 4, 5] },
        { "a change list", new TestFrameEncoder().ChangesPrefix(1, 2, 2, 1).Change(1, 1).ToArray() },
    };

    [Theory]
    [MemberData(nameof(SectionThreeContents))]
    public void The_stateless_entries_skip_section_3_whatever_it_holds(string holding, byte[] content)
    {
        FirestoreQuerySnapshot query = Query(Cached, Doc("a/1", Cached, 1), Doc("a/2", new(false, true), 2));
        var document = new FirestoreDocumentSnapshot(Live, Doc("a/1", new(false, true), 1));
        byte[] section = new TestFrameEncoder().Section(Wire.Section.Changes, body => body.Raw(content)).ToArray();

        foreach (byte minor in (byte[])[Wire.MinorVersion, Wire.ChangesMinorVersion])
        {
            foreach (bool first in (bool[])[false, true])
            {
                byte[] queryFrame = With(TestFrameEncoder.Encode(query));
                byte[] documentFrame = With(TestFrameEncoder.Encode(document));

                SnapshotAssert.Equal(query, SnapshotDecoder.Decode(queryFrame));
                SnapshotAssert.Equal(query, SnapshotDecoder.DecodeQuery(queryFrame));
                SnapshotAssert.Equal(document, SnapshotDecoder.Decode(documentFrame));
                SnapshotAssert.Equal(document, SnapshotDecoder.DecodeDocument(documentFrame));

                // The section goes after the others, as a changes-mode encoder writes it, or before them.
                byte[] With(byte[] frame)
                {
                    frame[5] = minor;
                    return first ? [.. frame[..Wire.HeaderLength], .. section, .. frame[Wire.HeaderLength..]] : [.. frame, .. section];
                }
            }
        }

        Assert.False(string.IsNullOrEmpty(holding));
    }

    [Fact]
    public void A_state_is_required_and_belongs_to_one_listener()
    {
        Assert.Throws<ArgumentNullException>(() => SnapshotDecoder.DecodeQuery(ChangesFixture(), null!));

        var state = new QueryFrameState();
        state.Claim();
        Assert.Throws<InvalidOperationException>(state.Claim);
    }

    [Fact]
    public void A_state_whose_listener_was_never_registered_can_be_claimed_again_until_it_has_a_result()
    {
        var state = new QueryFrameState();
        state.Claim();

        // Firestore refused to listen: no frame was ever decoded, so the state is as good as new.
        state.Unclaim();
        state.Claim();
        Assert.Throws<InvalidOperationException>(state.Claim);

        // A rejected frame leaves nothing behind either.
        AssertRejected(state, ChangesFixture(), "before any full query frame");
        state.Unclaim();
        state.Claim();

        // Once a frame has been applied the state follows that listener's encoder, even one whose sequence wraps the
        // expected number back to 0, and giving it back does nothing.
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live), 0x7FFF_FFFF));
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live), 0xFFFF_FFFF));
        Assert.Equal(0u, state.Applied);
        state.Unclaim();
        Assert.Throws<InvalidOperationException>(state.Claim);
    }

    [Fact]
    public void A_full_frame_keeps_each_documents_own_flags_and_becomes_the_base()
    {
        FirestoreQuerySnapshot snapshot = Query(new(true, true), Doc("a/1", Cached, 1), Doc("a/2", new(false, true), 2));
        var state = new QueryFrameState();

        FirestoreQuerySnapshot decoded = state.Decode(TestFrameEncoder.EncodeSequenced(snapshot, 0));

        SnapshotAssert.Equal(snapshot, decoded);
        Assert.Equal(decoded.Documents, state.Documents);
        Assert.Null(state.Uniform);
        Assert.Equal(1u, state.Applied);
        Assert.Equal((1, 0, 0, 0, 0, 0, 0), Counters(state));
    }

    [Fact]
    public void Removals_additions_moves_and_replacements_apply_in_order()
    {
        QueryFrameState state = Primed(out FirestoreQuerySnapshot first);
        FirestoreDocument moved = Doc("a/1", Live, 10);
        FirestoreDocument replaced = Doc("a/3", Live, 30);
        FirestoreDocument added = Doc("a/0", Live, 5);

        // [a/1, a/2, a/3]: remove a/2, add a/0 in front, move a/1 to the end, replace a/3 where it is.
        byte[] frame = TestFrameEncoder.Changes(
            Live, [added, moved, replaced], sequence: 1, baseCount: 3, newCount: 3, [(1, -1), (-1, 0), (1, 2), (1, 1)]);
        FirestoreQuerySnapshot second = state.Decode(frame);

        SnapshotAssert.Equal(Query(Live, added, replaced, moved), second);
        Assert.Equal((1, 1, 1, 1, 1, 1, 0), Counters(state));
        Assert.Equal(["a/1", "a/2", "a/3"], first.Documents.Select(static document => document.Path));
        Assert.Equal(1, first.Documents[0].Fields["n"].AsInteger());
    }

    [Fact]
    public void A_result_that_shrinks_or_grows_gets_an_array_of_its_own_size()
    {
        QueryFrameState state = Primed(out _);

        FirestoreQuerySnapshot shrunk = state.Decode(TestFrameEncoder.Changes(
            Live, [], sequence: 1, baseCount: 3, newCount: 1, [(0, -1), (1, -1)]));

        Assert.Equal("a/2", Assert.Single(shrunk.Documents).Path);
        Assert.Single(state.Documents!);

        FirestoreQuerySnapshot grown = state.Decode(TestFrameEncoder.Changes(
            Live, [Doc("a/1", Live), Doc("a/3", Live), Doc("a/4", Live)], sequence: 2, baseCount: 1, newCount: 4,
            [(-1, 0), (-1, 2), (-1, 3)]));

        Assert.Equal(["a/1", "a/2", "a/3", "a/4"], grown.Documents.Select(static document => document.Path));
        Assert.Equal(4, state.Documents!.Length);
        Assert.Same(shrunk.Documents[0], grown.Documents[1]);

        FirestoreQuerySnapshot emptied = state.Decode(TestFrameEncoder.Changes(
            Live, [], sequence: 3, baseCount: 4, newCount: 0, [(0, -1), (0, -1), (0, -1), (0, -1)]));

        Assert.Empty(emptied.Documents);
        Assert.Empty(state.Documents!);

        // The decoder takes an empty base too, although the shim sends a full frame over one.
        FirestoreQuerySnapshot refilled = state.Decode(TestFrameEncoder.Changes(
            Live, [Doc("a/9", Live)], sequence: 4, baseCount: 0, newCount: 1, [(-1, 0)]));

        Assert.Equal("a/9", Assert.Single(refilled.Documents).Path);
    }

    [Fact]
    public void Documents_the_frame_does_not_carry_take_the_new_metadata_once()
    {
        FirestoreDocument[] documents = [Doc("a/1", Cached, 1), Doc("a/2", new(true, true), 2), Doc("a/3", Live, 3)];
        var state = new QueryFrameState();
        FirestoreQuerySnapshot first = state.Decode(TestFrameEncoder.EncodeSequenced(Query(new(true, true), documents), 0));

        // No document changed, but the snapshot is now from the server: a/1 and a/2 are rewrapped, a/3 already fits.
        FirestoreQuerySnapshot second = state.Decode(TestFrameEncoder.Changes(Live, [], 1, 3, 3, []));

        SnapshotAssert.Equal(Query(Live, Doc("a/1", Live, 1), Doc("a/2", Live, 2), Doc("a/3", Live, 3)), second);
        Assert.NotSame(first.Documents[0], second.Documents[0]);
        Assert.Same(first.Documents[0].Fields, second.Documents[0].Fields);
        Assert.Same(first.Documents[0].Path, second.Documents[0].Path);
        Assert.Same(first.Documents[1].Fields, second.Documents[1].Fields);
        Assert.Same(first.Documents[2], second.Documents[2]);
        Assert.Equal(2, state.Rewrapped);
        Assert.Equal(Live, state.Uniform);

        // The same metadata again: every document that did not change is the very same object.
        FirestoreDocument changed = Doc("a/2", Live, 20);
        FirestoreQuerySnapshot third = state.Decode(TestFrameEncoder.Changes(Live, [changed], 2, 3, 3, [(1, 1)]));

        Assert.Same(second.Documents[0], third.Documents[0]);
        Assert.Equal(20, third.Documents[1].Fields["n"].AsInteger());
        Assert.Same(second.Documents[2], third.Documents[2]);
        Assert.Equal(2, state.Rewrapped);

        // Back to the cache: the two documents the frame does not carry are rewrapped, the carried one is not.
        FirestoreQuerySnapshot fourth = state.Decode(TestFrameEncoder.Changes(Cached, [Doc("a/3", Cached, 30)], 3, 3, 3, [(2, 2)]));

        Assert.All(fourth.Documents, static document => Assert.Equal(Cached, document.Metadata));
        Assert.Same(third.Documents[0].Fields, fourth.Documents[0].Fields);
        Assert.Same(third.Documents[1].Fields, fourth.Documents[1].Fields);
        Assert.Equal(4, state.Rewrapped);
        Assert.Equal(Cached, state.Uniform);

        // A full frame's documents say for themselves what they are, so nothing is assumed about them afterwards.
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Cached, Doc("a/1", Cached), Doc("a/2", new(false, true))), 4));
        Assert.Null(state.Uniform);
        FirestoreQuerySnapshot sixth = state.Decode(TestFrameEncoder.Changes(Cached, [], 5, 2, 2, []));

        Assert.All(sixth.Documents, static document => Assert.Equal(Cached, document.Metadata));
        Assert.Equal(5, state.Rewrapped);
    }

    [Fact]
    public void Sections_of_a_changes_only_frame_may_come_in_any_order_and_unknown_ones_are_skipped()
    {
        QueryFrameState state = Primed(out _);
        byte[] frame = new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: 9)
            .Section(Wire.Section.Changes, static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1))
            .Section(9, static section => section.Raw([1, 2, 3]))
            .Section(Wire.Section.Documents, static section => section.Varint(1).Document(Doc("a/2", Cached, 7)))
            .Section(Wire.Section.Metadata, static section => section.Byte(Wire.MetadataFlags.FromCache))
            .ToArray();

        FirestoreQuerySnapshot snapshot = state.Decode(frame);

        Assert.Equal(Cached, snapshot.Metadata);
        Assert.Equal(7, snapshot.Documents[1].Fields["n"].AsInteger());
        Assert.All(snapshot.Documents, static document => Assert.Equal(Cached, document.Metadata));
    }

    [Fact]
    public void Unknown_flag_bits_in_a_changes_only_frame_are_ignored()
    {
        QueryFrameState state = Primed(out _);
        byte[] frame = new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: Wire.ChangesMinorVersion)
            .Section(Wire.Section.Metadata, static section => section.Byte(0xFC))
            .Section(Wire.Section.Documents, static section =>
                section.Varint(1).String("a/2").Byte(0xF8 | Wire.DocumentFlags.Exists).Varint(0))
            .Section(Wire.Section.Changes, static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1))
            .ToArray();

        FirestoreQuerySnapshot snapshot = state.Decode(frame);

        Assert.Equal(Live, snapshot.Metadata);
        Assert.Equal(Live, snapshot.Documents[1].Metadata);
        Assert.Empty(snapshot.Documents[1].Fields);
    }

    [Fact]
    public void A_changes_only_frame_before_any_full_frame_is_rejected()
    {
        var state = new QueryFrameState();

        PeerlessFormatException failure = AssertRejected(state, TestFrameEncoder.Changes(Live, [], 0, 0, 0, []), "before any full query frame");

        Assert.Equal(6, failure.Offset);
        Assert.Null(state.Documents);
    }

    [Fact]
    public void A_changes_only_frame_after_a_lost_one_is_rejected()
    {
        QueryFrameState state = Primed(out _);

        // Frame 1 never arrived.
        AssertRejected(state, RemoveLast(sequence: 2, baseCount: 3), "frame 1 is expected");
    }

    [Fact]
    public void A_full_frame_after_a_lost_frame_brings_the_listener_back_in_step()
    {
        QueryFrameState state = Primed(out _);
        FirestoreQuerySnapshot resent = Query(Live, Doc("b/1", Live), Doc("b/2", Live));

        // Frame 1 never arrived; frame 2 is full, so it needs nothing from before.
        SnapshotAssert.Equal(resent, state.Decode(TestFrameEncoder.EncodeSequenced(resent, 2)));
        Assert.Equal(3u, state.Applied);

        FirestoreQuerySnapshot next = state.Decode(RemoveLast(sequence: 3, baseCount: 2));

        Assert.Equal("b/1", Assert.Single(next.Documents).Path);
        Assert.Equal((2, 1, 0, 1, 0, 0, 0), Counters(state));
    }

    [Fact]
    public void A_replayed_full_frame_is_rejected()
    {
        QueryFrameState state = Primed(out FirestoreQuerySnapshot first);
        byte[] again = TestFrameEncoder.EncodeSequenced(first, 0);

        PeerlessFormatException failure = AssertRejected(state, again, "Frame 0 is older than the frame expected next, 1.");
        Assert.Equal(again.Length - 4, failure.Offset);

        // Also once changes have been applied on top of it, when it would silently undo them.
        _ = state.Decode(RemoveLast(sequence: 1, baseCount: 3));
        AssertRejected(state, again, "older");
        AssertRejected(state, TestFrameEncoder.EncodeSequenced(first, 1), "older");
    }

    [Fact]
    public void A_replayed_changes_only_frame_is_rejected()
    {
        QueryFrameState state = Primed(out _);
        byte[] frame = TestFrameEncoder.Changes(Live, [Doc("a/2", Live, 9)], 1, 3, 3, [(1, 1)]);
        _ = state.Decode(frame);

        // It would apply cleanly a second time (same size, same paths); only its sequence gives it away.
        PeerlessFormatException failure = AssertRejected(state, frame, "frame 2 is expected");
        Assert.Equal(frame.Length - 10, failure.Offset); // the sequence, at the start of the 10-byte changes section
    }

    [Fact]
    public void Sequence_numbers_wrap_around()
    {
        var state = new QueryFrameState();
        FirestoreQuerySnapshot snapshot = Query(Live, Doc("a/1", Live), Doc("a/2", Live));

        // A fresh state expects frame 0, and takes a full frame up to 2^31-1 ahead of the one it expects.
        AssertRejected(state, TestFrameEncoder.EncodeSequenced(snapshot, 0x8000_0000), "older");
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(snapshot, 0x7FFF_FFFF));
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(snapshot, 0xFFFF_FFFE));
        Assert.Equal(0xFFFF_FFFFu, state.Applied);

        _ = state.Decode(TestFrameEncoder.Changes(Live, [], 0xFFFF_FFFF, 2, 2, []));
        Assert.Equal(0u, state.Applied);
        _ = state.Decode(TestFrameEncoder.Changes(Live, [], 0, 2, 2, []));
        Assert.Equal(1u, state.Applied);

        AssertRejected(state, TestFrameEncoder.EncodeSequenced(snapshot, 0xFFFF_FFFF), "older");
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(snapshot, 1));
        Assert.Equal((3, 2, 0, 0, 0, 0, 0), Counters(state));
    }

    // Each frame is offered to a state holding [a/1, a/2, a/3], all live with no pending writes, that expects frame 1.
    public static TheoryData<string, byte[], string> RejectedFrames => new()
    {
        // Rule 1: the stateful entry reads query frames only.
        { "a document frame", TestFrameEncoder.Encode(new FirestoreDocumentSnapshot(Live, Doc("a/1", Live))), "The frame is not a query snapshot." },
        {
            "a document frame with a sequence section", new TestFrameEncoder().Header(Wire.FrameKind.Document, minor: 1)
                .Section(Wire.Section.Metadata, static section => section.Byte(0))
                .Section(Wire.Section.Documents, static section => section.Varint(1).Document(Doc("a/1", Live)))
                .Sequence(1).ToArray(),
            "The frame is not a query snapshot."
        },
        { "an unknown kind", Kind(4, static section => section.Raw([1, 0, 0, 0])), "Frame kind 4 is not supported." },

        // Rule 2: every section is required, once, in both kinds.
        { "a full frame without a sequence section", TestFrameEncoder.Encode(Query(Live, Doc("a/1", Live))), "The frame has no sequence section." },
        {
            "a full frame without a metadata section", new TestFrameEncoder().Header(Wire.FrameKind.Query, minor: 1)
                .Section(Wire.Section.Documents, static section => section.Varint(0)).Sequence(1).ToArray(),
            "The frame has no metadata section."
        },
        {
            "a full frame without a documents section", new TestFrameEncoder().Header(Wire.FrameKind.Query, minor: 1)
                .Section(Wire.Section.Metadata, static section => section.Byte(0)).Sequence(1).ToArray(),
            "The frame has no documents section."
        },
        {
            "a full frame with two sequence sections", [.. TestFrameEncoder.EncodeSequenced(Query(Live), 1), .. SequenceZero],
            "Section 3 appears twice."
        },
        {
            "a full frame with a 3-byte sequence", Kind(Wire.FrameKind.Query, static section => section.Raw([1, 0, 0])),
            "past the end of its section"
        },
        {
            "a full frame with a 5-byte sequence", Kind(Wire.FrameKind.Query, static section => section.Raw([1, 0, 0, 0, 0])),
            "Section 3 declared 5 bytes but its content used only 4."
        },
        { "a full frame with an empty sequence section", Kind(Wire.FrameKind.Query, static _ => { }), "past the end of its section" },
        {
            "a changes-only frame without a metadata section", new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: 1)
                .Section(Wire.Section.Documents, static section => section.Varint(0))
                .Section(Wire.Section.Changes, static section => section.ChangesPrefix(1, 3, 3, 0)).ToArray(),
            "The frame has no metadata section."
        },
        {
            "a changes-only frame without a documents section", new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: 1)
                .Section(Wire.Section.Metadata, static section => section.Byte(0))
                .Section(Wire.Section.Changes, static section => section.ChangesPrefix(1, 3, 3, 0)).ToArray(),
            "The frame has no documents section."
        },
        {
            "a changes-only frame without a changes section", new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: 1)
                .Section(Wire.Section.Metadata, static section => section.Byte(0))
                .Section(Wire.Section.Documents, static section => section.Varint(0)).ToArray(),
            "The frame has no changes section."
        },
        {
            "a changes-only frame with two changes sections", [.. Changes(static section => section.ChangesPrefix(1, 3, 3, 0)), .. SequenceZero],
            "Section 3 appears twice."
        },
        {
            "a changes-only frame with an unfinished section", [.. Changes(static section => section.ChangesPrefix(1, 3, 3, 0)), 9, 200, 0, 0, 0],
            "A section runs past the end of the frame."
        },

        // Rule 3: a full frame from before the one expected.
        { "a full frame older than expected", TestFrameEncoder.EncodeSequenced(Query(Live), 0), "Frame 0 is older than the frame expected next, 1." },

        // Rule 5: the snapshot of a changes-only frame has no pending writes.
        {
            "a snapshot with pending writes", Changes(static section => section.ChangesPrefix(1, 3, 3, 0), metadataFlags: Wire.MetadataFlags.HasPendingWrites),
            "A changes-only frame's snapshot has pending writes."
        },

        // Rule 6: a carried document's own flags are the snapshot's.
        {
            "a carried document with pending writes", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), Doc("a/2", new(false, true))),
            "A changes-only frame carries a document with pending writes."
        },
        {
            "a carried document from the cache in a snapshot from the server", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), Doc("a/2", Cached)),
            "isFromCache differs"
        },
        {
            "a carried document from the server in a snapshot from the cache", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), metadataFlags: Wire.MetadataFlags.FromCache, carried: Doc("a/2", Live)),
            "isFromCache differs"
        },
        {
            "the second carried document contradicting the snapshot", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 2).Change(0, 0).Change(1, 1), Doc("a/1", Live), Doc("a/2", Cached)),
            "isFromCache differs"
        },
        {
            "a contradicting document read before the metadata", new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: 1)
                .Section(Wire.Section.Documents, static section => section.Varint(1).Document(Doc("a/2", Live)))
                .Section(Wire.Section.Changes, static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1))
                .Section(Wire.Section.Metadata, static section => section.Byte(Wire.MetadataFlags.FromCache)).ToArray(),
            "isFromCache differs"
        },
        {
            "a carried document that does not exist", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), new FirestoreDocument("a/2", false, Live, FirestoreMap.Empty)),
            "A query snapshot holds a document that does not exist."
        },

        // Rule 7: the frame is the one expected next.
        {
            "an earlier sequence", Changes(static section => section.ChangesPrefix(0, 3, 3, 0)),
            "Changes-only frame 0 does not follow the last applied frame; frame 1 is expected."
        },
        { "a later sequence", Changes(static section => section.ChangesPrefix(2, 3, 3, 0)), "frame 1 is expected" },

        // Rule 8: the frame was made against the result the state holds.
        {
            "a smaller base", Changes(static section => section.ChangesPrefix(1, 2, 2, 0)),
            "against a result of 2 documents, but the previous result has 3"
        },
        { "a larger base", Changes(static section => section.ChangesPrefix(1, 4, 3, 1).Change(3, -1)), "against a result of 4 documents" },

        // Rule 9: the new result can't be larger than the base plus the documents carried.
        {
            "a result larger than the base with nothing carried", Changes(static section => section.ChangesPrefix(1, 3, 4, 0)),
            "A result of 4 documents can't come from 3 documents and 0 carried ones."
        },
        {
            "a result larger than the base and the carried documents", Changes(
                static section => section.ChangesPrefix(1, 3, 5, 1).Change(-1, 0), Doc("a/0", Live)),
            "A result of 5 documents can't come from 3 documents and 1 carried ones."
        },
        { "a result of 2^31-1 documents", Changes(static section => section.ChangesPrefix(1, 3, int.MaxValue, 0)), "can't come from" },

        // Rule 10: the number of changes is capped, and bounded by the bytes that could hold them.
        { "more changes than the limit", ManyReplacements(Wire.MaxChanges + 1), "lists 1025 changes; the format's limit is 1024" },
        {
            "more changes than the section can hold", Changes(static section => section.ChangesPrefix(1, 3, 3, 2).Change(0, -1).Raw([2, 1])),
            "Length 2 runs past the end of the section."
        },
        {
            "2^31-1 changes", Changes(static section => section.ChangesPrefix(1, 3, 3, int.MaxValue).Change(0, -1)),
            "runs past the end of the section"
        },

        // Rule 11: a change's type and which of its indexes are present go together.
        {
            "an unknown change type", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([3, 1, 1]), Doc("a/1", Live)),
            "Change type 3 is not supported."
        },
        {
            "an addition with an old index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([0, 1, 1]), Doc("a/1", Live)),
            "don't fit its type"
        },
        { "an addition without a new index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([0, 0, 0])), "don't fit its type" },
        {
            "a removal with a new index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([2, 1, 1]), Doc("a/1", Live)),
            "don't fit its type"
        },
        { "a removal without an old index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([2, 0, 0])), "don't fit its type" },
        {
            "a modification without an old index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([1, 0, 1]), Doc("a/1", Live)),
            "don't fit its type"
        },
        { "a modification without a new index", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Raw([1, 1, 0])), "don't fit its type" },

        // Rule 12: indexes are inside the list as it stands, which never outgrows the larger of the two results.
        {
            "a removal one past the end", Changes(static section => section.ChangesPrefix(1, 3, 2, 1).Change(3, -1)),
            "old index 3 is past the end of a result of 3 documents"
        },
        {
            "a removal past the end of the shortened list", Changes(static section => section.ChangesPrefix(1, 3, 1, 2).Change(2, -1).Change(2, -1)),
            "old index 2 is past the end of a result of 2 documents"
        },
        {
            "a modification far past the end", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(int.MaxValue - 1, 0), Doc("a/1", Live)),
            "is past the end of a result of 3 documents"
        },
        {
            "an addition past the end", Changes(static section => section.ChangesPrefix(1, 3, 4, 1).Change(-1, 4), Doc("a/4", Live)),
            "new index 4 is past the end of a result of 3 documents"
        },
        {
            "an addition far past the end", Changes(static section => section.ChangesPrefix(1, 3, 4, 1).Change(-1, int.MaxValue - 1), Doc("a/4", Live)),
            "is past the end of a result of 3 documents"
        },
        {
            "a move past the end of the list without the moved document", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(0, 3), Doc("a/1", Live)),
            "new index 3 is past the end of a result of 2 documents"
        },
        {
            // Removals come first in both SDKs' lists. The other way round, the list would briefly hold four.
            "an addition before the removal that makes room for it", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 2).Change(-1, 0).Change(3, -1), Doc("a/0", Live)),
            "adds a document to a result that already holds 3"
        },
        {
            "an addition with no carried document", Changes(static section => section.ChangesPrefix(1, 3, 3, 2).Change(0, -1).Change(-1, 0)),
            "need more than the 0 documents the frame carries"
        },
        {
            "a second modification with one carried document", Changes(
                static section => section.ChangesPrefix(1, 3, 3, 2).Change(0, 0).Change(1, 1), Doc("a/1", Live)),
            "need more than the 1 documents the frame carries"
        },

        // Rule 13: a modification names the document it replaces.
        {
            "a replacement of another document", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), Doc("a/9", Live)),
            "modifies \"a/9\", but the document at index 1 is \"a/2\""
        },
        {
            "a move of another document", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(0, 2), Doc("a/3", Live)),
            "modifies \"a/3\", but the document at index 0 is \"a/1\""
        },
        {
            "a replacement whose path differs in case", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(1, 1), Doc("A/2", Live)),
            "modifies \"A/2\""
        },

        // Rule 14: nothing is left over.
        {
            "bytes after the last change", Changes(static section => section.ChangesPrefix(1, 3, 3, 0).Byte(0)),
            "Section 3 declared 8 bytes but its content used only 7."
        },
        {
            "a whole change after the last one", Changes(static section => section.ChangesPrefix(1, 3, 2, 1).Change(0, -1).Change(0, -1)),
            "Section 3 declared 13 bytes but its content used only 10."
        },
        {
            "a carried document no change uses", Changes(static section => section.ChangesPrefix(1, 3, 3, 0), Doc("a/4", Live)),
            "carries 1 documents but its changes use only 0"
        },
        {
            "fewer documents than declared", Changes(static section => section.ChangesPrefix(1, 3, 3, 1).Change(0, -1)),
            "The changes leave 2 documents, but the frame declares a result of 3."
        },
        {
            "more documents than declared", Changes(static section => section.ChangesPrefix(1, 3, 2, 0)),
            "The changes leave 3 documents, but the frame declares a result of 2."
        },

        // Rule 15: varints have one shape, and a section's content can't run past it.
        {
            "a base count not in its shortest form", Changes(static section => section.Int32(1).Raw([0x83, 0x00]).Varint(3).Varint(0)),
            "A varint is not in its shortest form."
        },
        {
            "a new count longer than 5 bytes", Changes(static section => section.Int32(1).Varint(3).Raw([0xFF, 0xFF, 0xFF, 0xFF, 0x08]).Varint(0)),
            "A varint is longer than 5 bytes or larger than 2^31-1."
        },
        {
            "a change count not in its shortest form", Changes(static section => section.Int32(1).Varint(3).Varint(3).Raw([0x80, 0x00])),
            "A varint is not in its shortest form."
        },
        {
            "an old index not in its shortest form", Changes(static section => section.ChangesPrefix(1, 3, 2, 1).Byte(2).Raw([0x81, 0x00]).Varint(0)),
            "A varint is not in its shortest form."
        },
        {
            "a new index longer than 5 bytes", Changes(
                static section => section.ChangesPrefix(1, 3, 4, 1).Byte(0).Varint(0).Raw([0x80, 0x80, 0x80, 0x80, 0x80, 0x01]), Doc("a/4", Live)),
            "A varint is longer than 5 bytes or larger than 2^31-1."
        },
        { "an empty changes section", Changes(static _ => { }), "past the end of its section" },
        { "a changes section that ends inside its sequence", Changes(static section => section.Raw([1, 0, 0])), "past the end of its section" },
        { "a changes section that ends before its counts", Changes(static section => section.Int32(1).Varint(3)), "past the end of its section" },
        {
            "a changes section that ends inside a change", Changes(static section => section.ChangesPrefix(1, 3, 2, 1).Raw([2, 0x81, 0x81])),
            "past the end of its section"
        },
    };

    [Theory]
    [MemberData(nameof(RejectedFrames))]
    public void A_frame_the_state_cannot_apply_is_rejected_and_leaves_it_untouched(string because, byte[] frame, string expected)
    {
        QueryFrameState state = Primed(out FirestoreQuerySnapshot first);

        AssertRejected(state, frame, expected);

        // The listener is failed by now, but the state itself is sound: the frame it expected still applies.
        FirestoreQuerySnapshot next = state.Decode(RemoveLast(sequence: 1, baseCount: 3));
        Assert.Equal(["a/1", "a/2"], next.Documents.Select(static document => document.Path));
        Assert.Same(first.Documents[0], next.Documents[0]);
        Assert.False(string.IsNullOrEmpty(because));
    }

    // Rule 13 compares paths exactly. Compared as text, each of these would pass for the path the base holds, and the
    // change would replace a document Firestore considers a different one.
    [Theory]
    [InlineData("a/e\u0301", "the same letter written as e and a combining accent")]
    [InlineData("a/\u00E9\u200D", "the same path with a zero-width joiner after it")]
    [InlineData("a/\u00C9", "the same letter in the other case")]
    public void A_modification_whose_path_only_reads_like_the_documents_is_rejected(string path, string because)
    {
        var state = new QueryFrameState();
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, Doc("a/\u00E9", Live, 1)), 0));

        AssertRejected(
            state, TestFrameEncoder.Changes(Live, [Doc(path, Live, 2)], 1, 1, 1, [(0, 0)]),
            $"modifies \"{path}\", but the document at index 0 is \"a/\u00E9\"");

        // The exact path is the document.
        FirestoreQuerySnapshot next = state.Decode(TestFrameEncoder.Changes(Live, [Doc("a/\u00E9", Live, 2)], 1, 1, 1, [(0, 0)]));
        Assert.Equal(2, Assert.Single(next.Documents).Fields["n"].AsInteger());
        Assert.False(string.IsNullOrEmpty(because));
    }

    // Rule 13's message names the document the state holds, which did not come in the frame being rejected. A long
    // path there must not turn a small frame into a large allocation.
    [Theory]
    [InlineData(256, false)]
    [InlineData(257, true)]
    [InlineData(1_000_000, true)]
    public void A_rejected_modification_quotes_no_more_than_the_start_of_the_path_it_holds(int length, bool cut)
    {
        string held = "c/" + new string('x', length - 2);
        var state = new QueryFrameState();
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, Doc(held, Live, 1)), 0));
        byte[] frame = TestFrameEncoder.Changes(Live, [Doc("c/y", Live, 2)], 1, 1, 1, [(0, 0)]);
        AssertRejected(state, frame); // Warms the per-thread scratch and the exception path.

        long before = GC.GetAllocatedBytesForCurrentThread();
        Exception? failure = Record.Exception(() => state.Decode(frame));
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        string quoted = cut ? held[..256] + "..." : held;
        Assert.Equal(
            $"A change modifies \"c/y\", but the document at index 0 is \"{quoted}\".",
            Assert.IsType<PeerlessFormatException>(failure).Message.Split(" (at byte ")[0]);
        long bound = 48L * frame.Length + 16 * 1024;
        Assert.True(allocated <= bound, $"Rejecting a {frame.Length}-byte frame over a {length:N0}-character path allocated {allocated:N0} bytes (bound {bound:N0}).");
    }

    [Fact]
    public void A_cut_path_in_a_message_does_not_end_in_half_a_character()
    {
        // The 256th and 257th chars are one emoji.
        string held = "c/" + new string('x', 253) + "\U0001F600" + "tail";
        var state = new QueryFrameState();
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, Doc(held, Live, 1)), 0));

        PeerlessFormatException failure = AssertRejected(
            state, TestFrameEncoder.Changes(Live, [Doc("c/y", Live, 2)], 1, 1, 1, [(0, 0)]), "is \"" + held[..255] + "...\".");

        Assert.DoesNotContain(failure.Message, static character => char.IsSurrogate(character));
    }

    [Fact]
    public void As_many_changes_as_the_limit_apply()
    {
        QueryFrameState state = Primed(out _);

        FirestoreQuerySnapshot snapshot = state.Decode(ManyReplacements(Wire.MaxChanges));

        Assert.Equal(Wire.MaxChanges - 1, snapshot.Documents[1].Fields["n"].AsInteger());
        Assert.Equal(Wire.MaxChanges, state.Replaced);
    }

    // Counts a frame declares must not be allocated for before the frame has shown it can back them.
    public static TheoryData<string, byte[]> HostileCounts => new()
    {
        { "new count", Changes(static section => section.ChangesPrefix(1, 3, int.MaxValue, 0)) },
        { "base count", Changes(static section => section.ChangesPrefix(1, int.MaxValue, 3, 0)) },
        { "change count", Changes(static section => section.ChangesPrefix(1, 3, 3, int.MaxValue).Change(0, -1)) },
        { "change count just past the limit", ManyReplacements(Wire.MaxChanges + 1, carry: false) },
        { "old index", Changes(static section => section.ChangesPrefix(1, 3, 2, 1).Change(int.MaxValue - 1, -1)) },
        { "new index", Changes(static section => section.ChangesPrefix(1, 3, 4, 1).Change(-1, int.MaxValue - 1), Doc("a/4", Live)) },
    };

    [Theory]
    [MemberData(nameof(HostileCounts))]
    public void A_declared_count_is_rejected_before_anything_is_allocated_for_it(string count, byte[] frame)
    {
        QueryFrameState state = Primed(out _);
        AssertRejected(state, frame); // Warms the per-thread scratch and the exception path.

        long before = GC.GetAllocatedBytesForCurrentThread();
        Exception? failure = Record.Exception(() => state.Decode(frame));
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.IsType<PeerlessFormatException>(failure);
        long bound = 48L * frame.Length + 16 * 1024;
        Assert.True(allocated <= bound, $"A hostile {count} allocated {allocated:N0} bytes for a {frame.Length:N0}-byte frame (bound {bound:N0}).");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_working_list_is_no_longer_than_the_larger_result(bool rejected)
    {
        const int count = 1000;
        var state = new QueryFrameState();
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, [.. Enumerable.Range(0, count).Select(static index => Doc($"a/{index:D4}", Live, index))]), 0));

        // The largest result the frame's own bytes allow: the base plus the one document it carries. The rejected
        // variant claims that size but never adds the document, so it fails only after the list was allocated.
        byte[] frame = rejected
            ? Changes(static section => section.ChangesPrefix(1, count, count + 1, 0), Doc("a/9999", Live))
            : Changes(static section => section.ChangesPrefix(1, count, count + 1, 1).Change(-1, count), Doc("a/9999", Live));
        byte[] warm = Changes(static section => section.ChangesPrefix(0, count, count, 0));
        _ = Record.Exception(() => state.Decode(warm));

        long before = GC.GetAllocatedBytesForCurrentThread();
        Exception? failure = Record.Exception(() => state.Decode(frame));
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(rejected, failure is PeerlessFormatException);
        Assert.Equal(rejected ? count : count + 1, state.Documents!.Length);

        // One list. The slack is well under a second one, which would be another 8 bytes per document.
        long bound = 8L * (count + 1) + 48L * frame.Length + 2 * 1024;
        Assert.True(bound < 2 * 8L * count);
        TestContext.Current.SendDiagnosticMessage($"Working list for {count} documents, {(rejected ? "rejected" : "applied")}: {allocated:N0} bytes");
        Assert.True(allocated <= bound, $"Allocated {allocated:N0} bytes (bound {bound:N0}).");
    }

    [Fact]
    public void One_change_to_a_uniform_result_of_1000_documents_allocates_little_more_than_its_array()
    {
        const int count = 1000;
        FirestoreDocument[] documents = [.. Enumerable.Range(0, count).Select(static index => new FirestoreDocument(
            $"items/doc-{index:D5}", true, Live, new FirestoreMap(Enumerable.Range(0, 20).Select(field =>
                KeyValuePair.Create($"field-{field:D2}", FirestoreValue.FromString($"value {index} {field}"))))))];
        var state = new QueryFrameState();
        _ = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, documents), 0));

        // The first changes-only frame looks at every document's flags and leaves the result known to be uniform; the
        // one measured is the third, a single replacement in the middle.
        byte[][] frames = [.. Enumerable.Range(1, 3).Select(sequence => TestFrameEncoder.Changes(
            Live, [Doc($"items/doc-{500:D5}", Live, sequence)], (uint)sequence, count, count, [(500, 500)]))];
        _ = state.Decode(frames[0]);
        FirestoreQuerySnapshot previous = state.Decode(frames[1]);

        long before = GC.GetAllocatedBytesForCurrentThread();
        FirestoreQuerySnapshot snapshot = state.Decode(frames[2]);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(3, snapshot.Documents[500].Fields["n"].AsInteger());
        Assert.Same(previous.Documents[499], snapshot.Documents[499]);
        Assert.Equal(0, state.Rewrapped);

        // One array slot per document and the one document carried, with too little to spare for a second array.
        long bound = 8L * count + 2 * 1024;
        TestContext.Current.SendDiagnosticMessage($"One change in {count} documents: {allocated:N0} bytes");
        Assert.True(allocated <= bound, $"One change in {count} documents allocated {allocated:N0} bytes (bound {bound:N0}).");
    }

    // A result that shrinks is first worked on in a list as long as the previous one, then handed over in an array of
    // its own size: twice the slots, and no more.
    [Fact]
    public void A_result_that_shrinks_allocates_its_working_list_and_its_own_array()
    {
        const int count = 1000;
        FirestoreQuerySnapshot whole = Query(Live, [.. Enumerable.Range(0, count).Select(static index => Doc($"a/{index:D4}", Live, index))]);
        byte[] frame = RemoveLast(sequence: 1, baseCount: count);
        QueryFrameState Base()
        {
            var state = new QueryFrameState();
            _ = state.Decode(TestFrameEncoder.EncodeSequenced(whole, 0));
            return state;
        }

        _ = Base().Decode(frame); // Warms this thread's scratch and the code.
        QueryFrameState state = Base();

        long before = GC.GetAllocatedBytesForCurrentThread();
        FirestoreQuerySnapshot snapshot = state.Decode(frame);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(count - 1, snapshot.Documents.Count);
        long bound = 8L * count + 8L * (count - 1) + 2 * 1024;
        TestContext.Current.SendDiagnosticMessage($"Shrinking {count} documents by one: {allocated:N0} bytes");
        Assert.True(allocated <= bound, $"Shrinking {count} documents by one allocated {allocated:N0} bytes (bound {bound:N0}).");
        Assert.True(allocated >= 2 * 8L * (count - 1), $"Only {allocated:N0} bytes: the result did not get an array of its own size.");
    }

    // A document the frame doesn't carry, whose metadata has to change, costs one small object around the path and
    // fields it already had: about 40 bytes (docs/wire-format.md), measured on CoreCLR.
    [Fact]
    public void Giving_1000_kept_documents_the_new_metadata_allocates_about_40_bytes_each()
    {
        const int count = 1000;
        var pending = new FirestoreSnapshotMetadata(false, true);
        FirestoreQuerySnapshot whole = Query(pending, [.. Enumerable.Range(0, count).Select(index => Doc($"a/{index:D4}", pending, index))]);
        byte[] frame = TestFrameEncoder.Changes(Live, [], sequence: 1, count, count, []);
        QueryFrameState Base()
        {
            var state = new QueryFrameState();
            _ = state.Decode(TestFrameEncoder.EncodeSequenced(whole, 0));
            return state;
        }

        _ = Base().Decode(frame); // Warms this thread's scratch and the code.
        QueryFrameState state = Base();
        FirestoreDocument[] earlier = state.Documents!;

        long before = GC.GetAllocatedBytesForCurrentThread();
        FirestoreQuerySnapshot snapshot = state.Decode(frame);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(count, state.Rewrapped);
        Assert.All(snapshot.Documents, static document => Assert.Equal(Live, document.Metadata));
        Assert.Same(earlier[count / 2].Fields, snapshot.Documents[count / 2].Fields);
        long bound = 8L * count + 40L * count + 2 * 1024;
        TestContext.Current.SendDiagnosticMessage($"Rewrapping {count} documents: {allocated:N0} bytes");
        Assert.True(allocated <= bound, $"Rewrapping {count} documents allocated {allocated:N0} bytes (bound {bound:N0}).");
    }

    private const int Pool = 12;

    // One step of a listener's life: what happens to each of the pool's documents (most stay as they are), whether
    // the frame is full or changes-only, and the flags a full frame gives the snapshot and each document.
    private static readonly Gen<((int Action, int Rank, int Value, int Flags)[] Documents, bool Full, int Flags)> Step = Gen.Select(
        Gen.Select(Gen.Int[0, 9], Gen.Int[0, 4], Gen.Int[0, 2], Gen.Int[0, 3]).Array[Pool],
        Gen.Int[0, 4].Select(static roll => roll == 0),
        Gen.Int[0, 3]);

    [Fact]
    public void A_chain_of_changes_only_frames_gives_what_full_frames_would()
    {
        Gen.Select(Gen.Int[0, int.MaxValue], Step.Array[1, 10]).Sample(static (start, steps) =>
        {
            var state = new QueryFrameState();
            uint sequence = (uint)start;
            var model = new SortedSet<Entry>();
            FirestoreQuerySnapshot? previous = null;
            (long Full, long Changes, long Added, long Removed, long Moved, long Replaced, long Rewrapped) expected = default;

            for (int step = 0; step < steps.Length; step++)
            {
                SortedSet<Entry> next = previous is null ? Start(steps[step].Documents) : Next(model, steps[step].Documents);
                var metadata = new FirestoreSnapshotMetadata((steps[step].Flags & 1) != 0, HasPendingWrites: false);
                if (previous is null || steps[step].Full)
                {
                    FirestoreQuerySnapshot full = Full(next, steps[step]);

                    previous = state.Decode(TestFrameEncoder.EncodeSequenced(full, sequence));

                    SnapshotAssert.Equal(full, previous);
                    Assert.Null(state.Uniform);
                    expected.Full++;
                }
                else
                {
                    List<(int OldIndex, int NewIndex, Entry Entry)> changes = Diff(model, next);
                    byte[] frame = ChangesFrame(changes, metadata, sequence, model.Count, next.Count);
                    FirestoreDocument[] before = state.Documents!;
                    FirestoreDocument[] earlier = [.. previous.Documents];

                    FirestoreQuerySnapshot snapshot = state.Decode(frame);

                    // The same as a full frame of the new result would decode to.
                    FirestoreQuerySnapshot whole = Query(metadata, [.. next.Select(entry => entry.Document(metadata))]);
                    SnapshotAssert.Equal(SnapshotDecoder.Decode(TestFrameEncoder.Encode(whole)), snapshot);

                    // The previous snapshot still reads as it did, and the state holds the new one's own array.
                    Assert.Equal(earlier, previous.Documents);
                    Assert.Equal(earlier, before);
                    Assert.NotSame(before, state.Documents);
                    Assert.Equal(snapshot.Documents, state.Documents);
                    Assert.Equal(metadata, state.Uniform);

                    // A document the frame did not carry is the same object when its flags already fit, and otherwise
                    // a new one around the same path and fields.
                    var changed = changes.Select(static change => change.Entry.Id).ToHashSet();
                    foreach (FirestoreDocument document in snapshot.Documents)
                    {
                        FirestoreDocument? kept = earlier.SingleOrDefault(candidate => candidate.Path == document.Path);
                        if (kept is null || changed.Contains(int.Parse(document.Id, System.Globalization.CultureInfo.InvariantCulture)))
                        {
                            Assert.DoesNotContain(document, earlier);
                        }
                        else if (kept.Metadata == metadata)
                        {
                            Assert.Same(kept, document);
                        }
                        else
                        {
                            Assert.NotSame(kept, document);
                            Assert.Same(kept.Path, document.Path);
                            Assert.Same(kept.Fields, document.Fields);
                            expected.Rewrapped++;
                        }
                    }

                    expected.Changes++;
                    expected.Added += changes.Count(static change => change.OldIndex < 0);
                    expected.Removed += changes.Count(static change => change.NewIndex < 0);
                    expected.Moved += changes.Count(static change => change.OldIndex >= 0 && change.NewIndex >= 0 && change.OldIndex != change.NewIndex);
                    expected.Replaced += changes.Count(static change => change.OldIndex >= 0 && change.OldIndex == change.NewIndex);
                    previous = snapshot;
                }

                model = next;
                sequence++;
                Assert.Equal(sequence, state.Applied);
                Assert.Equal(expected, Counters(state));
            }
        });
    }

    [Fact]
    public void A_corrupted_or_truncated_changes_only_frame_applies_or_is_rejected_but_never_anything_else()
    {
        Gen.Select(Step, Step, Gen.Int.Array[1, 8], Gen.Byte.Array[8], Gen.Double[0, 1]).Sample(static (first, second, positions, values, fraction) =>
        {
            SortedSet<Entry> model = Start(first.Documents);
            SortedSet<Entry> next = Next(model, second.Documents);
            var metadata = new FirestoreSnapshotMetadata((second.Flags & 1) != 0, HasPendingWrites: false);
            byte[] frame = ChangesFrame(Diff(model, next), metadata, 1, model.Count, next.Count);
            QueryFrameState Base()
            {
                var state = new QueryFrameState();
                _ = state.Decode(TestFrameEncoder.EncodeSequenced(Full(model, first), 0));
                return state;
            }

            // Sections are written in order and all three are required, so no proper prefix can be a frame.
            AssertRejected(Base(), frame[..(int)(fraction * (frame.Length - 1))]);

            for (int index = 0; index < positions.Length; index++)
                frame[(int)((uint)positions[index] % (uint)frame.Length)] = values[index];
            QueryFrameState state = Base();
            var before = new Remembered(state);
            FirestoreQuerySnapshot snapshot;
            try
            {
                snapshot = state.Decode(frame);
            }
            catch (PeerlessFormatException failure)
            {
                Assert.InRange(failure.Offset, 0, frame.Length);
                before.AssertUnchanged(state);
                return;
            }

            // Whatever the bytes now say, what came out is a sound snapshot, and it is what the state holds.
            Assert.False(snapshot.Metadata.HasPendingWrites);
            Assert.All(snapshot.Documents, document => Assert.Equal(snapshot.Metadata, document.Metadata));
            SnapshotAssert.Equal(snapshot, SnapshotDecoder.Decode(TestFrameEncoder.Encode(snapshot)));
            Assert.Equal(snapshot.Documents, state.Documents);
            Assert.Equal(2u, state.Applied);
        });
    }

    // A document of the model: the query orders by rank, then by path.
    private sealed record Entry(int Id, int Rank, int Value) : IComparable<Entry>
    {
        public int CompareTo(Entry? other) =>
            other is null ? 1 : Rank != other.Rank ? Rank.CompareTo(other.Rank) : Id.CompareTo(other.Id);

        public FirestoreDocument Document(FirestoreSnapshotMetadata metadata) => new($"items/{Id:D2}", true, metadata, new FirestoreMap(
        [
            KeyValuePair.Create("rank", FirestoreValue.FromInteger(Rank)),
            KeyValuePair.Create("value", FirestoreValue.FromString($"value {Value}")),
        ]));
    }

    // A first result: most of the pool, so there is something to remove, move and keep.
    private static SortedSet<Entry> Start((int Action, int Rank, int Value, int Flags)[] steps) =>
        [.. Enumerable.Range(0, Pool).Where(id => steps[id].Action >= 3).Select(id => new Entry(id, steps[id].Rank, steps[id].Value))];

    // A full frame's snapshot: any snapshot flags, and each document its own.
    private static FirestoreQuerySnapshot Full(SortedSet<Entry> result, ((int Action, int Rank, int Value, int Flags)[] Documents, bool Full, int Flags) step) =>
        Query(new FirestoreSnapshotMetadata((step.Flags & 1) != 0, (step.Flags & 2) != 0), [.. result.Select(entry =>
            entry.Document(new FirestoreSnapshotMetadata((step.Documents[entry.Id].Flags & 1) != 0, (step.Documents[entry.Id].Flags & 2) != 0)))]);

    // The changes-only frame an encoder would send for these changes: every carried document has the snapshot's metadata.
    private static byte[] ChangesFrame(
        List<(int OldIndex, int NewIndex, Entry Entry)> changes, FirestoreSnapshotMetadata metadata, uint sequence, int baseCount, int newCount) =>
        TestFrameEncoder.Changes(
            metadata, [.. changes.Where(static change => change.NewIndex >= 0).Select(change => change.Entry.Document(metadata))],
            sequence, baseCount, newCount, [.. changes.Select(static change => (change.OldIndex, change.NewIndex))]);

    private static SortedSet<Entry> Next(SortedSet<Entry> current, (int Action, int Rank, int Value, int Flags)[] steps)
    {
        var next = new SortedSet<Entry>();
        for (int id = 0; id < Pool; id++)
        {
            Entry? entry = current.SingleOrDefault(candidate => candidate.Id == id);
            (int action, int rank, int value, _) = steps[id];
            Entry? after = action switch
            {
                <= 4 => entry,
                <= 6 => entry is null ? new Entry(id, rank, value) : null,
                7 => entry is null ? null : entry with { Rank = rank },
                8 => entry is null ? null : entry with { Value = value },
                _ => entry is null ? null : new Entry(id, rank, value),
            };
            if (after is not null)
                next.Add(after);
        }

        return next;
    }

    // The change list both SDKs report between two results (Android: DocumentChange.changesFromSnapshot over the
    // view's sorted changes): removals, then additions, then modifications, each in query order, with indexes into a
    // list that every earlier change has already been applied to.
    private static List<(int OldIndex, int NewIndex, Entry Entry)> Diff(SortedSet<Entry> before, SortedSet<Entry> after)
    {
        var tracker = new SortedSet<Entry>(before);
        var changes = new List<(int, int, Entry)>();
        foreach (Entry removed in before.Where(entry => after.All(other => other.Id != entry.Id)))
        {
            changes.Add((IndexOf(tracker, removed.Id), -1, removed));
            tracker.Remove(removed);
        }

        foreach (Entry added in after.Where(entry => before.All(other => other.Id != entry.Id)))
        {
            tracker.Add(added);
            changes.Add((-1, IndexOf(tracker, added.Id), added));
        }

        foreach (Entry modified in after.Where(entry => before.Any(other => other.Id == entry.Id && other != entry)))
        {
            int oldIndex = IndexOf(tracker, modified.Id);
            tracker.Remove(tracker.Single(entry => entry.Id == modified.Id));
            tracker.Add(modified);
            changes.Add((oldIndex, IndexOf(tracker, modified.Id), modified));
        }

        Assert.Equal(after.ToArray(), tracker.ToArray());
        return changes;

        static int IndexOf(SortedSet<Entry> set, int id) => set.TakeWhile(entry => entry.Id != id).Count();
    }

    // Everything a rejected frame must leave alone: the base array and what it holds, the expected sequence, and
    // every counter of the state. (Not the process-wide total: the property tests run on several threads at once.)
    private readonly struct Remembered(QueryFrameState state)
    {
        private readonly FirestoreDocument[]? documents = state.Documents;
        private readonly FirestoreDocument[]? contents = state.Documents is { } held ? [.. held] : null;
        private readonly FirestoreSnapshotMetadata? uniform = state.Uniform;
        private readonly uint applied = state.Applied;
        private readonly (long, long, long, long, long, long, long) counters = Counters(state);

        public void AssertUnchanged(QueryFrameState state)
        {
            Assert.Same(documents, state.Documents);
            if (contents is not null)
            {
                Assert.Equal(contents.Length, state.Documents!.Length);
                for (int index = 0; index < contents.Length; index++)
                    Assert.Same(contents[index], state.Documents[index]);
            }

            Assert.Equal(uniform, state.Uniform);
            Assert.Equal(applied, state.Applied);
            Assert.Equal(counters, Counters(state));
        }
    }

    private static PeerlessFormatException AssertRejected(QueryFrameState state, byte[] frame, string? expected = null)
    {
        var before = new Remembered(state);

        PeerlessFormatException failure = Assert.Throws<PeerlessFormatException>(() => state.Decode(frame));

        Assert.InRange(failure.Offset, 0, frame.Length);
        if (expected is not null)
            Assert.Contains(expected, failure.Message, StringComparison.Ordinal);
        before.AssertUnchanged(state);
        return failure;
    }

    private static (long Full, long Changes, long Added, long Removed, long Moved, long Replaced, long Rewrapped) Counters(QueryFrameState state) =>
        (state.FullFrames, state.ChangesFrames, state.Added, state.Removed, state.Moved, state.Replaced, state.Rewrapped);

    // A state that has applied one full frame, number 0: a/1, a/2 and a/3, all live with no pending writes.
    private static QueryFrameState Primed(out FirestoreQuerySnapshot first)
    {
        var state = new QueryFrameState();
        first = state.Decode(TestFrameEncoder.EncodeSequenced(Query(Live, Doc("a/1", Live, 1), Doc("a/2", Live, 2), Doc("a/3", Live, 3)), 0));
        return state;
    }

    // A valid changes-only frame that removes the last of `baseCount` documents.
    private static byte[] RemoveLast(uint sequence, int baseCount) =>
        TestFrameEncoder.Changes(Live, [], sequence, baseCount, baseCount - 1, [(baseCount - 1, -1)]);

    // A changes-only frame with the given carried documents and a changes section written raw by the caller.
    private static byte[] Changes(Action<TestFrameEncoder> changes, params FirestoreDocument[] carried) =>
        Changes(changes, metadataFlags: 0, carried);

    private static byte[] Changes(Action<TestFrameEncoder> changes, byte metadataFlags, params FirestoreDocument[] carried) =>
        new TestFrameEncoder().Header(Wire.FrameKind.QueryChanges, minor: Wire.ChangesMinorVersion)
            .Section(Wire.Section.Metadata, section => section.Byte(metadataFlags))
            .Section(Wire.Section.Documents, section =>
            {
                section.Varint(carried.Length);
                foreach (FirestoreDocument document in carried)
                    section.Document(document);
            })
            .Section(Wire.Section.Changes, changes)
            .ToArray();

    // A frame of the given kind with plain metadata, no documents and a section 3 written raw by the caller.
    private static byte[] Kind(byte kind, Action<TestFrameEncoder> section3) =>
        new TestFrameEncoder().Header(kind, minor: Wire.ChangesMinorVersion)
            .Section(Wire.Section.Metadata, static section => section.Byte(0))
            .Section(Wire.Section.Documents, static section => section.Varint(0))
            .Section(Wire.Section.Changes, section3)
            .ToArray();

    // `count` replacements of a/2 in place against the primed base, each carrying its own number.
    private static byte[] ManyReplacements(int count, bool carry = true) => Changes(
        section =>
        {
            section.ChangesPrefix(1, 3, 3, count);
            for (int index = 0; index < count; index++)
                section.Change(1, 1);
        },
        carry ? [.. Enumerable.Range(0, count).Select(static index => Doc("a/2", Live, index))] : []);

    private static FirestoreQuerySnapshot Query(FirestoreSnapshotMetadata metadata, params FirestoreDocument[] documents) =>
        new(metadata, documents);

    private static FirestoreDocument Doc(string path, FirestoreSnapshotMetadata metadata, long n = 0) =>
        new(path, true, metadata, new FirestoreMap([KeyValuePair.Create("n", FirestoreValue.FromInteger(n))]));
}
