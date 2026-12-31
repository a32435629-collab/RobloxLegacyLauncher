using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class RobloxBuildFinder(IDeployHistoryService history) : IBuildFinder
{
    public async Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query)) return Array.Empty<RobloxBuild>();
        var builds = await history.GetBuildsAsync(cancellationToken: cancellationToken);
        return builds.Where(x => x.RawLine.Contains(query, StringComparison.OrdinalIgnoreCase)
            || x.Version.Contains(query, StringComparison.OrdinalIgnoreCase)
            || x.VersionGuid.Contains(query, StringComparison.OrdinalIgnoreCase)
            || x.GitHash.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    public async Task<RobloxBuild?> FindByVersionGuidAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        var found = (await SearchAsync(versionGuid, cancellationToken)).FirstOrDefault();
        if (found is null) throw new BuildNotFoundException($"Roblox build '{versionGuid}' was not found in deployment history.");
        return found;
    }
}