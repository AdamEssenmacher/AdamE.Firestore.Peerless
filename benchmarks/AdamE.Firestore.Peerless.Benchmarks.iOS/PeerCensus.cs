using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdamE.Firestore.Peerless.Benchmarks;

/// <summary>
/// Counts <see cref="NSObject"/> peers by reading the runtime's own peer table: <c>ObjCRuntime.Runtime.object_map</c>,
/// the private <c>Dictionary&lt;IntPtr, GCHandle&gt;</c> every peer is registered in when it is created
/// (<c>Runtime.RegisterNSObject</c>) and removed from when it is disposed, finalized or its native object dies.
/// </summary>
/// <remarks>
/// Read through <see cref="UnsafeAccessorAttribute"/>, which NativeAOT compiles to a direct field access (no
/// reflection). It is private API of the Microsoft.iOS version this was built with (27.2.11039); if the field were
/// renamed the accessor would throw <see cref="MissingFieldException"/> on first use rather than miscount.
/// Two counts: <see cref="Count"/> is the table's entries. A collected peer's entry is removed only when
/// NSObject_Disposer drains on the main queue (or at once on explicit Dispose), so on the main queue the count is the
/// native retains held, not live managed peers, and its delta over a callback misses peers disposed within it.
/// <see cref="Created"/> is the table's private <c>_version</c>, which .NET's <c>Dictionary</c> increments when it
/// inserts a key that is absent, and not on removal or on overwriting an existing key. Its delta is every peer created,
/// whatever was collected meanwhile, because <c>RegisterNSObject</c> removes any entry already held for the pointer
/// (such as a collected peer's, not yet drained) before inserting the new peer's, so a re-registered pointer is a
/// fresh insert too (issue #29; <see cref="CalibrateReregistration"/> checks it at run time). One corner is missed in
/// 27.1: deferred registration of a managed-allocated user subclass (<c>onlyIfNeeded</c>) skips a pointer that still
/// has a stale entry, leaving that peer out of the table altogether. It needs a new native object at a dead one's
/// address before the dead one's entry is drained, and the benchmark creates no such subclasses on its measured paths;
/// dotnet/macios#26478 fixed it upstream. The <c>Handle</c> setter re-registering a peer counts it again.
/// </remarks>
internal static class PeerCensus
{
    private const string RuntimeType = "ObjCRuntime.Runtime, Microsoft.iOS";

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "object_map")]
    private static extern ref Dictionary<nint, GCHandle> ObjectMap([UnsafeAccessorType(RuntimeType)] object? runtime);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_version")]
    private static extern ref int Version(Dictionary<nint, GCHandle> dictionary);

    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "lock_obj")]
    private static extern ref object LockObject([UnsafeAccessorType(RuntimeType)] object? runtime);

    /// <summary>Live entries in the peer table.</summary>
    public static int Count
    {
        get
        {
            lock (LockObject(null))
                return ObjectMap(null).Count;
        }
    }

    /// <summary>Peers registered since the runtime started (wraps after 2³¹, far beyond any run).</summary>
    public static int Created
    {
        get
        {
            lock (LockObject(null))
                return Version(ObjectMap(null));
        }
    }

    /// <summary>
    /// Walks the table: how many entries there are, how many still have a managed peer behind them, and the most common
    /// peer types (for example "4000 NSString").
    /// </summary>
    public static (int Entries, int Alive, string LargestKinds) Take(int kinds = 6)
    {
        var byType = new Dictionary<string, int>(StringComparer.Ordinal);
        int entries;
        int alive = 0;
        lock (LockObject(null))
        {
            Dictionary<nint, GCHandle> map = ObjectMap(null);
            entries = map.Count;
            foreach (GCHandle handle in map.Values)
            {
                if (handle.Target is not { } peer)
                    continue;
                alive++;
                string name = peer.GetType().Name;
                byType[name] = byType.GetValueOrDefault(name) + 1;
            }
        }

        string largest = string.Join("; ", byType
            .OrderByDescending(static pair => pair.Value)
            .Take(kinds)
            .Select(static pair => $"{pair.Value} {pair.Key}"));
        return (entries, alive, largest);
    }

    /// <summary>
    /// Checks the counter against peers whose number is known: creates 100 <see cref="NSObject"/>s, then disposes them.
    /// Returns the live-count deltas (should be +100, then −100) and the created-count deltas (+100, then +0).
    /// </summary>
    public static (int Live, int LiveAfterDispose, int Created, int CreatedAfterDispose) Calibrate()
    {
        int live = Count;
        int created = Created;
        var peers = new NSObject[100];
        for (int index = 0; index < peers.Length; index++)
            peers[index] = new NSObject();
        int liveDelta = Count - live;
        int createdDelta = Created - created;
        foreach (NSObject peer in peers)
            peer.Dispose();
        return (liveDelta, Count - live - liveDelta, createdDelta, Created - created - createdDelta);
    }

    /// <summary>
    /// Checks that re-registering a pointer whose entry is stale counts a new peer (issue #29): keeps a native object
    /// alive with an extra retain, lets its managed peer be collected, then wraps the pointer again. Run on the main
    /// queue, where NSObject_Disposer drains, so the stale entry is still in the table when the pointer comes back.
    /// Returns the created-count and live-count deltas of the re-wrap (should be +1 and +0), or null if the peer wasn't
    /// collected, in which case nothing was checked.
    /// </summary>
    public static (int Created, int Live)? CalibrateReregistration()
    {
        (nint handle, WeakReference peer) = RetainedPeer();
        for (int attempt = 0; attempt < 3 && peer.IsAlive; attempt++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        if (peer.IsAlive)
        {
            ObjCRuntime.Runtime.GetNSObject(handle)?.DangerousRelease(); // the live peer; undo the extra retain
            return null;
        }

        int live = Count;
        int created = Created;
        NSObject again = ObjCRuntime.Runtime.GetNSObject(handle)
            ?? throw new InvalidOperationException("The retained native object has no peer.");
        (int Created, int Live) deltas = (Created - created, Count - live);
        again.DangerousRelease(); // the extra retain RetainedPeer took
        again.Dispose();
        return deltas;
    }

    // Its own frame, so no local keeps the peer reachable while the caller collects.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (nint Handle, WeakReference Peer) RetainedPeer()
    {
        var peer = new NSObject();
        peer.DangerousRetain();
        return (peer.Handle, new WeakReference(peer));
    }
}
