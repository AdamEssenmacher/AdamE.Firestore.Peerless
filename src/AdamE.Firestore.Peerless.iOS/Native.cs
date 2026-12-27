using System.Runtime.InteropServices;

namespace AdamE.Firestore.Peerless.iOS;

/// <summary>
/// The measurement the shim delivers with a timed frame (ios/PeerlessShim/include/PeerlessShim.h). The callback receives
/// it as a <c>const</c> pointer into the shim's stack, valid only during the call: copy it, never write through it.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
internal struct FrameTiming
{
    public ulong StartNanos;
    public ulong StartCpuNanos;
    public ulong EncodeNanos;
    public ulong EncodeCpuNanos;
    public ulong DataNanos;
}

/// <summary>
/// The shim's C API, statically linked into the app (hence <c>__Internal</c>). Every signature is blittable and the
/// callbacks are unmanaged function pointers, so NativeAOT calls them directly: no marshalling stubs, no registrar.
/// </summary>
internal static unsafe class Native
{
    private const string Library = "__Internal";

    /// <summary>
    /// The shim C API version these declarations match: <c>ADAME_PEERLESS_ABI_VERSION</c> in PeerlessShim.h. Bump both
    /// together with any change to a declaration or its contract (signatures, <see cref="FrameTiming"/>'s layout, the
    /// meaning of codes, pointers and returned version strings, ownership, when callbacks run).
    /// </summary>
    public const int AbiVersion = 5;

    /// <summary>The shim's error code for a snapshot it could not encode.</summary>
    public const int EncodeFailed = -1;

    // What a query listener sends: the values of ListenQueryFrames's frames argument, which are PeerlessShim.h's
    // ADAME_PEERLESS_FRAMES_FULL, ADAME_PEERLESS_FRAMES_CHANGES and ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS (and the
    // Android shim's numbers).

    /// <summary><c>ADAME_PEERLESS_FRAMES_FULL</c>: version 1.0 frames, as <see cref="ListenQuery"/> sends.</summary>
    public const int FramesFull = 0;

    /// <summary><c>ADAME_PEERLESS_FRAMES_CHANGES</c>: version 1.1, changes-only frames with the back-off.</summary>
    public const int FramesChanges = 1;

    /// <summary>
    /// <c>ADAME_PEERLESS_FRAMES_CHANGES_ALWAYS</c>: version 1.1, as <see cref="FramesChanges"/> but never backing off;
    /// snapshots the sizes alone send in full still are (tests).
    /// </summary>
    public const int FramesChangesAlways = 2;

    [DllImport(Library, EntryPoint = "adame_peerless_listen_query")]
    public static extern nint ListenQuery(
        nint query,
        nint context,
        delegate* unmanaged<nint, byte*, nuint, FrameTiming*, void> onFrame,
        delegate* unmanaged<nint, int, byte*, nint, void> onError,
        int timed,
        int includeMetadataChanges,
        byte* error,
        nuint errorCapacity,
        nint* exception);

    /// <summary>
    /// <see cref="ListenQuery"/> with <c>frames</c> choosing what the listener sends (see docs/wire-format.md,
    /// version 1.1). In a changes mode the listener is registered with metadata changes whatever
    /// <c>includeMetadataChanges</c> says; that argument is what the app asked for and decides which snapshots the
    /// app is shown. An unknown <c>frames</c> registers nothing: 0, with the reason in <c>error</c>.
    /// </summary>
    [DllImport(Library, EntryPoint = "adame_peerless_listen_query_frames")]
    public static extern nint ListenQueryFrames(
        nint query,
        nint context,
        delegate* unmanaged<nint, byte*, nuint, FrameTiming*, void> onFrame,
        delegate* unmanaged<nint, int, byte*, nint, void> onError,
        int timed,
        int includeMetadataChanges,
        int frames,
        byte* error,
        nuint errorCapacity,
        nint* exception);

    [DllImport(Library, EntryPoint = "adame_peerless_listen_document")]
    public static extern nint ListenDocument(
        nint document,
        nint context,
        delegate* unmanaged<nint, byte*, nuint, FrameTiming*, void> onFrame,
        delegate* unmanaged<nint, int, byte*, nint, void> onError,
        int timed,
        int includeMetadataChanges,
        byte* error,
        nuint errorCapacity,
        nint* exception);

    [DllImport(Library, EntryPoint = "adame_peerless_listener_remove")]
    public static extern void Remove(nint listener, delegate* unmanaged<nint, void> release);

    [DllImport(Library, EntryPoint = "adame_peerless_abi_version")]
    public static extern int ShimAbiVersion();

    [DllImport(Library, EntryPoint = "adame_peerless_compiled_firebase_version")]
    public static extern byte* CompiledFirebaseVersion();

    [DllImport(Library, EntryPoint = "adame_peerless_runtime_firestore_version")]
    public static extern byte* RuntimeFirestoreVersion();

    [DllImport(Library, EntryPoint = "adame_peerless_now_nanos")]
    public static extern ulong NowNanos();

    [DllImport(Library, EntryPoint = "adame_peerless_thread_cpu_nanos")]
    public static extern ulong ThreadCpuNanos();
}
