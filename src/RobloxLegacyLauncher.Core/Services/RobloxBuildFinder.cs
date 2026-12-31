using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class RobloxBuildFinder(IDeployHistoryService history) : IBuildFinder
{
    public async Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var builds = await history.GetBuildsAsync(cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(query)) return builds;

        var term = query.Trim();
        if (term.StartsWith("version-", StringComparison.OrdinalIgnoreCase))
            term = term["version-".Length..];

        return builds.Where(build =>
                build.RawLine.Contains(query, StringComparison.OrdinalIgnoreCase)
                || build.Version.Contains(query, StringComparison.OrdinalIgnoreCase)
                || build.VersionGuid.Contains(term, StringComparison.OrdinalIgnoreCase)
                || build.GitHash.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    public async Task<RobloxBuild?> FindByVersionGuidAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        var found = (await SearchAsync(versionGuid, cancellationToken)).FirstOrDefault();
        if (found is null) throw new BuildNotFoundException($"Roblox build '{versionGuid}' was not found in the available Windows Player deployment histories.");
        return found;
    }
}