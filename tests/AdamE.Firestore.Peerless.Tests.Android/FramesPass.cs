using AdamE.Firestore.Peerless.Android;

namespace AdamE.Firestore.Peerless.Tests.Android;

/// <summary>
/// What a launch makes of the public query overloads: the <c>frames</c> extra, which has one value for each pass of
/// scripts/test-compatibility.py.
/// </summary>
internal enum FramesPass
{
    /// <summary><c>default</c>: nothing is set, so every listener is what an app gets (changes-only frames).</summary>
    Default,

    /// <summary>
    /// <c>full</c>: the <c>AdamE.Firestore.Peerless.FullQueryFrames</c> switch is set, as an app sets it, so every
    /// query listener gets full frames.
    /// </summary>
    Full,

    /// <summary>
    /// <c>changes-always</c>: the test override asks for <see cref="QueryFrames.ChangesAlways"/>, a changes-only
    /// frame wherever the shim would consider one, with no back-off.
    /// </summary>
    ChangesAlways,
}

internal static class FramesPasses
{
    // Written out, not PeerlessSwitches.FullQueryFramesName: the name is what apps are told to set, so the full pass
    // fails if the library stops reading it.
    public const string FullQueryFramesSwitch = "AdamE.Firestore.Peerless.FullQueryFrames";

    /// <summary>The pass an extra's value names, or null for a value that names none.</summary>
    public static FramesPass? Parse(string name) => name switch
    {
        "default" => FramesPass.Default,
        "full" => FramesPass.Full,
        "changes-always" => FramesPass.ChangesAlways,
        _ => null,
    };

    public static string Name(this FramesPass pass) => pass switch
    {
        FramesPass.Default => "default",
        FramesPass.Full => "full",
        _ => "changes-always",
    };

    /// <summary>What the public query overloads must ask the shim for in this pass.</summary>
    public static QueryFrames Frames(this FramesPass pass) => pass switch
    {
        FramesPass.Default => QueryFrames.Changes,
        FramesPass.Full => QueryFrames.Full,
        _ => QueryFrames.ChangesAlways,
    };

    /// <summary>
    /// Sets what the pass needs, before any test listens: the public query overloads read both the switch and the
    /// override each time they register a listener.
    /// </summary>
    public static void Apply(this FramesPass pass)
    {
        if (pass == FramesPass.Full)
            AppContext.SetSwitch(FullQueryFramesSwitch, true);
        else if (pass == FramesPass.ChangesAlways)
            PeerlessListener.QueryFramesOverride = QueryFrames.ChangesAlways;
    }
}
