using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace AdamE.Firestore.Peerless.macOS;

/// <summary>A query on one collection.</summary>
/// <remarks>Query field names use dots to address nested fields, as update field names do.</remarks>
/// <param name="Filters">Fields and the values they must equal. A document must match all of them.</param>
/// <param name="OrderBy">The field to order by, or <see langword="null"/> for Firestore's own order. Documents without
/// this field are left out.</param>
/// <param name="Descending">Order from the highest value down. Needs <paramref name="OrderBy"/>.</param>
/// <param name="Limit">The most documents to return, or <see langword="null"/> for no limit.</param>
public sealed record FirestoreQuery(
    IReadOnlyList<KeyValuePair<string, FirestoreValue>> Filters,
    string? OrderBy = null,
    bool Descending = false,
    int? Limit = null);

/// <summary>What a <see cref="FirestoreWrite"/> does to its document.</summary>
public enum FirestoreWriteKind
{
    /// <summary>Creates the document, or replaces all of it.</summary>
    Set,

    /// <summary>Creates the document, or changes only the named fields. A dot in a field name is part of the
    /// name.</summary>
    Merge,

    /// <summary>Changes only the named fields. Dots in a field name address nested fields. The server rejects the batch
    /// if the document doesn't exist.</summary>
    Update,

    /// <summary>Deletes the document. The write can't have fields.</summary>
    Delete,
}

/// <summary>One write in an atomic batch. A field may appear in only one of the three lists.</summary>
/// <param name="DocumentPath">The document's path from the database root, such as <c>rooms/lobby</c>.</param>
/// <param name="Kind">What to do to the document.</param>
/// <param name="Fields">Fields to store, with their values. Bytes, geo points and maps can't be sent.</param>
/// <param name="Increments">Fields the server adds a number to.</param>
/// <param name="ServerTimestamps">Fields the server sets to the time it accepts the batch.</param>
public sealed record FirestoreWrite(
    string DocumentPath,
    FirestoreWriteKind Kind,
    IReadOnlyList<KeyValuePair<string, FirestoreValue>>? Fields = null,
    IReadOnlyList<KeyValuePair<string, long>>? Increments = null,
    IReadOnlyList<string>? ServerTimestamps = null);

internal static class FirestoreRequest
{
    // The native side reads these strings up to the first NUL, so it would use a different document, collection, host or
    // library. Batch paths travel as JSON, which keeps the NUL, but no listener could then follow that document.
    public static void ThrowIfContainsNul(string value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        if (value.Contains('\0'))
            throw new ArgumentException("The value contains a NUL character (U+0000).", paramName);
        ThrowIfMalformed(value, paramName);
    }

    // Firestore text is UTF-8, which has no form for half of a surrogate pair. Encoding one writes U+FFFD in its place,
    // so two different .NET strings would name the same document or field, and a write could land on the wrong one.
    public static void ThrowIfMalformed(string value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        for (int i = 0; i < value.Length; i++)
        {
            if (char.IsHighSurrogate(value[i]) && i + 1 < value.Length && char.IsLowSurrogate(value[i + 1]))
                i++;
            else if (char.IsSurrogate(value[i]))
                throw new ArgumentException(
                    $"The value has an unpaired surrogate (U+{(int)value[i]:X4}) at index {i}, which Firestore can't store.",
                    paramName);
        }
    }

    public static string Query(FirestoreQuery query) => Encode(writer =>
    {
        if (query.Descending && query.OrderBy is null)
            throw new ArgumentException("Descending order requires an order field.", nameof(query));
        if (query.Limit is < 1)
            throw new ArgumentOutOfRangeException(nameof(query), query.Limit, "The query limit must be positive.");

        writer.WriteStartObject();
        writer.WriteStartArray("filters");
        foreach (var (field, value) in query.Filters)
        {
            ThrowIfMalformed(field, nameof(query));
            writer.WriteStartArray();
            writer.WriteStringValue(field);
            WriteValue(writer, value);
            writer.WriteEndArray();
        }
        writer.WriteEndArray();
        if (query.OrderBy is { } order)
        {
            ThrowIfMalformed(order, nameof(query));
            writer.WriteString("order", order);
            writer.WriteBoolean("descending", query.Descending);
        }
        if (query.Limit is { } limit)
            writer.WriteNumber("limit", limit);
        writer.WriteEndObject();
    });

