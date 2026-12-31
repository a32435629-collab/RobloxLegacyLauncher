using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Interfaces;

public interface ILegacyArchiveService
{
    Task<IReadOnlyList<RobloxBuild>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task DownloadBuildAsync(RobloxBuild build, string destinationDirectory, CancellationToken cancellationToken = default);
}