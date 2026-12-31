using RobloxLegacyLauncher.Core.Models;
namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IBuildFinder
{
    Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<RobloxBuild?> FindByVersionGuidAsync(string versionGuid, CancellationToken cancellationToken = default);
}