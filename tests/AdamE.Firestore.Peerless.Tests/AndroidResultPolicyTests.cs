using AdamE.Firestore.Peerless.Benchmarks;
using Xunit;

namespace AdamE.Firestore.Peerless.Tests;

public sealed class AndroidResultPolicyTests
{
    [Theory]
    [InlineData("stressCycles")]
    [InlineData("lifecycle")]
    [InlineData("workload")]
    [InlineData("memoryStudy")]
    public void File_polled_launches_require_external_storage_even_before_parsing(string extra)
    {
        var policy = AndroidResultPolicy.From(key => key == extra);
        Assert.True(policy.FilePolling);
        Assert.Equal("external", policy.ResultsDirectory("external", () => "private"));
        Assert.Throws<InvalidOperationException>(() => policy.ResultsDirectory(null, () => "private"));
    }

    [Fact]
    public void Baseline_still_reports_via_logcat_when_only_private_storage_is_available()
    {
        var policy = AndroidResultPolicy.From(key => key == "mode");
        Assert.False(policy.FilePolling);
        Assert.Equal("private", policy.ResultsDirectory(null, () => "private"));
    }
}
