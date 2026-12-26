using System.Buffers.Binary;
using System.Text;

namespace AdamE.Firestore.Peerless.Tests;

/// <summary>
/// A test-only encoder written straight from docs/wire-format.md. It produces the golden fixtures and drives the round
/// trip properties. The shipping encoders are native (Java on Android); this one only checks the spec and the decoder.
/// </summary>
internal sealed class TestFrameEncoder
{
    private readonly List<byte> bytes = [];

    public static byte[] Encode(FirestoreSnapshot snapshot) => snapshot switch
    {
        FirestoreQuerySnapshot query => Encode(Wire.FrameKind.Query, query.Metadata, query.Documents),
        FirestoreDocumentSnapshot document => Encode(Wire.FrameKind.Document, document.Metadata, [document.Document]),
        _ => throw new ArgumentException("Unknown snapshot type.", nameof(snapshot)),
    };

    public static byte[] Encode(byte kind, FirestoreSnapshotMetadata metadata, IReadOnlyList<FirestoreDocument> documents)
    {
        var encoder = new TestFrameEncoder();
        encoder.Header(kind);
        encoder.Section(Wire.Section.Metadata, section => section.Byte(MetadataFlags(metadata)));
        encoder.Section(Wire.Section.Documents, section =>
        {
            section.Varint(documents.Count);
            foreach (FirestoreDocument document in documents)
                section.Document(document);
        });
        return [.. encoder.bytes];
    }

    /// <summary>
    /// A query snapshot frame as an encoder in changes mode writes it (version 1.1): minor 1, and a sequence section
    /// after the documents.
    /// </summary>
    public static byte[] EncodeSequenced(FirestoreQuerySnapshot snapshot, uint sequence)
    {
        var encoder = new TestFrameEncoder();
        encoder.Header(Wire.FrameKind.Query, minor: Wire.ChangesMinorVersion);
        encoder.Section(Wire.Section.Metadata, section => section.Byte(MetadataFlags(snapshot.Metadata)));
        encoder.Section(Wire.Section.Documents, section =>
        {
            section.Varint(snapshot.Documents.Count);
            foreach (FirestoreDocument document in snapshot.Documents)
                section.Document(document);
        });
        encoder.Sequence(sequence);
        return [.. encoder.bytes];
    }

    /// <summary>
    /// A changes-only frame (kind 3). <paramref name="carried"/> holds the added and modified documents in the order
    /// the changes use them; an index of -1 means none, and a change's type follows from which index is missing.
    /// With <paramref name="raised"/> false the frame's "not raised" flag is set.
    /// </summary>
    public static byte[] Changes(
        FirestoreSnapshotMetadata metadata, IReadOnlyList<FirestoreDocument> carried, uint sequence, int baseCount,
        int newCount, IReadOnlyList<(int OldIndex, int NewIndex)> changes, bool raised = true)
    {
        var encoder = new TestFrameEncoder();
        encoder.Header(Wire.FrameKind.QueryChanges, minor: Wire.ChangesMinorVersion);
        encoder.Section(Wire.Section.Metadata, section => section.Byte(MetadataFlags(metadata)));
        encoder.Section(Wire.Section.Documents, section =>
        {
            section.Varint(carried.Count);
            foreach (FirestoreDocument document in carried)
                section.Document(document);
        });
        encoder.Section(Wire.Section.Changes, section =>
        {
            section.ChangesPrefix(sequence, baseCount, newCount, changes.Count, raised ? (byte)0 : Wire.ChangesFlags.NotRaised);
            foreach ((int oldIndex, int newIndex) in changes)
                section.Change(oldIndex, newIndex);
        });
        return [.. encoder.bytes];
    }

    public static byte MetadataFlags(FirestoreSnapshotMetadata metadata) => (byte)(
        (metadata.IsFromCache ? Wire.MetadataFlags.FromCache : 0)
        | (metadata.HasPendingWrites ? Wire.MetadataFlags.HasPendingWrites : 0));

    public TestFrameEncoder Header(byte kind, byte major = Wire.MajorVersion, byte minor = Wire.MinorVersion)
    {
        bytes.AddRange(Wire.Magic);
        bytes.Add(major);
        bytes.Add(minor);
        bytes.Add(kind);
        bytes.Add(0);
        return this;
    }

    public TestFrameEncoder Section(byte id, Action<TestFrameEncoder> payload)
    {
        var body = new TestFrameEncoder();
        payload(body);
        bytes.Add(id);
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(length, (uint)body.bytes.Count);
        bytes.AddRange(length);
        bytes.AddRange(body.bytes);
        return this;
    }

    /// <summary>Section 3 of a query snapshot frame in changes mode: the frame's sequence number.</summary>
    public TestFrameEncoder Sequence(uint sequence) =>
        Section(Wire.Section.Changes, section => section.Int32(unchecked((int)sequence)));

