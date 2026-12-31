using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Infrastructure.DependencyInjection;

namespace RobloxLegacyLauncher;

public partial class MainWindow : Window
{
    private readonly string _dataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");
    private readonly LauncherServices _services;
    private IReadOnlyList<RobloxBuild> _lastResults = Array.Empty<RobloxBuild>();

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_dataRoot);
        StoragePath.Text = _dataRoot;
        _services = ServiceRegistration.Create(dataDirectory: _dataRoot);
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }
    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
    private void OpenLibrary_Click(object sender, RoutedEventArgs e) => ShowPage("Library");

    private void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button) ShowPage(button.Tag?.ToString() ?? "Overview");
    }

    private void ShowPage(string page)
    {
        OverviewPage.Visibility = page == "Overview" ? Visibility.Visible : Visibility.Collapsed;
        LibraryPage.Visibility = page == "Library" ? Visibility.Visible : Visibility.Collapsed;
        DownloadsPage.Visibility = page == "Downloads" ? Visibility.Visible : Visibility.Collapsed;
        SettingsPage.Visibility = page == "Settings" ? Visibility.Visible : Visibility.Collapsed;
        PageEyebrow.Text = page.ToUpperInvariant();
        PageTitle.Text = page switch { "Overview" => "Welcome back.", "Library" => "Build library.", "Downloads" => "Downloads.", "Settings" => "Preferences.", _ => page };
        PageSubtitle.Text = page switch { "Overview" => "Manage classic Roblox clients in one place.", "Library" => "Discover historical Windows Player releases.", "Downloads" => "Track build downloads and local files.", "Settings" => "Configure your local launcher workspace.", _ => "" };
    }

    private async void FindBuild_Click(object sender, RoutedEventArgs e)
    {
        var query = (LibraryPage.Visibility == Visibility.Visible ? LibraryQuery.Text : BuildQuery.Text).Trim();
        if (string.IsNullOrWhiteSpace(query)) { SetStatus("Enter a build hash, version or identifier.", false); return; }
        if (sender is Button button) button.IsEnabled = false;
        SetStatus("Downloading and parsing Roblox deployment history…", true);
        try
        {
            _lastResults = await _services.BuildFinder.SearchAsync(query);
            if (_lastResults.Count == 0)
            {
                BuildResults.Text = $"No parsed WindowsPlayer builds matched '{query}'.";
                SearchStatus.Text = "History loaded, but no matching build records were parsed.";
                SetStatus("Search complete · no matches", true);
                return;
            }

            BuildResults.Text = string.Join(Environment.NewLine + Environment.NewLine, _lastResults.Take(100).Select(build =>
                $"Channel: {build.Channel}{Environment.NewLine}Version: {build.Version}{Environment.NewLine}Deployment ID: {build.VersionGuid}{Environment.NewLine}Git hash: {build.GitHash}{Environment.NewLine}Date: {build.Timestamp?.ToLocalTime().ToString("g") ?? "Not present in history"}"));
            SearchStatus.Text = $"Found {_lastResults.Count} parsed deployment record(s).";
            SetStatus($"Search complete · {_lastResults.Count} match(es)", true);
        }
        catch (Exception ex)
        {
            var message = $"Deployment history request failed: {ex.Message}";
            BuildResults.Text = message;
            SearchStatus.Text = message;
            SetStatus("Connection failed", false);
        }
        finally { if (sender is Button b) b.IsEnabled = true; }
    }

    private void SetStatus(string message, bool success)
    {
        FooterStatus.Text = "●  " + message;
        FooterStatus.Foreground = new SolidColorBrush(success ? Color.FromRgb(112, 213, 165) : Color.FromRgb(240, 163, 109));
    }

    private void SaveResults_Click(object sender, RoutedEventArgs e)
    {
        var result = BuildResults.Text;
        if (string.IsNullOrWhiteSpace(result) || result == "No search performed yet.")
        {
            SetStatus("Run a search before saving results.", false);
            return;
        }
        try
        {
            var fileName = $"deployment-search-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
            File.WriteAllText(Path.Combine(_dataRoot, fileName), result);
            SetStatus($"Saved {fileName}", true);
        }
        catch (Exception ex) { SetStatus("Save failed: " + ex.Message, false); }
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("explorer.exe", _dataRoot) { UseShellExecute = true }); }
        catch (Exception ex) { SetStatus("Cannot open folder: " + ex.Message, false); }
    }
}