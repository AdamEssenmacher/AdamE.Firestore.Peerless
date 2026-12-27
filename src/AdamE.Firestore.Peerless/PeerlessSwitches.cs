namespace AdamE.Firestore.Peerless;

/// <summary>The library's <see cref="AppContext"/> switches. They are settings of the app, not public API.</summary>
internal static class PeerlessSwitches
{
    /// <summary>
    /// When the app sets this switch to true, every query listener registered afterwards uses full frames (wire format
    /// 1.0) and none uses changes-only frames.
    /// </summary>
    public const string FullQueryFramesName = "AdamE.Firestore.Peerless.FullQueryFrames";

    /// <summary>
    /// Whether <see cref="FullQueryFramesName"/> is set to true right now. Read from the <see cref="AppContext"/> each
    /// time and never cached, so an app can set the switch after the library has loaded, and a test can set it and
    /// clear it; each public query listener asks once, when it is registered.
    /// </summary>
    public static bool FullQueryFrames => AppContext.TryGetSwitch(FullQueryFramesName, out bool enabled) && enabled;
}
