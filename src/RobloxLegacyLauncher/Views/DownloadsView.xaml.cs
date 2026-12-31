using System.Windows.Controls;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.ViewModels;

namespace RobloxLegacyLauncher.Views;

public partial class DownloadsView : UserControl
{
    public DownloadsView() => InitializeComponent();

    public Task DownloadAsync(BuildPackage package, string destination, CancellationToken cancellationToken = default)
    {
        if (DataContext is DownloadsViewModel viewModel)
            return viewModel.DownloadAsync(package, destination, cancellationToken);
        throw new InvalidOperationException("DownloadsView requires a DownloadsViewModel as its DataContext.");
    }
}