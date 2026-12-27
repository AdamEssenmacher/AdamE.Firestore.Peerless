using System.Runtime.InteropServices;
using AdamE.Firestore.Peerless.macOS;

namespace AdamE.Firestore.Peerless.Tests.macOS;

/// <summary>The test hooks in the native host image (tests/MacHost), and the client under test.</summary>
internal static unsafe class Host
{
    public static readonly string Library = Setting("PEERLESS_MAC_HOST");

    /// <summary>An image whose adapter reports an older version of the C API.</summary>
    public static readonly string OldLibrary = Setting("PEERLESS_OLD_MAC_HOST");

    private static readonly nint Image = NativeLibrary.Load(Library);

    public static readonly PeerlessFirestore Client = Configure();

    private static string Setting(string name) => Environment.GetEnvironmentVariable(name)
        ?? throw new InvalidOperationException($"{name} is not set. Run scripts/test-macos-managed.sh.");

    private static PeerlessFirestore Configure()
    {
        ((delegate* unmanaged<void>)Export("configure"))();
        return new PeerlessFirestore(Library);
    }

    private static nint Export(string name) => NativeLibrary.GetExport(Image, "mac_host_" + name);

    public static void CaptureNextListener() => ((delegate* unmanaged<void>)Export("capture_next_listener"))();

    public static void FailCapturedListener(string domain, long code, string message) =>
        SendError("fail_captured_listener", domain, code, message);

    /// <summary>The next listener fails before its native registration returns, and the callback queue then stands still
    /// until <see cref="ResumeCallbacks"/>.</summary>
    public static void FailNextListenerEarly(string domain, long code, string message) =>
        SendError("fail_next_listener_early", domain, code, message);

    /// <summary>Returns once everything already posted to the callback queue has run.</summary>
    public static void ResumeCallbacks() => ((delegate* unmanaged<void>)Export("resume_callbacks"))();

    public static void RejectNextBatch(string domain, long code, string message) =>
        SendError("reject_next_batch", domain, code, message);

    public static bool SendRefusedSnapshot() =>
        ((delegate* unmanaged<int>)Export("send_refused_snapshot"))() == 1;

    private static void SendError(string export, string domain, long code, string message)
    {
        nint domainBytes = Marshal.StringToCoTaskMemUTF8(domain);
        nint messageBytes = Marshal.StringToCoTaskMemUTF8(message);
        ((delegate* unmanaged<nint, long, nint, void>)Export(export))(domainBytes, code, messageBytes);
        Marshal.FreeCoTaskMem(domainBytes);
        Marshal.FreeCoTaskMem(messageBytes);
    }

    /// <summary>Sets the whole process's C locale for reading and writing numbers. False if the Mac doesn't have
    /// it.</summary>
    public static bool SetNumericLocale(string name) => setlocale(4 /* LC_NUMERIC */, name) != 0;

    [DllImport("libSystem.dylib", CharSet = CharSet.Ansi)]
    private static extern nint setlocale(int category, string locale);

    /// <summary>Bytes of native heap in use by the whole process.</summary>
    public static long NativeBytes()
    {
        malloc_zone_statistics(0, out var statistics);
        return (long)statistics.SizeInUse;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MallocStatistics
    {
        public uint BlocksInUse;
        public nuint SizeInUse;
        public nuint MaxSizeInUse;
        public nuint SizeAllocated;
    }

    [DllImport("libSystem.dylib")]
    private static extern void malloc_zone_statistics(nint zone, out MallocStatistics statistics);
}
