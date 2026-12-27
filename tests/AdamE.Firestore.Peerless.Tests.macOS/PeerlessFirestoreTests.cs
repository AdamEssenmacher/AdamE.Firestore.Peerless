using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using AdamE.Firestore.Peerless.macOS;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests.macOS;

// One class, so the tests run one at a time: they share the process's Firestore, and some measure its native memory.
public sealed class PeerlessFirestoreTests
{
    private const string FirestoreDomain = "FIRFirestoreErrorDomain";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    // Continues on another thread, so the rest of a test never runs inside a native callback.
    private static TaskCompletionSource<T> Pending<T>() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    [Fact]
    public async Task Delivers_a_local_write_to_document_and_query_listeners()
    {
        var document = Pending<FirestoreDocumentSnapshot>();
        var query = Pending<FirestoreQuerySnapshot>();
        // The network is off, so this batch never completes. Listeners see it as a pending write.
        Host.Client.Commit([Write("rooms/lobby", "open")], static _ => { });

        using var one = Host.Client.ListenToDocument("rooms/lobby", snapshot => document.TrySetResult(snapshot),
            error => document.TrySetException(error));
        using var all = Host.Client.ListenToQuery("rooms",
            new FirestoreQuery([KeyValuePair.Create("state", FirestoreValue.FromString("open"))]),
            snapshot => query.TrySetResult(snapshot), error => query.TrySetException(error));

        var room = (await document.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken)).Document;
        Assert.Equal("open", room.Fields["state"].AsString());
        Assert.True(room.Metadata.HasPendingWrites);
        var rooms = await query.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        Assert.Equal("rooms/lobby", Assert.Single(rooms.Documents).Path);
    }

    [Fact]
    public void Disposing_a_listener_releases_its_callbacks()
    {
        // Weak references, because nothing in .NET may still refer to the callback once the native side lets it go.
        var target = ListenAndDispose();
        for (var i = 0; i < 10 && target.IsAlive; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        Assert.False(target.IsAlive);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WeakReference ListenAndDispose()
        {
            var state = new object();
            Host.Client.ListenToDocument("rooms/lobby", _ => GC.KeepAlive(state), static _ => { }).Dispose();
            return new WeakReference(state);
        }
    }

    // The code's name for a Firestore code .NET knows, else the number, as on iOS.
    public static TheoryData<string, long, FirestoreListenErrorCode, string> NativeErrors => new()
    {
        { FirestoreDomain, 7, FirestoreListenErrorCode.PermissionDenied, "PermissionDenied" },
        { FirestoreDomain, 99, (FirestoreListenErrorCode)99, "99" },
        { "NSURLErrorDomain", -1009, FirestoreListenErrorCode.Unknown, "-1009" },
        { "WideDomain", 5_000_000_000, FirestoreListenErrorCode.Unknown, "5000000000" },
    };

    [Theory]
    [MemberData(nameof(NativeErrors))]
    public void A_failed_listener_reports_the_native_error(string domain, long nativeCode,
        FirestoreListenErrorCode code, string codeName)
    {
        Exception? reported = null;
        Host.CaptureNextListener();
        using var listener = Host.Client.ListenToDocument("rooms/lobby", static _ => { }, error => reported = error);

        Host.FailCapturedListener(domain, nativeCode, "Refusé.");

        AssertNativeError(reported, domain, code, codeName);
    }

    // Nothing here runs the main loop, as in a console host that gives Firestore a queue of its own.
    [Fact]
    public void A_failure_from_before_listening_returned_arrives_on_the_callback_queue()
    {
        Exception? reported = null;
        Host.FailNextListenerEarly(FirestoreDomain, 7, "Refusé.");
        using var listener = Host.Client.ListenToDocument("rooms/lobby", static _ => { }, error => reported = error);
        var early = reported;

        Host.ResumeCallbacks();

        Assert.Null(early);
        AssertNativeError(reported, FirestoreDomain, FirestoreListenErrorCode.PermissionDenied, "PermissionDenied");
    }

    [Fact]
    public void Disposing_first_cancels_a_failure_from_before_listening_returned()
    {
        Exception? reported = null;
        Host.FailNextListenerEarly(FirestoreDomain, 7, "Refusé.");
        Host.Client.ListenToDocument("rooms/lobby", static _ => { }, error => reported = error).Dispose();

        Host.ResumeCallbacks();

        Assert.Null(reported);
    }

    [Theory]
    [MemberData(nameof(NativeErrors))]
    public async Task A_rejected_batch_reports_the_native_error(string domain, long nativeCode,
        FirestoreListenErrorCode code, string codeName)
    {
        var completed = Pending<Exception?>();
        Host.RejectNextBatch(domain, nativeCode, "Refusé.");
        Host.Client.Commit([Write("rejected/one", "open")], completed.SetResult);

        AssertNativeError(await completed.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken),
            domain, code, codeName);
    }

    private static void AssertNativeError(Exception? reported, string domain, FirestoreListenErrorCode code,
        string codeName)
    {
        var error = Assert.IsType<FirestoreListenException>(reported);
        Assert.Equal(code, error.Code);
        Assert.Equal("NSError", error.NativeExceptionTypeName);
        Assert.Equal(domain, error.NativeErrorDomain);
        Assert.Equal(codeName, error.NativeErrorCode);
        Assert.Equal("Refusé.", error.NativeErrorMessage);
        Assert.Null(error.InnerException);
    }

    // The native side would stop at the NUL and use the document, collection or host named before it.
    [Fact]
    public void Rejects_a_nul_character_before_calling_native_code()
    {
        AssertRejected("path", () => Host.Client.ListenToDocument("rooms/lobby\0x", static _ => { }, static _ => { }));
        AssertRejected("path", () => Host.Client.ListenToQuery("rooms\0x", new FirestoreQuery([]), static _ => { },
            static _ => { }));
        AssertRejected("writes", () => Host.Client.Commit([Write("rooms/lobby\0x", "open")], static _ => { }));
        AssertRejected("host", () => Host.Client.UseEmulator("127.0.0.1\0x", 8080));
        AssertRejected("hostLibrary", () => _ = new PeerlessFirestore(Host.Library + "\0x"));

        static void AssertRejected(string parameter, Action call) =>
            Assert.Equal(parameter, Assert.Throws<ArgumentException>(call).ParamName);
    }

    // Encoded as UTF-8, half of a surrogate pair becomes U+FFFD, which names another document or collection.
    [Fact]
    public void Rejects_an_unpaired_surrogate_before_calling_native_code()
    {
        AssertRejected("path", () => Host.Client.ListenToDocument("rooms/a\uD800", static _ => { }, static _ => { }));
        AssertRejected("path", () => Host.Client.ListenToQuery("rooms\uDC00", new FirestoreQuery([]), static _ => { },
            static _ => { }));
        AssertRejected("writes", () => Host.Client.Commit([Write("rooms/a\uD800", "open")], static _ => { }));

        static void AssertRejected(string parameter, Action call) =>
            Assert.Equal(parameter, Assert.Throws<ArgumentException>(call).ParamName);
    }

    // The case from the report: deleting "a" + U+D800 used to delete the document "a" + U+FFFD. In a collection of its
    // own, because the write stays in the Firestore the tests share and another test counts the open rooms.
    [Fact]
    public async Task A_delete_with_an_unpaired_surrogate_leaves_the_replacement_character_document()
    {
        const string path = "halves/a\uFFFD\uD83D\uDE00";
        Host.Client.Commit([Write(path, "open")], static _ => { });
        Assert.Throws<ArgumentException>(() => Host.Client.Commit(
            [new FirestoreWrite("halves/a\uD800\uD83D\uDE00", FirestoreWriteKind.Delete)], static _ => { }));

        var document = Pending<FirestoreDocumentSnapshot>();
        using var listener = Host.Client.ListenToDocument(path, snapshot => document.TrySetResult(snapshot),
            error => document.TrySetException(error));
        var room = (await document.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken)).Document;
        Assert.True(room.Exists);
        Assert.Equal(path, room.Path);
    }

    // French writes 1,75. The adapter must still read the "1.75" that .NET sends, as a write and as a filter.
    [Fact]
    public async Task Sends_a_fraction_under_a_decimal_comma_locale()
    {
        Assert.True(Host.SetNumericLocale("fr_FR.UTF-8"), "This Mac has no fr_FR.UTF-8 locale.");
        try
        {
            var price = KeyValuePair.Create("price", FirestoreValue.FromDouble(1.75));
            Host.Client.Commit([new FirestoreWrite("prices/tea", FirestoreWriteKind.Set, [price])], static _ => { });

            var query = Pending<FirestoreQuerySnapshot>();
            using var listener = Host.Client.ListenToQuery("prices", new FirestoreQuery([price]),
                snapshot => query.TrySetResult(snapshot), error => query.TrySetException(error));
            var prices = await query.Task.WaitAsync(Timeout, TestContext.Current.CancellationToken);
            Assert.Equal(1.75, Assert.Single(prices.Documents).Fields["price"].AsDouble());
        }
        finally
        {
            Host.SetNumericLocale("C");
        }
    }

    [Fact]
    public void Names_the_fix_for_a_host_image_built_from_another_version()
    {
        var error = Assert.Throws<InvalidOperationException>(() => new PeerlessFirestore(Host.OldLibrary));
        Assert.Contains("version 1 of the native Peerless adapter", error.Message);
        Assert.Contains($"Rebuild {Host.OldLibrary}", error.Message);
    }

    [Fact]
    public void A_snapshot_the_shim_refuses_is_released()
    {
        Exception? reported = null;
        Host.CaptureNextListener();
        using var listener = Host.Client.ListenToDocument("rooms/lobby", static _ => { }, error => reported = error);

        var released = Host.SendRefusedSnapshot();

        Assert.IsType<PeerlessFormatException>(reported);
        Assert.True(released);
    }

    // Refused calls do all their work before they return. Accepted ones also leave work on Firestore's queues, which
    // would blur the measurement.
    [Fact]
    public void Repeated_calls_dont_accumulate_native_memory()
    {
        var payload = new string('x', 200_000);
        var query = new FirestoreQuery([KeyValuePair.Create("state", FirestoreValue.FromString(payload))]);
        AssertDoesntAccumulate(() => Host.Client.ListenToQuery("rooms/lobby", query, static _ => { }, static _ => { }));
        // The second path names a collection, so Firestore raises after the first write has been converted.
        IReadOnlyList<FirestoreWrite> writes = [Write("rooms/lobby", payload), Write("rooms", payload)];
        AssertDoesntAccumulate(() => Host.Client.Commit(writes, static _ => { }));

        void AssertDoesntAccumulate(Action call)
        {
            const int calls = 50;
            long growth = 0;
            ExceptionDispatchInfo? failure = null;
            // A new thread has no autorelease pool, so what a call leaves autoreleased stays until the thread ends.
            var thread = new Thread(() =>
            {
                // An exception that leaves this thread would end the test process, not fail the test.
                try
                {
                    Assert.Throws<InvalidOperationException>(call);
                    var before = Host.NativeBytes();
                    for (var i = 0; i < calls; i++)
                        Assert.Throws<InvalidOperationException>(call);
                    growth = Host.NativeBytes() - before;
                }
                catch (Exception error)
                {
                    failure = ExceptionDispatchInfo.Capture(error);
                }
            });
            thread.Start();
            thread.Join();
            failure?.Throw();
            // Keeping one payload per call would take 10 MB.
            Assert.True(growth < calls * payload.Length / 4, $"The native heap grew by {growth:N0} bytes.");
        }
    }

    private static FirestoreWrite Write(string path, string state) => new(path, FirestoreWriteKind.Set,
        [KeyValuePair.Create("state", FirestoreValue.FromString(state))]);
}
