using System.Windows.Controls;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.ViewModels;

namespace RobloxLegacyLauncher.Views;

public partial class BuildDetailsView : UserControl
{
    public BuildDetailsView() => InitializeComponent();

    public Task LoadAsync(RobloxBuild build, CancellationToken cancellationToken = default)
    {
        if (DataContext is BuildDetailsViewModel viewModel)
            return viewModel.LoadAsync(build, cancellationToken);
        throw new InvalidOperationException("BuildDetailsView requires a BuildDetailsViewModel as its DataContext.");
    }
}