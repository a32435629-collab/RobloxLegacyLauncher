using RobloxLegacyLauncher.Core.Models;
namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IDeployHistoryService
{
    Task<string> GetHistoryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(string channel = "WindowsPlayer", CancellationToken cancellationToken = default);
}