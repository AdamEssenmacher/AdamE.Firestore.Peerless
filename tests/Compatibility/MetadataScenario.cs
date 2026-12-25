using System.Text;

namespace AdamE.Firestore.Peerless.Tests.Compatibility;

/// <summary>The same fixture, listener matrix and ordered assertions run on both mobile SDKs.</summary>
internal abstract partial class MetadataScenario(string fixture, Action<string> log)
{
    protected const string Project = "demo-peerless";
    protected const int Port = 8181;
    protected const string Document = "item";
    protected readonly string Collection = $"compat_{Guid.ParseExact(fixture, "N"):N}";
    protected abstract string Host { get; }
    protected abstract IDisposable Warm(WarmQuery warm);
    protected abstract Task DisableNetwork();
    protected abstract Task EnableNetwork();
    protected abstract IDisposable Listen(bool isQuery, bool include, MetadataTrace trace);
    protected abstract Action ListenNative(bool isQuery, bool include, MetadataTrace trace);

    protected static Observation Read(FirestoreDocument doc, FirestoreSnapshotMetadata metadata) =>
        new(doc.Path, doc.Fields["marker"].AsString(), metadata);

    // A timed-out seed PATCH can commit after its cleanup DELETE. Keep it off the
    // snapshot test's item path. Marker-only documents also lack the ordered rank field.
    protected string MetadataPath => $"{Collection}/metadata";
    private string Path => $"{Collection}/{Document}";

    public async Task Run()
    {
        using var client = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, UseProxy = false })
            { Timeout = TimeSpan.FromSeconds(8) };
        var uri = new Uri($"http://{Host}:{Port}/v1/projects/{Project}/databases/(default)/documents/{MetadataPath}");

        async Task Write(string value)
        {
            string json = """{"fields":{"marker":{"stringValue":"VALUE"}}}""".Replace("VALUE", value);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await client.PatchAsync(uri, content);
            response.EnsureSuccessStatusCode();
        }

        bool passed = false;
        try
        {
            await Write("seed");
            // Populate both the query target and the document cache before attaching listeners.
            // Otherwise a query response can race a document listener's first server response.
            // Keep the target active because the memory cache can eagerly evict unreferenced data.
            var warm = new WarmQuery(MetadataPath, log);
            using var registration = Warm(warm);
            await warm.WaitAsync(TimeSpan.FromSeconds(12));
            await DisableNetwork();
            await Observe(() => Write("change"));
            passed = true;
        }
        finally
        {
            try
            {
                using var cleanup = await client.DeleteAsync(uri);
                cleanup.EnsureSuccessStatusCode();
            }
            catch (Exception error) when (!passed)
            {
                log($"Fixture cleanup also failed: {error.Message}");
            }
        }
    }

    private async Task Observe(Func<Task> change)
    {
        List<MetadataTrace> all = [];
        List<MetadataTrace> included = [];
        Stack<Action> remove = new();
        try
        {
            foreach (bool isQuery in new[] { true, false })
            foreach (bool include in new[] { false, true })
            {
                string name = $"{(isQuery ? "query" : "document")} {(include ? "include" : "default")}";
                var peerless = new MetadataTrace($"Peerless {name}", log);
                var ordinary = new MetadataTrace($"binding {name}", log);
                all.AddRange([peerless, ordinary]);
                if (include)
                    included.AddRange([peerless, ordinary]);

                remove.Push(Listen(isQuery, include, peerless).Dispose);
                remove.Push(ListenNative(isQuery, include, ordinary));
            }

            Task Expect(List<MetadataTrace> traces, string marker, bool cache) =>
                Task.WhenAll(traces.Select(t => t.Expect(new(MetadataPath, marker, new(cache, false)))));

            await Expect(all, "seed", true);
            await EnableNetwork();
            await Expect(included, "seed", false);
            await change();
            await Expect(all, "change", false);
        }
        finally
        {
            while (remove.TryPop(out var stop))
                stop();
        }
    }
}
