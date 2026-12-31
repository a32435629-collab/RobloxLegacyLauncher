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
    public void ParsesLegacyClientHistoryFrom2010()
    {
        const string history = "New Client version-29d1896c5e90402b at 1/8/2010 1:16:46 PM... Done!";
        var builds = new DeployHistoryParser().Parse(history);
        var build = Assert.Single(builds);
        Assert.Equal("WindowsPlayer", build.Channel);
        Assert.Equal("29d1896c5e90402b", build.VersionGuid);
        Assert.Equal("2010-01-08", build.Version);
        Assert.Equal(2010, build.Timestamp!.Value.Year);
    }

    [Fact]
    public void ParsesLegacyFileVersionWhenPresent()
    {
        const string history = "New Client version-ef4dd1b2d23141a4 at 1/6/2011 10:49:04 AM, file verion: 0, 30, 1, 10...Done!";
        var build = Assert.Single(new DeployHistoryParser().Parse(history));
        Assert.Equal("0.30.1.10", build.Version);
    }

    [Fact]
    public void IgnoresOtherChannelsAndMalformedLines()
    {
        const string history = "WindowsStudio 0.1.2.3 aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa\nWindowsPlayer invalid";
        Assert.Empty(new DeployHistoryParser().Parse(history));
    }
}