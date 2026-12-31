using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class RobloxBuildFinder(IDeployHistoryService history, ILegacyArchiveService archive) : IBuildFinder
{
    public async Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var archiveTask = archive.SearchAsync(query, cancellationToken);
        IReadOnlyList<RobloxBuild> historyBuilds = [];
        IReadOnlyList<RobloxBuild> archiveBuilds = [];
        Exception? historyFailure = null;
        Exception? archiveFailure = null;

        try { historyBuilds = await history.GetBuildsAsync(cancellationToken: cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { historyFailure = ex; }

        try { archiveBuilds = await archiveTask; }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { archiveFailure = ex; }

        if (historyFailure is not null && archiveFailure is not null)
            throw new HttpRequestException(
                "Roblox deployment history and the historical archive are both unavailable.",
                new AggregateException(historyFailure, archiveFailure));

        var combined = historyBuilds.Concat(archiveBuilds)
            .GroupBy(build => build.VersionGuid, StringComparer.OrdinalIgnoreCase)
            // Keep the archive URL when the same deployment is also present in history:
            // old CDN manifests may have been removed while the archived tree remains.
            .Select(group => group.OrderByDescending(build => build.ArchiveUri is not null).First())
            .ToArray();

        if (string.IsNullOrWhiteSpace(query)) return combined;
        var term = query.Trim();
        if (term.StartsWith("version-", StringComparison.OrdinalIgnoreCase))
            term = term["version-".Length..];

        return combined.Where(build =>
            build.RawLine.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            build.Version.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            build.VersionGuid.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            build.GitHash.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    public async Task<RobloxBuild?> FindByVersionGuidAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        var found = (await SearchAsync(versionGuid, cancellationToken)).FirstOrDefault();
        if (found is null)
            throw new BuildNotFoundException($"Roblox build '{versionGuid}' was not found in the available Windows Player histories or historical archives.");
        return found;
    }
}