    /// <summary>
    /// The start of a changes section's content, before its changes: the sequence, the flags byte (0 unless the frame
    /// is not raised) and the three counts.
    /// </summary>
    public TestFrameEncoder ChangesPrefix(uint sequence, int baseCount, int newCount, int changeCount, byte flags = 0) =>
        Int32(unchecked((int)sequence)).Byte(flags).Varint(baseCount).Varint(newCount).Varint(changeCount);

    /// <summary>One change. An index of -1 means none: no old index is an addition, no new index a removal.</summary>
    public TestFrameEncoder Change(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 && newIndex < 0)
            throw new ArgumentException("A change needs an old index, a new index or both.");
        byte type = oldIndex < 0 ? Wire.ChangeType.Added : newIndex < 0 ? Wire.ChangeType.Removed : Wire.ChangeType.Modified;
        return Byte(type).Varint(oldIndex + 1).Varint(newIndex + 1);
    }

    public TestFrameEncoder Document(FirestoreDocument document)
    {
        String(document.Path);
        Byte((byte)(
            (document.Exists ? Wire.DocumentFlags.Exists : 0)
            | (document.Metadata.IsFromCache ? Wire.DocumentFlags.FromCache : 0)
            | (document.Metadata.HasPendingWrites ? Wire.DocumentFlags.HasPendingWrites : 0)));
        if (document.Exists)
            MapBody(document.Fields);
        return this;
    }

    public TestFrameEncoder Value(FirestoreValue value)
    {
        switch (value.Kind)
        {
            case FirestoreValueKind.Null:
                Byte(Wire.Tag.Null);
                break;
            case FirestoreValueKind.Boolean:
                Byte(value.AsBoolean() ? Wire.Tag.True : Wire.Tag.False);
                break;
            case FirestoreValueKind.Integer:
                Byte(Wire.Tag.Integer).Int64(value.AsInteger());
                break;
            case FirestoreValueKind.Double:
                Byte(Wire.Tag.Double).Int64(BitConverter.DoubleToInt64Bits(value.AsDouble()));
                break;
            case FirestoreValueKind.String:
                Byte(Wire.Tag.String).String(value.AsString());
                break;
            case FirestoreValueKind.Bytes:
                Byte(Wire.Tag.Bytes).Varint(value.AsBytes().Length);
                bytes.AddRange(value.AsBytes().Span);
                break;
            case FirestoreValueKind.Timestamp:
                Byte(Wire.Tag.Timestamp).Int64(value.AsTimestamp().Seconds).Int32(value.AsTimestamp().Nanoseconds);
                break;
            case FirestoreValueKind.GeoPoint:
                Byte(Wire.Tag.GeoPoint)
                    .Int64(BitConverter.DoubleToInt64Bits(value.AsGeoPoint().Latitude))
                    .Int64(BitConverter.DoubleToInt64Bits(value.AsGeoPoint().Longitude));
                break;
            case FirestoreValueKind.Reference:
                Byte(Wire.Tag.Reference).String(value.AsReferencePath());
                break;
            case FirestoreValueKind.Array:
                Byte(Wire.Tag.Array).Varint(value.AsArray().Count);
                foreach (FirestoreValue item in value.AsArray())
                    Value(item);
                break;
            case FirestoreValueKind.Map:
                Byte(Wire.Tag.Map).MapBody(value.AsMap());
                break;
            case FirestoreValueKind.Unsupported:
                Byte(Wire.Tag.Unsupported).String(value.UnsupportedTypeName ?? string.Empty);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(value), value.Kind, "Unknown kind.");
        }

        return this;
    }

    public TestFrameEncoder MapBody(FirestoreMap map)
    {
        Varint(map.Count);
        foreach ((string key, FirestoreValue item) in map)
            String(key).Value(item);
        return this;
    }

    public TestFrameEncoder Byte(byte value)
    {
        bytes.Add(value);
        return this;
    }

    public TestFrameEncoder Raw(ReadOnlySpan<byte> value)
    {
        bytes.AddRange(value);
        return this;
    }

    public TestFrameEncoder Int32(int value)
    {
        Span<byte> buffer = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(buffer, value);
        bytes.AddRange(buffer);
        return this;
    }

    public TestFrameEncoder Int64(long value)
    {
        Span<byte> buffer = stackalloc byte[8];
        BinaryPrimitives.WriteInt64LittleEndian(buffer, value);
        bytes.AddRange(buffer);
        return this;
    }

    public TestFrameEncoder Varint(int value)
    {
        uint remaining = (uint)value;
        while (remaining >= 0x80)
        {
            bytes.Add((byte)(remaining | 0x80));
            remaining >>= 7;
        }

        bytes.Add((byte)remaining);
        return this;
    }

    public TestFrameEncoder String(string value)
    {
        byte[] utf8 = Encoding.UTF8.GetBytes(value);
        Varint(utf8.Length);
        bytes.AddRange(utf8);
        return this;
    }

    public byte[] ToArray() => [.. bytes];
}
