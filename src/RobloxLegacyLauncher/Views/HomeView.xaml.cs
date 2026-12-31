using System.Windows;
using System.Windows.Controls;
using RobloxLegacyLauncher.ViewModels;

namespace RobloxLegacyLauncher.Views;

public partial class HomeView : UserControl
{
    public HomeView() => InitializeComponent();

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is HomeViewModel viewModel)
            await viewModel.RefreshAsync();
    }
}