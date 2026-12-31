using System.Windows;
using System.Windows.Controls;

namespace RobloxLegacyLauncher.Controls;

public partial class NavigationMenu : UserControl
{
    public event Action<string>? NavigationRequested;

    public NavigationMenu() => InitializeComponent();

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string page)
            NavigationRequested?.Invoke(page);
    }
}