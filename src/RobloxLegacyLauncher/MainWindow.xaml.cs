using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace RobloxLegacyLauncher;

public partial class MainWindow : Window
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(25) };
    private const string HistoryUrl = "https://setup-rbxcdn.github.io/DeployHistory.txt";
    private readonly string _dataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_dataRoot);
        StoragePath.Text = _dataRoot;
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
        var inLibrary = LibraryPage.Visibility == Visibility.Visible;
        var query = (inLibrary ? LibraryQuery.Text : BuildQuery.Text).Trim();
        if (string.IsNullOrWhiteSpace(query)) { SetStatus("Enter a build hash, version or identifier.", false); return; }
        if (sender is Button button) button.IsEnabled = false;
        SetStatus("Connecting to deployment history…", true);
        try
        {
            using var response = await Http.GetAsync(HistoryUrl);
            response.EnsureSuccessStatusCode();
            var history = await response.Content.ReadAsStringAsync();
            var matches = history.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(line => line.Contains(query, StringComparison.OrdinalIgnoreCase)).Take(100).ToArray();
            var result = matches.Length == 0
                ? $"No plain-text matches for '{query}'. Try a shorter hash or version number."
                : $"Found {matches.Length} matching deployment record(s):\n\n" + string.Join("\n\n", matches);
            BuildResults.Text = result;
            SearchStatus.Text = matches.Length == 0 ? "History loaded; no matching records found." : $"Found {matches.Length} matching deployment record(s). Open Build library for details.";
            SetStatus(matches.Length == 0 ? "Search complete · no matches" : $"Search complete · {matches.Length} match(es)", true);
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
            var path = Path.Combine(_dataRoot, fileName);
            File.WriteAllText(path, result);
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