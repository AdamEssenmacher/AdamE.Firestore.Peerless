using System.Buffers;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Seeds, updates and deletes documents through the Firestore emulator's REST API, with .NET's own HTTP stack, so writing
/// creates no Java or Objective-C objects: the process-wide counts the runs record (JNI global references, Objective-C peers)
/// hold only what listening costs (issue #23). Every write is a <c>documents:commit</c>.
/// </summary>
/// <remarks>
/// The handler is an explicit <see cref="SocketsHttpHandler"/>: the platforms' default handlers (AndroidMessageHandler,
/// NSUrlSessionHandler) are built on Java and Objective-C objects, the very thing this class exists to avoid.
/// </remarks>
internal sealed class EmulatorWriter : IDisposable
{
    // Commit has no deadline of its own, so an unreachable emulator would otherwise leave the run waiting forever
    // instead of reporting its outcome.
    private static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(60);

    private const string Database = $"projects/{BenchmarkPlan.ProjectId}/databases/(default)";

    private readonly HttpClient client;
    private readonly Uri commit;
    private readonly string emulator;

    public EmulatorWriter(string host, int port)
    {
        emulator = $"{host}:{port}";
        commit = new Uri($"http://{emulator}/v1/{Database}/documents:commit");
        client = new HttpClient(new SocketsHttpHandler
        {
            // The emulator is local: a proxy lookup would only cost time (and on iOS, CFNetwork calls).
            UseProxy = false,
            AllowAutoRedirect = false,
        })
        {
            // Each write has its own deadline (WriteTimeout), with an error that says what timed out.
            Timeout = Timeout.InfiniteTimeSpan,
        };
        // The emulator's admin token: writes bypass security rules, as the Firestore SDKs' writes did with none loaded.
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "owner");
    }

    /// <summary>Sets <see cref="SeedSpec.Document"/> for indexes [start, start + count) in one commit.</summary>
    public Task SeedBatchAsync(string collection, int start, int count)
    {
        byte[] body = Commit(writer =>
        {
            for (int index = start; index < start + count; index++)
                WriteSet(writer, collection, BenchmarkPlan.DocumentId(index), SeedSpec.Document(index));
        });
        return SendAsync(body, $"Seeding {collection}");
    }

    public Task SeedPayloadAsync(string collection, int count, bool blob)
    {
        // Keep the entire REST commit below 1 MiB even with base64 expansion.
        byte[] body = Commit(writer =>
        {
            for (int i = 0; i < count; i++)
            {
                var fields = SeedSpec.Document(i);
                fields["payload"] = blob ? new byte[64 * 1024] : new string('x', 512 * 1024);
                WriteSet(writer, collection, BenchmarkPlan.DocumentId(i), fields);
            }
        });
        return SendAsync(body, $"Seeding {collection}");
    }

    /// <summary>Sets <see cref="SeedSpec.EveryKind"/> as one document.</summary>
    public Task SeedEveryKindAsync(string collection, string documentId)
    {
        byte[] body = Commit(writer => WriteSet(writer, collection, documentId, SeedSpec.EveryKind()));
        return SendAsync(body, $"Seeding {collection}/{documentId}");
    }

    /// <summary>
    /// Prepares setting <c>version</c> and <c>updatedAt</c> (now) on one existing document, as the SDKs' Update does
    /// (only those fields change, and the write fails if the document is missing). Everything but the send happens
    /// here, so the phases' write→callback timer, started between the two, counts only the write.
    /// </summary>
    public Func<Task> PrepareUpdate(string collection, string documentId, long version)
    {
        Dictionary<string, object?> fields = UpdatedFields(version);
        byte[] body = Commit(writer => WriteUpdate(writer, collection, documentId, fields));
        string what = $"The update of {collection}/{documentId} to version {version}";
        return () => SendAsync(body, what);
    }

    /// <summary>
    /// As <see cref="PrepareUpdate"/> for many documents in one commit, which Firestore applies as a whole: a listener
    /// sees all of them change in one snapshot. Every document gets the same <c>version</c> and <c>updatedAt</c>.
    /// </summary>
    /// <remarks>
    /// The emulator (v1.22.0) took 5,000 such writes in one commit when tried, so it does not apply the 500-write
    /// limit Firestore once had; the request body is what bounds a commit.
    /// </remarks>
    public Func<Task> PrepareUpdates(string collection, IReadOnlyList<string> documentIds, long version)
    {
        Dictionary<string, object?> fields = UpdatedFields(version);
        byte[] body = Commit(writer =>
        {
            foreach (string documentId in documentIds)
                WriteUpdate(writer, collection, documentId, fields);
        });
        string what = $"The update of {documentIds.Count} documents of {collection} to version {version}";
        return () => SendAsync(body, what);
    }

    /// <summary>Prepares deleting documents in one commit, which a listener sees as one snapshot.</summary>
    public Func<Task> PrepareDeletes(string collection, IReadOnlyList<string> documentIds)
    {
        byte[] body = Commit(writer =>
        {
            foreach (string documentId in documentIds)
            {
                writer.WriteStartObject();
                writer.WriteString("delete", $"{Database}/documents/{collection}/{documentId}");
                writer.WriteEndObject();
            }
        });
        string what = $"The delete of {documentIds.Count} documents of {collection}";
        return () => SendAsync(body, what);
    }

    /// <summary>
    /// Prepares setting <see cref="SeedSpec.Document"/> for these indexes in one commit: a document that was deleted
    /// is there again as it was seeded.
    /// </summary>
    public Func<Task> PrepareSeeds(string collection, IReadOnlyList<int> indexes)
    {
        byte[] body = Commit(writer =>
        {
            foreach (int index in indexes)
                WriteSet(writer, collection, BenchmarkPlan.DocumentId(index), SeedSpec.Document(index));
        });
        string what = $"The write of {indexes.Count} documents of {collection}";
        return () => SendAsync(body, what);
    }

    public void Dispose() => client.Dispose();

    private async Task SendAsync(byte[] body, string what)
    {
        using var timeout = new CancellationTokenSource(WriteTimeout);
        using var content = new ByteArrayContent(body);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        try
        {
            using HttpResponseMessage response =
                await client.PostAsync(commit, content, timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
                throw new HttpRequestException(
                    $"{what} was refused by the Firestore emulator "
                    + $"({(int)response.StatusCode} {response.ReasonPhrase}): {error.ReplaceLineEndings(" ")}",
                    inner: null,
                    response.StatusCode);
            }
        }
        catch (OperationCanceledException exception) when (timeout.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"{what} was not acknowledged within {WriteTimeout.TotalSeconds:0}s; is the Firestore emulator "
                + $"reachable at {emulator}?", exception);
        }
        catch (HttpRequestException exception) when (exception.StatusCode is null)
        {
            // No response at all (connection refused, say).
            throw new HttpRequestException(
                $"{what} failed: {exception.Message}; is the Firestore emulator reachable at {emulator}?", exception);
        }
    }

    // A CommitRequest body: {"writes": [...]}, the writes written by the callback.
    private static byte[] Commit(Action<Utf8JsonWriter> writes)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteStartArray("writes");
            writes(writer);
            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        return buffer.WrittenSpan.ToArray();
    }

    private static Dictionary<string, object?> UpdatedFields(long version) => new(StringComparer.Ordinal)
    {
        ["version"] = version,
        ["updatedAt"] = Now(),
    };

    // An update write masked to the two fields an update changes, refused if the document is missing.
    private static void WriteUpdate(
        Utf8JsonWriter writer, string collection, string documentId, IReadOnlyDictionary<string, object?> fields)
    {
        writer.WriteStartObject();
        WriteDocument(writer, "update", collection, documentId, fields);
        writer.WriteStartObject("updateMask");
        writer.WriteStartArray("fieldPaths");
        writer.WriteStringValue("version");
        writer.WriteStringValue("updatedAt");
        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.WriteStartObject("currentDocument");
        writer.WriteBoolean("exists", true);
        writer.WriteEndObject();
        writer.WriteEndObject();
    }

    // An update write without a mask: replaces the whole document, as the SDKs' Set does.
    private static void WriteSet(
        Utf8JsonWriter writer, string collection, string documentId, IReadOnlyDictionary<string, object?> fields)
    {
        writer.WriteStartObject();
        WriteDocument(writer, "update", collection, documentId, fields);
        writer.WriteEndObject();
    }

    private static void WriteDocument(
        Utf8JsonWriter writer, string property, string collection, string documentId,
        IReadOnlyDictionary<string, object?> fields)
    {
        writer.WriteStartObject(property);
        writer.WriteString("name", $"{Database}/documents/{collection}/{documentId}");
        WriteFields(writer, fields);
        writer.WriteEndObject();
    }

    private static void WriteFields(Utf8JsonWriter writer, IReadOnlyDictionary<string, object?> fields)
    {
        writer.WriteStartObject("fields");
        foreach ((string key, object? value) in fields)
        {
            writer.WritePropertyName(key);
            WriteValue(writer, value);
        }

        writer.WriteEndObject();
    }

    // One PlainModel value as a Firestore REST Value (the proto3 JSON form of google.firestore.v1.Value).
    private static void WriteValue(Utf8JsonWriter writer, object? value)
    {
        writer.WriteStartObject();
        switch (value)
        {
            case null:
                writer.WriteNull("nullValue");
                break;
            case string text:
                writer.WriteString("stringValue", text);
                break;
            case long number:
                // int64 is a JSON string in proto3 JSON, so the extremes survive.
                writer.WriteString("integerValue", number.ToString(CultureInfo.InvariantCulture));
                break;
            case double number:
                writer.WritePropertyName("doubleValue");
                WriteDouble(writer, number);
                break;
            case bool flag:
                writer.WriteBoolean("booleanValue", flag);
                break;
            case byte[] bytes:
                writer.WriteBase64String("bytesValue", bytes);
                break;
            case PlainTimestamp time:
                writer.WriteString("timestampValue", Rfc3339(time));
                break;
            case PlainReference reference:
                writer.WriteString("referenceValue", $"{Database}/documents/{reference.Path}");
                break;
            case PlainGeoPoint point:
                writer.WriteStartObject("geoPointValue");
                writer.WritePropertyName("latitude");
                WriteDouble(writer, point.Latitude);
                writer.WritePropertyName("longitude");
                WriteDouble(writer, point.Longitude);
                writer.WriteEndObject();
                break;
            case List<object?> items:
                writer.WriteStartObject("arrayValue");
                writer.WriteStartArray("values");
                foreach (object? item in items)
                    WriteValue(writer, item);
                writer.WriteEndArray();
                writer.WriteEndObject();
                break;
            case IReadOnlyDictionary<string, object?> map:
                writer.WriteStartObject("mapValue");
                WriteFields(writer, map);
                writer.WriteEndObject();
                break;
            default:
                throw new NotSupportedException($"SeedSpec has no Firestore REST form for {value.GetType().Name}.");
        }

        writer.WriteEndObject();
    }

    private static void WriteDouble(Utf8JsonWriter writer, double number)
    {
        if (double.IsNaN(number))
            writer.WriteStringValue("NaN"); // proto3 JSON's spellings; a JSON number can't be one of these
        else if (double.IsPositiveInfinity(number))
            writer.WriteStringValue("Infinity");
        else if (double.IsNegativeInfinity(number))
            writer.WriteStringValue("-Infinity");
        else if (number == 0 && double.IsNegative(number))
            // The emulator parses doubles through BigDecimal, which has no negative zero: "-0" arrives as 0.0. A
            // negative number too small for a double rounds to -0.0 instead, keeping the sign.
            writer.WriteRawValue("-1e-400");
        else
            writer.WriteNumberValue(number); // shortest round-trip form: read back, it is this double bit for bit
    }

    // RFC 3339 in UTC with all nine fractional digits (the emulator keeps six, as Firestore does).
    private static string Rfc3339(PlainTimestamp time) =>
        DateTimeOffset.FromUnixTimeSeconds(time.Seconds).ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)
        + "." + time.Nanoseconds.ToString("D9", CultureInfo.InvariantCulture) + "Z";

    private static PlainTimestamp Now()
    {
        long ticks = DateTime.UtcNow.Ticks - DateTime.UnixEpoch.Ticks;
        return new PlainTimestamp(
            ticks / TimeSpan.TicksPerSecond, (int)(ticks % TimeSpan.TicksPerSecond) * 100);
    }
}
