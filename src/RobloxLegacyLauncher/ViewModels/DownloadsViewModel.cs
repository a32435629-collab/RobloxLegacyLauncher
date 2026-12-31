using System.Collections.ObjectModel;
using System.IO;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.ViewModels;

public sealed class DownloadsViewModel(IDownloadService downloader) : ObservableObject
{
    private string _status = "No downloads started.";
    public ObservableCollection<string> CompletedFiles { get; } = [];
    public string Status { get => _status; private set => Set(ref _status, value); }
    public async Task DownloadAsync(BuildPackage package, string destination, CancellationToken cancellationToken = default)
    {
        try
        {
            Status = $"Downloading {package.Name}…";
            var progress = new Progress<DownloadProgressInfo>(p => Status = p.Percentage is { } percent
                ? $"{p.FileName}: {percent:0.0}% ({p.BytesReceived:N0} bytes)"
                : $"{p.FileName}: {p.BytesReceived:N0} bytes");
            var file = await downloader.DownloadAsync(package, destination, progress, cancellationToken);
            CompletedFiles.Add(file); Status = $"Completed: {Path.GetFileName(file)}";
        }
        catch (Exception ex) { Status = $"Download failed: {ex.Message}"; }
    }
}