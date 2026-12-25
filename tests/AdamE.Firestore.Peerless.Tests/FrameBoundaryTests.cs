using System.Buffers.Binary;
using System.Security.Cryptography;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class FrameBoundaryTests
{
    [Fact]
    public void Large_document_matches_both_native_writers_and_round_trips()
    {
        var binary = new byte[3360 * 256];
        for (int i = 0; i < binary.Length; i++)
            binary[i] = (byte)(i & 255);
        var entries = Enumerable.Range(0, 16381)
            .Select(i => KeyValuePair.Create($"k{i}", FirestoreValue.Null))
            .Append(KeyValuePair.Create("list", FirestoreValue.FromArray(new FirestoreArray(
                Enumerable.Range(0, 16384).Select(i => FirestoreValue.FromBoolean(i % 2 != 0))))))
            .Append(KeyValuePair.Create("text", FirestoreValue.FromString(string.Concat(Enumerable.Repeat("😀", 4096)))))
            .Append(KeyValuePair.Create("blob", FirestoreValue.FromBytes(binary)));
        var fields = new FirestoreMap(entries);
        var snapshot = new FirestoreDocumentSnapshot(default, new FirestoreDocument("fixtures/large", true, default, fields));
        byte[] frame = TestFrameEncoder.Encode(snapshot);
        string path = Path.Combine(FixturesDirectoryAttribute.Resolve(), "document-large.sha256");
        Assert.Equal(File.ReadAllText(path).Trim(), Convert.ToHexStringLower(SHA256.HashData(frame)));
        FirestoreDocument actual = SnapshotDecoder.DecodeDocument(frame).Document;
        Assert.Equal(snapshot.Document.Path, actual.Path);
        Assert.True(fields.Equals(actual.Fields));
    }

    [Theory]
    [MemberData(nameof(GoldenFixtureTests.Names), MemberType = typeof(GoldenFixtureTests))]
    public void Golden_frames_reject_every_truncated_prefix_and_survive_single_bit_mutations(string name)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(FixturesDirectoryAttribute.Resolve(), name + ".bin"));
        for (int length = 0; length < bytes.Length; length++)
            Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.Decode(bytes.AsSpan(0, length)));

        // Some changes are legal (including new minor versions). Re-encode those snapshots to
        // check their contents independently of the original header and reserved bits.
        for (int bit = 0; bit < bytes.Length * 8; bit++)
        {
            int index = bit / 8;
            byte mask = (byte)(1 << (bit % 8));
            bytes[index] ^= mask;
            FirestoreSnapshot decoded;
            try { decoded = SnapshotDecoder.Decode(bytes); }
            catch (PeerlessFormatException error)
            {
                Assert.InRange(error.Offset, 0, bytes.Length);
                continue;
            }
            finally { bytes[index] ^= mask; }
            SnapshotAssert.Equal(decoded, SnapshotDecoder.Decode(TestFrameEncoder.Encode(decoded)));
        }
        SnapshotAssert.Equal(GoldenFixtures.All[name], SnapshotDecoder.Decode(bytes));
    }

    // The mutations above accept a refusal, so they can't show that these bits are ignored. The known bits are checked
    // first, to prove that the offset is the right byte.
    [Theory]
    // The header's reserved byte, the metadata section's flags and the document's flags.
    [InlineData(Wire.HeaderLength - 1, 0, 0xFF)]
    [InlineData(Wire.HeaderLength + 5, Wire.MetadataFlags.FromCache, 0xFC)]
    [InlineData(Wire.HeaderLength + 16, Wire.DocumentFlags.Exists | Wire.DocumentFlags.HasPendingWrites, 0xF8)]
    public void Reserved_and_unknown_flag_bits_are_ignored(int offset, int known, int unknown)
    {
        var fields = new FirestoreMap([KeyValuePair.Create("n", FirestoreValue.FromInteger(5))]);
        var document = new FirestoreDocument("a/1", true, new(false, true), fields);
        var snapshot = new FirestoreDocumentSnapshot(new(true, false), document);
        byte[] frame = TestFrameEncoder.Encode(snapshot);
        Assert.Equal(known, frame[offset]);

        frame[offset] |= (byte)unknown;

        SnapshotAssert.Equal(snapshot, SnapshotDecoder.Decode(frame));
    }

    [Theory]
    [InlineData(0x7fffffffU)]
    [InlineData(0x80000000U)]
    [InlineData(0xffffffffU)]
    public void Unsigned_section_lengths_cannot_wrap_the_end_offset(uint length)
    {
        var frame = new TestFrameEncoder().Header(Wire.FrameKind.Query).Section(99, _ => { })
            .Section(Wire.Section.Metadata, b => b.Byte(0))
            .Section(Wire.Section.Documents, b => b.Varint(0)).ToArray();
        BinaryPrimitives.WriteUInt32LittleEndian(frame.AsSpan(Wire.HeaderLength + 1), length);
        var error = Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.DecodeQuery(frame));
        Assert.Equal(Wire.HeaderLength, error.Offset);
    }

    private static byte[] SingleValue(Action<TestFrameEncoder> write) =>
        new TestFrameEncoder().Header(Wire.FrameKind.Document)
            .Section(Wire.Section.Metadata, b => b.Byte(0))
            .Section(Wire.Section.Documents, b =>
                write(b.Varint(1).String("a/1").Byte(Wire.DocumentFlags.Exists).Varint(1).String("v")))
            .ToArray();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mixed_containers_share_one_depth_budget(bool arrayFirst)
    {
        byte[] Nested(int levels) => SingleValue(b =>
        {
            for (int i = 0; i < levels; i++)
            {
                if ((i % 2 == 0) == arrayFirst)
                    b.Byte(Wire.Tag.Array).Varint(1);
                else
                    b.Byte(Wire.Tag.Map).Varint(1).String("key");
            }
            b.Byte(Wire.Tag.Null);
        });

        byte[] valid = Nested(Wire.MaxDepth - 1);
        Assert.Equal(valid, TestFrameEncoder.Encode(SnapshotDecoder.DecodeDocument(valid)));
        byte[] invalid = Nested(Wire.MaxDepth);
        var error = Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.DecodeDocument(invalid));
        Assert.Contains("depth", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(Wire.Tag.Array)]
    [InlineData(Wire.Tag.Map)]
    [InlineData(Wire.Tag.Bytes)]
    [InlineData(Wire.Tag.String)]
    [InlineData(Wire.Tag.Unsupported)]
    public void Impossible_counts_fail_before_allocating_payloads(byte tag)
    {
        byte[] frame = SingleValue(b => b.Byte(tag).Varint(int.MaxValue));
        void Reject() => Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.DecodeDocument(frame));
        Reject(); // Warm the per-thread cache and exception path.
        long start = GC.GetAllocatedBytesForCurrentThread();
        Reject();
        Assert.InRange(GC.GetAllocatedBytesForCurrentThread() - start, 0, 64 * 1024);
    }

    [Fact]
    public void Unsupported_type_names_require_valid_utf8_and_remain_distinct_from_null_and_absence()
    {
        // First four-byte code point beyond U+10FFFF.
        byte[] invalid = SingleValue(b => b.Byte(Wire.Tag.Unsupported).Varint(4).Raw([0xf4, 0x90, 0x80, 0x80]));
        Assert.Contains("UTF-8", Assert.Throws<PeerlessFormatException>(() => SnapshotDecoder.Decode(invalid)).Message);
        var doc = SnapshotDecoder.DecodeDocument(TestFrameEncoder.Encode(GoldenFixtures.All["document-scalars"])).Document;
        Assert.Equal("com.google.firebase.firestore.VectorValue", doc.Fields["unsupported"].UnsupportedTypeName);
        Assert.Equal(FirestoreValueKind.Null, doc.Fields["null"].Kind);
        Assert.False(doc.Fields.ContainsKey("missing"));
    }
}
