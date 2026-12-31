using System.Windows;
using System.Windows.Controls;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.ViewModels;

namespace RobloxLegacyLauncher.Views;

public partial class LibraryView : UserControl
{
    public LibraryView() => InitializeComponent();

    private async void Search_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is LibraryViewModel viewModel)
            await viewModel.SearchAsync();
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not LibraryViewModel viewModel || BuildsList.SelectedItem is not RobloxBuild build)
            return;

        await viewModel.SaveAsync(build);
        viewModel.Status = $"Saved {build.DisplayName}.";
    }
}