using System.Text.Json;
using AdamE.Firestore.Peerless.macOS;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class FirestoreRequestTests
{
    public static TheoryData<FirestoreWrite> InvalidWrites => new()
    {
        new FirestoreWrite("items/a", FirestoreWriteKind.Update, [Field("count")], [Increment("count")]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Update, [Field("count")], ServerTimestamps: ["count"]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Update, Increments: [Increment("count")], ServerTimestamps: ["count"]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Update, [Field("count"), Field("count")]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Delete, [Field("count")]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Delete, Increments: [Increment("count")]),
        new FirestoreWrite("items/a", FirestoreWriteKind.Delete, ServerTimestamps: ["count"]),
    };

    [Theory]
    [MemberData(nameof(InvalidWrites), DisableDiscoveryEnumeration = true)]
    public void Rejects_ambiguous_or_discarded_fields(FirestoreWrite write) =>
        Assert.Throws<ArgumentException>(() => FirestoreRequest.Batch([write]));

    [Fact]
    public void Rejects_a_document_path_with_a_nul_character() =>
        Assert.Throws<ArgumentException>("writes",
            () => FirestoreRequest.Batch([new FirestoreWrite("items/a\0b", FirestoreWriteKind.Delete)]));

    [Fact]
    public void Encodes_distinct_fields_and_transforms_and_allows_an_empty_delete()
    {
        var update = new FirestoreWrite("items/a", FirestoreWriteKind.Update,
            [Field("address.score")], [Increment("count")], ["seen"]);
        var delete = new FirestoreWrite("items/b", FirestoreWriteKind.Delete);

        using var json = JsonDocument.Parse(FirestoreRequest.Batch([update, delete]));
        var fields = json.RootElement[0].GetProperty("fields");
        Assert.Equal(5, fields.GetProperty("address.score").GetInt64());
        Assert.Equal(1, fields.GetProperty("count").GetProperty("increment").GetInt64());
        Assert.True(fields.GetProperty("seen").GetProperty("serverTimestamp").GetBoolean());
        Assert.Equal("delete", json.RootElement[1].GetProperty("kind").GetString());
        Assert.Empty(json.RootElement[1].GetProperty("fields").EnumerateObject());
    }

    // The exact JSON that Convert in PeerlessMacNative.m reads: a tag it doesn't know is refused there, and an untagged
    // value is stored as the plain number, text or list it looks like.
    public static TheoryData<FirestoreValue, string> EncodedValues => new()
    {
        { FirestoreValue.Null, "null" },
        { FirestoreValue.FromBoolean(true), "true" },
        { FirestoreValue.FromBoolean(false), "false" },
        { FirestoreValue.FromInteger(long.MinValue), "-9223372036854775808" },
        { FirestoreValue.FromInteger(long.MaxValue), "9223372036854775807" },
        { FirestoreValue.FromString("open"), "\"open\"" },
        { FirestoreValue.FromDouble(1.75), """{"double":"1.75"}""" },
        // Untagged, a whole double would be stored as an integer.
        { FirestoreValue.FromDouble(2), """{"double":"2"}""" },
        { FirestoreValue.FromDouble(-0.0), """{"double":"-0"}""" },
        { FirestoreValue.FromDouble(double.Epsilon), """{"double":"5E-324"}""" },
        { FirestoreValue.FromDouble(double.NaN), """{"double":"NaN"}""" },
        { FirestoreValue.FromDouble(double.NegativeInfinity), """{"double":"-Infinity"}""" },
        { FirestoreValue.FromReference("rooms/lobby"), """{"reference":"rooms/lobby"}""" },
        // Before 1970 the seconds are negative and the nanoseconds still count up.
        { FirestoreValue.FromTimestamp(new FirestoreTimestamp(-1, 999_999_999)), """{"timestamp":[-1,999999999]}""" },
        { FirestoreValue.FromArray(new FirestoreArray([])), "[]" },
        {
            FirestoreValue.FromArray(new FirestoreArray([FirestoreValue.FromInteger(1),
                FirestoreValue.FromTimestamp(new FirestoreTimestamp(5, 6)), FirestoreValue.Null])),
            """[1,{"timestamp":[5,6]},null]"""
        },
    };

    [Theory]
    [MemberData(nameof(EncodedValues), DisableDiscoveryEnumeration = true)]
    public void Encodes_each_kind_of_value_the_same_in_a_write_and_a_filter(FirestoreValue value, string expected)
    {
        var field = KeyValuePair.Create("value", value);
        using var batch = JsonDocument.Parse(
            FirestoreRequest.Batch([new FirestoreWrite("items/a", FirestoreWriteKind.Set, [field])]));
        using var query = JsonDocument.Parse(FirestoreRequest.Query(new FirestoreQuery([field])));

        Assert.Equal(expected, batch.RootElement[0].GetProperty("fields").GetProperty("value").GetRawText());
        Assert.Equal(expected, query.RootElement.GetProperty("filters")[0][1].GetRawText());
    }

    [Fact]
    public void Rejects_descending_order_without_an_order_field() =>
        Assert.Throws<ArgumentException>(() => FirestoreRequest.Query(new FirestoreQuery([], Descending: true)));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Rejects_nonpositive_limits(int limit) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FirestoreRequest.Query(new FirestoreQuery([], Limit: limit)));

    [Fact]
    public void Encodes_descending_order_and_the_smallest_valid_limit()
    {
        using var json = JsonDocument.Parse(FirestoreRequest.Query(
            new FirestoreQuery([], OrderBy: "address.score", Descending: true, Limit: 1)));

        Assert.Equal("address.score", json.RootElement.GetProperty("order").GetString());
        Assert.True(json.RootElement.GetProperty("descending").GetBoolean());
        Assert.Equal(1, json.RootElement.GetProperty("limit").GetInt32());
    }

    [Fact]
    public void Encodes_a_query_with_neither_order_nor_limit()
    {
        using var json = JsonDocument.Parse(FirestoreRequest.Query(new FirestoreQuery([])));

        Assert.False(json.RootElement.TryGetProperty("order", out _));
        Assert.False(json.RootElement.TryGetProperty("descending", out _));
        Assert.False(json.RootElement.TryGetProperty("limit", out _));
    }

    private static KeyValuePair<string, FirestoreValue> Field(string name) =>
        KeyValuePair.Create(name, FirestoreValue.FromInteger(5));

    private static KeyValuePair<string, long> Increment(string name) => KeyValuePair.Create(name, 1L);
}
