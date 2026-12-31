using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class DeployHistoryParserTests
{
    [Fact]
    public void ParsesWindowsPlayerDeployment()
    {
        const string history = "WindowsPlayer 0.611.0.6110429 f4ef37727acd4f8a 2a9308e57b5d03a1bb6e00dffd2bac966cea0273";
        var builds = new DeployHistoryParser().Parse(history);
        Assert.Single(builds);
        Assert.Equal("0.611.0.6110429", builds[0].Version);
        Assert.Equal("f4ef37727acd4f8a", builds[0].VersionGuid);
        Assert.Equal("2a9308e57b5d03a1bb6e00dffd2bac966cea0273", builds[0].GitHash);
    }

    [Fact]
    public void IgnoresOtherChannelsAndMalformedLines()
    {
        const string history = "WindowsStudio 0.1.2.3 aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\nWindowsPlayer invalid";
        Assert.Empty(new DeployHistoryParser().Parse(history));
    }
}