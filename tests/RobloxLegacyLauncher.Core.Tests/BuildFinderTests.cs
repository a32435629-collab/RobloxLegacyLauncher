using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Services;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class BuildFinderTests
{
    private sealed class FakeHistory : IDeployHistoryService
    {
        public Task<string> GetHistoryAsync(CancellationToken cancellationToken = default) => Task.FromResult("");
        public Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(string channel = "WindowsPlayer", CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<RobloxBuild>>([new RobloxBuild { Version = "0.611.0.6110429", VersionGuid = "f4ef37727acd4f8a", GitHash = "2a9308e57b5d03a1bb6e00dffd2bac966cea0273", RawLine = "WindowsPlayer 0.611.0.6110429 f4ef37727acd4f8a" }]);
    }
    [Fact]
    public async Task FindsByGuid() => Assert.Single(await new RobloxBuildFinder(new FakeHistory()).SearchAsync("f4ef37727acd4f8a"));

    [Fact]
    public async Task FindsByVersionPrefixedGuid() =>
        Assert.Single(await new RobloxBuildFinder(new FakeHistory()).SearchAsync("version-f4ef37727acd4f8a"));

    [Fact]
    public async Task EmptyQueryReturnsAllAvailableBuilds() =>
        Assert.Single(await new RobloxBuildFinder(new FakeHistory()).SearchAsync(""));
}