using System.Diagnostics;
using System.Threading.Channels;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>A persistent listener and a page-scoped one. The host alone advances the document version.</summary>
internal sealed class ListenerLifecycle(
    Func<Action<long>, Action<Exception>, IDisposable> listen,
    Action<string> record,
    Func<Task> settle)
{
    private static ListenerLifecycle? current;
    private readonly Channel<(int Id, long Version)> frames = Channel.CreateUnbounded<(int, long)>();
    private readonly Channel<bool> transitions = Channel.CreateUnbounded<bool>();
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(90);
    private readonly List<WeakReference> targets = [];
    private int disposals;
    private int round;
    private int disposedThrough;
    private int stopped;
    private int background;
    private Exception? failure;

    // The OS can suspend us as soon as its background hook returns. Flush the marker synchronously.
    public static void SetBackground(bool value)
    {
        ListenerLifecycle? run = Volatile.Read(ref current);
        if (run == null || Interlocked.Exchange(ref run.background, value ? 1 : 0) == (value ? 1 : 0))
            return;
        run.Record($"transition {run.round} {(value ? "background" : "foreground")}");
        run.transitions.Writer.TryWrite(value);
    }

    private void Record(string message) => record(message);

    private void Fail(Exception error)
    {
        Interlocked.CompareExchange(ref failure, error, null);
        frames.Writer.TryComplete(error);
        transitions.Writer.TryComplete(error);
    }

    private IDisposable Attach(int id)
    {
        long last = -1;
        void Frame(long version)
        {
            if (Volatile.Read(ref stopped) != 0 || (id > 0 && id <= Volatile.Read(ref disposedThrough)))
            {
                Fail(new InvalidOperationException($"Delivery to disposed listener {id}."));
                return;
            }
            if (version >= 0 && version <= last)
            {
                Fail(new InvalidOperationException($"Duplicate or regressed version {version} on listener {id}."));
                return;
            }
            last = version;
            frames.Writer.TryWrite((id, version));
        }
        Action<long> callback = Frame;
        IDisposable registration = listen(callback, Fail);
        targets.Add(new WeakReference(callback));
        record($"attached id={id}");
        return registration;
    }

    // Clear the async state machine's own reference before settling. A disposed handle can
    // still hold the callback even after the native SDK has released its registration.
    private void Stop(ref IDisposable? handle)
    {
        IDisposable? registration = handle;
        handle = null;
        if (registration == null)
            return;
        registration.Dispose();
        disposals++;
    }

    private async Task Expect(int page, long target)
    {
        using var timeout = new CancellationTokenSource(Deadline);
        bool persistent = false, visible = false;
        while (!persistent || !visible)
        {
            var frame = await frames.Reader.ReadAsync(timeout.Token).ConfigureAwait(false);
            record($"frame id={frame.Id} version={frame.Version} ticks={Stopwatch.GetTimestamp()}");
            if (frame.Id != 0 && frame.Id != page)
                throw new InvalidOperationException($"Unexpected page generation {frame.Id} while showing {page}.");
            // A reattached page can first receive the old cached value.
            if (frame.Version < target)
                continue;
            if (frame.Version != target)
                throw new InvalidOperationException($"Expected version {target}, received {frame.Version}.");
            if (frame.Id == 0) persistent = true;
            else visible = true;
        }
        record($"converged {target}");
    }

    public async Task Run()
    {
        IDisposable? persistent = Attach(0);
        IDisposable? page = null;
        Volatile.Write(ref current, this);
        try
        {
            page = Attach(1);
            await Expect(1, 1).ConfigureAwait(false);
            for (round = 1; round <= 3; round++)
            {
                Stop(ref page);
                Volatile.Write(ref disposedThrough, round);
                record($"away {round}");
                if (!await transitions.Reader.ReadAsync().AsTask().WaitAsync(Deadline).ConfigureAwait(false) ||
                    await transitions.Reader.ReadAsync().AsTask().WaitAsync(Deadline).ConfigureAwait(false))
                    throw new InvalidOperationException("Expected background followed by foreground.");
                page = Attach(round + 1);
                await Expect(round + 1, 2 * round).ConfigureAwait(false);
                await Expect(round + 1, 2 * round + 1).ConfigureAwait(false);
            }
        }
        finally
        {
            Volatile.Write(ref current, null);
            try
            {
                Stop(ref page);
            }
            finally { Stop(ref persistent); }
            Volatile.Write(ref stopped, 1);
        }
        await settle().WaitAsync(Deadline).ConfigureAwait(false);
        if (failure != null)
            throw new InvalidOperationException("Lifecycle listener failed.", failure);
        int alive = targets.Count(target => target.IsAlive);
        record($"settled liveCallbackTargets={alive}");
        if (alive != 0)
            throw new InvalidOperationException($"{alive} lifecycle callback targets remain rooted after settling.");
        if (targets.Count != 5 || disposals != targets.Count)
            throw new InvalidOperationException("Unbalanced lifecycle listeners.");
        record($"passed rounds=3 version=7 registrations={targets.Count} disposed={disposals}");
    }
}
