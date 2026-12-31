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

    private sealed class FakeArchive : ILegacyArchiveService
    {
        public Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<RobloxBuild>>([
                new RobloxBuild
                {
                    Version = "October 13 (0.23.6.13)",
                    VersionGuid = "3caf788cd4d847d1",
                    ArchiveUri = new Uri("https://archive.roblonium.com/Client/Windows/RobloxApp/2010/10.2010/October%2013%20(0.23.6.13)/version-3caf788cd4d847d1/"),
                    RawLine = "RoBlonium historical archive"
                }]);
        public Task DownloadBuildAsync(RobloxBuild build, string destinationDirectory, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private static RobloxBuildFinder CreateFinder() => new(new FakeHistory(), new FakeArchive());

    [Fact]
    public async Task FindsByGuid() =>
        Assert.Single(await CreateFinder().SearchAsync("f4ef37727acd4f8a"));

    [Fact]
    public async Task FindsByVersionPrefixedGuid() =>
        Assert.Single(await CreateFinder().SearchAsync("version-f4ef37727acd4f8a"));

    [Fact]
    public async Task EmptyQueryReturnsHistoryAndArchiveBuilds()
    {
        var results = await CreateFinder().SearchAsync("");
        Assert.Equal(2, results.Count);
        Assert.Contains(results, build => build.ArchiveUri is not null);
    }

    [Fact]
    public async Task FindsHistoricalArchiveBuildById()
    {
        var result = await CreateFinder().SearchAsync("3caf788cd4d847d1");
        Assert.Single(result);
        Assert.NotNull(result[0].ArchiveUri);
    }
}
