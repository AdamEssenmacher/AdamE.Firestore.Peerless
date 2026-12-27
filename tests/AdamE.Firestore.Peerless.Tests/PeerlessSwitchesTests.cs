using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

/// <summary>
/// The AppContext switch an app sets to have query listeners use full frames only. The platform libraries read it,
/// through <see cref="PeerlessSwitches"/>, each time a public query listener is registered.
/// </summary>
public sealed class PeerlessSwitchesTests
{
    // One test, since the switch belongs to the whole process: nothing else in this assembly reads or sets it.
    [Fact]
    public void The_full_query_frames_switch_is_off_unless_set_to_true_and_is_read_each_time()
    {
        const string name = "AdamE.Firestore.Peerless.FullQueryFrames";
        Assert.Equal(name, PeerlessSwitches.FullQueryFramesName);
        Assert.False(PeerlessSwitches.FullQueryFrames);

        try
        {
            // What a RuntimeHostConfigurationOption in the app's project file becomes: a string property.
            AppContext.SetData(name, "true");
            Assert.True(PeerlessSwitches.FullQueryFrames);
            AppContext.SetData(name, "false");
            Assert.False(PeerlessSwitches.FullQueryFrames);
            AppContext.SetData(name, "yes");
            Assert.False(PeerlessSwitches.FullQueryFrames);
            AppContext.SetData(name, null);
            Assert.False(PeerlessSwitches.FullQueryFrames);

            // What an app sets in code, at any time: nothing is remembered from the reads before.
            AppContext.SetSwitch(name, true);
            Assert.True(PeerlessSwitches.FullQueryFrames);
            AppContext.SetSwitch(name, false);
            Assert.False(PeerlessSwitches.FullQueryFrames);
            AppContext.SetSwitch(name, true);
            Assert.True(PeerlessSwitches.FullQueryFrames);
        }
        finally
        {
            AppContext.SetData(name, null);
            AppContext.SetSwitch(name, false);
        }
    }
}
