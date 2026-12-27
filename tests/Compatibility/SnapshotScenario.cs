using System.Text;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

internal abstract partial class MetadataScenario
{
    protected abstract void Attach(View view, SnapshotPair pair);
    protected abstract Task Commit(bool reject);
    protected abstract bool IsMissingDocument(Exception error);

    protected async Task ExpectMissingDocument(Task commit)
    {
        try
        {
            await commit.WaitAsync(TimeSpan.FromSeconds(15));
        }
        catch (Exception error) when (IsMissingDocument(error))
        {
            log($"Batch rejected: {error.Message}");
            return;
        }
        throw new InvalidOperationException("Expected missing-document precondition failure");
    }

    protected async Task VerifyUnrelatedFault(Exception unrelated)
    {
        try
        {
            await ExpectMissingDocument(Task.FromException(unrelated));
        }
        catch (Exception error) when (ReferenceEquals(error, unrelated))
        {
            return;
        }
        throw new InvalidOperationException($"Unrelated error counted as NOT_FOUND: {unrelated}");
    }

    private SnapshotPair Subscribe(View view)
    {
        var pair = new SnapshotPair(view, log);
        try { Attach(view, pair); return pair; }
        catch { pair.Dispose(); throw; }
    }

    /// <summary>
    /// For cases one platform adds: a write from outside the SDK, as this scenario's own steps make them. A null
    /// <paramref name="rank"/> deletes the document. <paramref name="rich"/> writes it with a field of every other
    /// kind beside its rank, as the semantics case creates its document.
    /// </summary>
    protected Task PublishOutside(string id, int? rank, bool rich = false) => Publish(id, rank, rich);

