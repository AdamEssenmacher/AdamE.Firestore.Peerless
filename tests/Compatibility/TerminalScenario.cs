namespace AdamE.Firestore.Peerless.Tests.Compatibility;

internal abstract partial class MetadataScenario
{
    protected abstract IDisposable Watch(string collection, bool query, TerminalTrace trace);
    protected abstract void CheckNativeDenial(FirestoreListenException error);
    protected abstract Task CheckRefusedQuery(TerminalTrace trace);

    public async Task Recovery()
    {
        const string guarded = "access/guarded";
        const string pulse = "access/independent";
        string target = $"{Collection}/{guarded}";
        string control = $"{Collection}/{pulse}";
        var invalid = new TerminalTrace("invalid query", log);
        await CheckRefusedQuery(invalid);
        invalid.AssertQuiet();

        await Publish($"{guarded}/{Document}", 1);
        await Publish($"{pulse}/{Document}", 1);
        var independent = new TerminalTrace("independent", log);
        using var unaffected = Watch(control, false, independent);
        await independent.Expect($"{control}/{Document}", 1, initial: true);

        var query = new TerminalTrace("denied query", log);
        var document = new TerminalTrace("denied document", log);
        using var failedQuery = Watch(target, true, query);
        using var failedDocument = Watch(target, false, document);
        CheckNativeDenial(await query.Denied());
        CheckNativeDenial(await document.Denied());

        // The independent listener stays registered throughout an offline interval.
        await DisableNetwork();
        await independent.Expect($"{control}/{Document}", 1, cached: true);
        await EnableNetwork();
        await independent.Expect($"{control}/{Document}", 1);
        await Publish("grant", 1);

        // Keep the failed registrations undisposed through recovery. The SDK error
        // must be terminal even if the caller delays releasing its handles.
        var freshQuery = new TerminalTrace("replacement query", log);
        var freshDocument = new TerminalTrace("replacement document", log);
        using var replacementQuery = Watch(target, true, freshQuery);
        using var replacementDocument = Watch(target, false, freshDocument);
        string path = $"{target}/{Document}";
        await freshQuery.Expect(path, 1, initial: true);
        await freshDocument.Expect(path, 1, initial: true);
        await Publish($"{guarded}/{Document}", 2);
        await freshQuery.Expect(path, 2);
        await freshDocument.Expect(path, 2);
        query.AssertQuiet();
        document.AssertQuiet();
        failedQuery.Dispose();
        failedDocument.Dispose();
        replacementQuery.Dispose();
        replacementDocument.Dispose();

        // A new listener on the same target is the barrier for observing a later write.
        var last = new TerminalTrace("final query", log);
        using var barrier = Watch(target, true, last);
        await last.Expect(path, 2, initial: true);
        await Publish($"{guarded}/{Document}", 3);
        await last.Expect(path, 3);
        await Publish($"{pulse}/{Document}", 2);
        await independent.Expect($"{control}/{Document}", 2);
        barrier.Dispose();
        unaffected.Dispose();
        invalid.AssertQuiet();
        query.AssertQuiet();
        document.AssertQuiet();
        freshQuery.AssertQuiet();
        freshDocument.AssertQuiet();
        independent.AssertQuiet();
        last.AssertQuiet();

        await Publish($"{guarded}/{Document}", null);
        await Publish($"{pulse}/{Document}", null);
        await Publish("grant", null);
    }
}
