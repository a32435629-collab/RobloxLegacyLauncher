using RobloxLegacyLauncher.Core.Models;
namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IDownloadService
{
    Task<string> DownloadAsync(BuildPackage package, string destinationDirectory, IProgress<DownloadProgressInfo>? progress = null, CancellationToken cancellationToken = default);
}