    public static string Batch(IReadOnlyList<FirestoreWrite> writes) => Encode(writer =>
    {
        writer.WriteStartArray();
        foreach (var write in writes)
        {
            ThrowIfContainsNul(write.DocumentPath, nameof(writes));
            ValidateFields(write);
            writer.WriteStartObject();
            writer.WriteString("path", write.DocumentPath);
            writer.WriteString("kind", write.Kind switch
            {
                FirestoreWriteKind.Set => "set",
                FirestoreWriteKind.Merge => "merge",
                FirestoreWriteKind.Update => "update",
                FirestoreWriteKind.Delete => "delete",
                _ => throw new ArgumentOutOfRangeException(nameof(writes)),
            });
            writer.WriteStartObject("fields");
            foreach (var (name, value) in write.Fields ?? [])
            {
                writer.WritePropertyName(name);
                WriteValue(writer, value);
            }
            foreach (var (name, increment) in write.Increments ?? [])
            {
                writer.WriteStartObject(name);
                writer.WriteNumber("increment", increment);
                writer.WriteEndObject();
            }
            foreach (var name in write.ServerTimestamps ?? [])
            {
                writer.WriteStartObject(name);
                writer.WriteBoolean("serverTimestamp", true);
                writer.WriteEndObject();
            }
            writer.WriteEndObject();
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    });

    private static void ValidateFields(FirestoreWrite write)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        void Add(string name)
        {
            if (write.Kind == FirestoreWriteKind.Delete)
                throw new ArgumentException("A delete cannot include fields or transforms.", nameof(write));
            ThrowIfMalformed(name, nameof(write));
            if (!names.Add(name))
                throw new ArgumentException($"Field '{name}' is supplied more than once.", nameof(write));
        }

        foreach (var (name, _) in write.Fields ?? [])
            Add(name);
        foreach (var (name, _) in write.Increments ?? [])
            Add(name);
        foreach (var name in write.ServerTimestamps ?? [])
            Add(name);
    }

    private static string Encode(Action<Utf8JsonWriter> write)
    {
        var bytes = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(bytes))
            write(writer);
        return Encoding.UTF8.GetString(bytes.WrittenSpan);
    }

    private static void WriteValue(Utf8JsonWriter writer, FirestoreValue value)
    {
        switch (value.Kind)
        {
            case FirestoreValueKind.Null:
                writer.WriteNullValue();
                break;
            case FirestoreValueKind.Boolean:
                writer.WriteBooleanValue(value.AsBoolean());
                break;
            case FirestoreValueKind.Integer:
                writer.WriteNumberValue(value.AsInteger());
                break;
            case FirestoreValueKind.String:
                var text = value.AsString();
                ThrowIfMalformed(text, nameof(value));
                writer.WriteStringValue(text);
                break;
            case FirestoreValueKind.Double:
                TaggedText(writer, "double", value.AsDouble().ToString("R", CultureInfo.InvariantCulture));
                break;
            case FirestoreValueKind.Reference:
                var path = value.AsReferencePath();
                ThrowIfMalformed(path, nameof(value));
                TaggedText(writer, "reference", path);
                break;
            case FirestoreValueKind.Timestamp:
                var timestamp = value.AsTimestamp();
                writer.WriteStartObject();
                writer.WriteStartArray("timestamp");
                writer.WriteNumberValue(timestamp.Seconds);
                writer.WriteNumberValue(timestamp.Nanoseconds);
                writer.WriteEndArray();
                writer.WriteEndObject();
                break;
            case FirestoreValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in value.AsArray())
                    WriteValue(writer, item);
                writer.WriteEndArray();
                break;
            default:
                throw new NotSupportedException($"Cannot send a Firestore {value.Kind} value.");
        }
    }

    private static void TaggedText(Utf8JsonWriter writer, string name, string text)
    {
        writer.WriteStartObject();
        writer.WriteString(name, text);
        writer.WriteEndObject();
    }
}
