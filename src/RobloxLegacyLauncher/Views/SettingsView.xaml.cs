using System.Windows;
using System.Windows.Controls;
using RobloxLegacyLauncher.ViewModels;

namespace RobloxLegacyLauncher.Views;

public partial class SettingsView : UserControl
{
    public SettingsView() => InitializeComponent();

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel viewModel)
            await viewModel.SaveAsync();
    }
}