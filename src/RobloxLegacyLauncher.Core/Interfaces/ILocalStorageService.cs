using RobloxLegacyLauncher.Core.Models;
namespace RobloxLegacyLauncher.Core.Interfaces;

public interface ILocalStorageService
{
    Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(CancellationToken cancellationToken = default);
    Task SaveBuildAsync(RobloxBuild build, CancellationToken cancellationToken = default);
    Task RemoveBuildAsync(string versionGuid, CancellationToken cancellationToken = default);
    Task<LauncherSettings> LoadSettingsAsync(CancellationToken cancellationToken = default);
    Task SaveSettingsAsync(LauncherSettings settings, CancellationToken cancellationToken = default);
}