    /// <summary>
    /// For cases one platform adds: writes a document from outside the SDK with exactly these fields, given as a
    /// REST document's "fields" object (<c>{"rank":{"integerValue":"1"},"stamp":{"nullValue":null}}</c>).
    /// </summary>
    protected async Task PublishFieldsOutside(string id, string fields)
    {
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        var uri = new Uri($"http://{Host}:{Port}/v1/projects/{Project}/databases/(default)/documents/{Collection}/{id}");
        using var content = new StringContent("""{"fields":FIELDS}""".Replace("FIELDS", fields), Encoding.UTF8, "application/json");
        using var response = await client.PatchAsync(uri, content);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// For cases one platform adds: several writes from outside the SDK in one commit, which Firestore applies
    /// together, so a listener is told of them in one snapshot. Each document is left with its rank alone; a null
    /// rank deletes it.
    /// </summary>
    protected async Task CommitOutside(IEnumerable<(string Id, int? Rank)> writes)
    {
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        string root = $"projects/{Project}/databases/(default)/documents";
        const string update = """{"update":{"name":"NAME","fields":{"rank":{"integerValue":"RANK"}}}}""";
        const string delete = """{"delete":"NAME"}""";
        IEnumerable<string> each = writes.Select(write =>
            (write.Rank is int rank
                ? update.Replace("RANK", rank.ToString(System.Globalization.CultureInfo.InvariantCulture))
                : delete).Replace("NAME", $"{root}/{Collection}/{write.Id}"));
        string json = """{"writes":[WRITES]}""".Replace("WRITES", string.Join(",", each));
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync(new Uri($"http://{Host}:{Port}/v1/{root}:commit"), content);
        response.EnsureSuccessStatusCode();
    }

    private async Task Publish(string id, int? rank, bool rich = false)
    {
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        string root = $"projects/{Project}/databases/(default)/documents";
        var uri = new Uri($"http://{Host}:{Port}/v1/{root}/{Collection}/{id}");
        if (rank is null)
        {
            using var deleted = await client.DeleteAsync(uri);
            deleted.EnsureSuccessStatusCode();
            return;
        }

        const string values = """
            ,"minimum":{"integerValue":"-9223372036854775808"},
            "maximum":{"integerValue":"9223372036854775807"},
            "explicit":{"nullValue":null},
            "time":{"timestampValue":"2025-04-21T12:00:00.123456Z"},
            "ref":{"referenceValue":"REFERENCE"},
            "bytes":{"bytesValue":"AAH/"},
            "point":{"geoPointValue":{"latitude":35.0,"longitude":-104.25}},
            "nested":{"mapValue":{"fields":{"list":{"arrayValue":{"values":[{"doubleValue":1.5},{"booleanValue":true}]}}}}},
            "vector":{"mapValue":{"fields":{"__type__":{"stringValue":"__vector__"},"value":{"arrayValue":{"values":[{"doubleValue":1.0}]}}}}}
            """;
        string fields = rich ? values.Replace("REFERENCE", $"{root}/{Path}") : "";
        string json = """{"fields":{"rank":{"integerValue":"RANK"}EXTRA}}"""
            .Replace("RANK", rank.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).Replace("EXTRA", fields);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PatchAsync(uri, content);
        response.EnsureSuccessStatusCode();
    }

    public async Task Semantics()
    {
        using var document = Subscribe(View.Document);
        using var ordered = Subscribe(View.Ordered);
        using var first = Subscribe(View.First);
        string other = $"{Collection}/other";
        var server = new FirestoreSnapshotMetadata(false, false);

        async Task<FirestoreDocument> Item(string phase, int? rank, Transition transition = Transition.Strict)
        {
            var doc = (await document.Expect(transition, phase, server, Path)).Single();
            if (rank is null ? doc.Exists || doc.Fields.Count != 0 :
                !doc.Exists || doc.Fields["rank"].AsInteger() != rank)
                throw new InvalidOperationException($"{phase}: unexpected document {doc}");
            return doc;
        }

        await Item("missing", null, Transition.Initial);
        await ordered.Expect(Transition.Initial, "empty", server);
        await first.Expect(Transition.Initial, "empty", server);

        await Publish(Document, 2, rich: true);
        var fields = (await Item("create", 2)).Fields;
        if (fields["minimum"].AsInteger() != long.MinValue || fields["maximum"].AsInteger() != long.MaxValue ||
            fields["explicit"].Kind != FirestoreValueKind.Null || fields.ContainsKey("missing") ||
            fields["vector"].Kind != FirestoreValueKind.Unsupported)
            throw new InvalidOperationException($"Incorrect boundary or unsupported values: {fields}");
        await ordered.Expect("create", server, Path);
        await first.Expect("create", server, Path);

        await Publish("other", 1);
        await ordered.Expect("enter", server, other, Path);
        await first.Expect("enter", server, other);
        await Publish(Document, 0);
        await Item("modify", 0);
        await ordered.Expect("reorder", server, Path, other);
        await first.Expect("reorder", server, Path);

        await Publish(Document, null);
        await Item("delete", null);
        await ordered.Expect("leave", server, other);
        await first.Expect("leave", server, other);
        await Publish("other", null);
        await ordered.Expect("empty again", server);
        await first.Expect("empty again", server);

        // Persist the final committed state. The launcher kills the process and starts a new
        // one with the same fixture id and no network before any listener is attached.
        await Publish(Document, 3);
        await Item("persist", 3);
        await ordered.Expect("persist", server, Path);
        await first.Expect("persist", server, Path);
    }

    public async Task Restart()
    {
        await DisableNetwork();
        using var document = Subscribe(View.Document);
        using var ordered = Subscribe(View.Ordered);

        async Task<FirestoreDocument> Check(string phase, bool cache, bool pending, int rank,
            Transition transition = Transition.Strict)
        {
            var expected = new FirestoreSnapshotMetadata(cache, pending);
            var row = (await document.Expect(transition, phase, expected, Path)).Single();
            var queryRow = (await ordered.Expect(transition, phase, expected, Path)).Single();
            if (!row.Exists || row.Fields["rank"].AsInteger() != rank || !row.Fields.Equals(queryRow.Fields) ||
                row.Metadata.HasPendingWrites != pending || queryRow.Metadata.HasPendingWrites != pending)
                throw new InvalidOperationException($"{phase}: unexpected document {row} or query {queryRow}");
            return row;
        }

        await Check("offline restart", true, false, 3);
        Task write = Commit(false);
        var local = await Check("local write", true, true, 4);
        if (write.IsCompleted || local.Fields["stamp"].Kind != FirestoreValueKind.Null)
            throw new InvalidOperationException("Expected unresolved server time and unacknowledged write offline");
        await EnableNetwork();
        await write.WaitAsync(TimeSpan.FromSeconds(15));
        var accepted = await Check("confirmed", false, false, 4, Transition.Reconnect);
        if (accepted.Fields["stamp"].Kind != FirestoreValueKind.Timestamp)
            throw new InvalidOperationException("Missing resolved server timestamp");

        await DisableNetwork();
        await Check("disconnected", true, false, 4);
        // Updating a nonexistent second document forces rejection of the entire atomic batch.
        Task rejected = Commit(true);
        await Check("tentative batch", true, true, 9);
        if (rejected.IsCompleted)
            throw new InvalidOperationException("Batch completed while offline");
        await EnableNetwork();
        await ExpectMissingDocument(rejected);
        var restored = await Check("rollback", false, false, 4, Transition.Reconnect);
        if (!restored.Fields.Equals(accepted.Fields))
            throw new InvalidOperationException($"Rollback changed the committed state: {restored}");
        await Publish(Document, null);
        await ordered.Expect("cleanup", new(false, false));
    }
}
