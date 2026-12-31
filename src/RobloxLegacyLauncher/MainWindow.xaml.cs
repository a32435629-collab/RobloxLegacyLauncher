using System.Diagnostics;
using System.IO;
using System.IO.Compression;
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
    private bool _isInstalling;

    public MainWindow()
    {
        InitializeComponent();
        Directory.CreateDirectory(_dataRoot);
        StoragePath.Text = _dataRoot;
        _services = ServiceRegistration.Create(dataDirectory: _dataRoot);
        Loaded += async (_, _) => await RefreshSavedBuildsAsync();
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
        PageSubtitle.Text = page switch { "Overview" => "Manage classic Roblox clients in one place.", "Library" => "Discover and install historical Windows Player releases.", "Downloads" => "Track build downloads and installed clients.", "Settings" => "Configure your local launcher workspace.", _ => "" };
        if (page == "Library") _ = RefreshSavedBuildsAsync();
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
            BuildList.ItemsSource = _lastResults.Select(build => $"{build.Channel}  ·  {build.Version}  ·  {build.VersionGuid}").ToArray();
            BuildList.SelectedIndex = _lastResults.Count > 0 ? 0 : -1;
            if (_lastResults.Count == 0)
            {
                BuildResults.Text = $"No parsed WindowsPlayer builds matched '{query}'.";
                SearchStatus.Text = "History loaded, but no matching build records were parsed.";
                SetStatus("Search complete · no matches", true);
                return;
            }

            ShowSelectedBuild();
            SearchStatus.Text = $"Found {_lastResults.Count} parsed deployment record(s). Select one and choose Download & install.";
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

    private void BuildList_SelectionChanged(object sender, SelectionChangedEventArgs e) => ShowSelectedBuild();

    private void ShowSelectedBuild()
    {
        if (BuildList.SelectedIndex < 0 || BuildList.SelectedIndex >= _lastResults.Count) return;
        var build = _lastResults[BuildList.SelectedIndex];
        BuildResults.Text = $"Channel: {build.Channel}{Environment.NewLine}Version: {build.Version}{Environment.NewLine}Deployment ID: {build.VersionGuid}{Environment.NewLine}Git hash: {build.GitHash}{Environment.NewLine}Date: {build.Timestamp?.ToLocalTime().ToString("g") ?? "Not present in history"}";
    }

    private async void DownloadInstall_Click(object sender, RoutedEventArgs e)
    {
        if (_isInstalling) return;
        if (BuildList.SelectedIndex < 0 || BuildList.SelectedIndex >= _lastResults.Count)
        {
            SetStatus("Search for a build and select it first.", false);
            return;
        }

        var build = _lastResults[BuildList.SelectedIndex];
        _isInstalling = true;
        DownloadInstallButton.IsEnabled = false;
        try
        {
            var downloadDirectory = Path.Combine(_dataRoot, "downloads", build.VersionGuid);
            var installDirectory = Path.Combine(_dataRoot, "builds", build.VersionGuid);
            Directory.CreateDirectory(downloadDirectory);
            Directory.CreateDirectory(installDirectory);

            SetStatus($"Reading package manifest for {build.Version}…", true);
            BuildManifest? manifest = null;
            try { manifest = await _services.Metadata.GetManifestAsync(build.VersionGuid); }
            catch (Exception ex) { SetStatus($"Manifest unavailable; downloading known client package. {ex.Message}", false); }

            var package = _services.Metadata.GetKnownPackages(build.VersionGuid)
                .FirstOrDefault(x => x.Name.Equals("RobloxApp.zip", StringComparison.OrdinalIgnoreCase));
            if (package is null) throw new InvalidOperationException("RobloxApp.zip is not listed as a supported package.");

            var progress = new Progress<DownloadProgressInfo>(info =>
            {
                var mb = info.BytesReceived / 1024d / 1024d;
                var total = info.TotalBytes is > 0 ? $" / {info.TotalBytes.Value / 1024d / 1024d:F1} MB" : "";
                SetStatus($"Downloading {info.FileName}: {mb:F1} MB{total}", true);
            });
            var archivePath = await _services.Downloads.DownloadAsync(package, downloadDirectory, progress);

            var manifestFile = manifest?.Files.FirstOrDefault(x =>
                Path.GetFileName(x.Name).Equals(package.Name, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(manifestFile?.Sha256))
            {
                SetStatus("Verifying package SHA-256…", true);
                if (!await _services.Integrity.VerifySha256Async(archivePath, manifestFile.Sha256))
                    throw new InvalidDataException("SHA-256 verification failed. The archive will not be installed.");
                SetStatus("SHA-256 verified.", true);
            }
            else
            {
                SetStatus("No SHA-256 for this package was provided by the manifest; integrity is unverified.", false);
            }

            SetStatus("Extracting Roblox client…", true);
            if (Directory.Exists(installDirectory)) Directory.Delete(installDirectory, true);
            Directory.CreateDirectory(installDirectory);
            ZipFile.ExtractToDirectory(archivePath, installDirectory, true);

            var playerPath = Directory.EnumerateFiles(installDirectory, "RobloxPlayerBeta.exe", SearchOption.AllDirectories).FirstOrDefault();
            if (playerPath is null)
            {
                var launcherPath = Directory.EnumerateFiles(installDirectory, "RobloxPlayerLauncher.exe", SearchOption.AllDirectories).FirstOrDefault();
                if (launcherPath is null)
                    throw new FileNotFoundException("The downloaded archive did not contain RobloxPlayerBeta.exe or RobloxPlayerLauncher.exe.");
                playerPath = launcherPath;
            }

            await _services.Storage.SaveBuildAsync(build);
            await RefreshSavedBuildsAsync();
            BuildResults.Text += $"{Environment.NewLine}{Environment.NewLine}Installed to: {installDirectory}{Environment.NewLine}Executable: {playerPath}";
            SetStatus("Build downloaded and installed successfully.", true);

            var launch = MessageBox.Show("Installation completed. Launch this Roblox client now?", "Roblox Legacy Launcher", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (launch == MessageBoxResult.Yes)
            {
                Process.Start(new ProcessStartInfo(playerPath) { WorkingDirectory = Path.GetDirectoryName(playerPath)!, UseShellExecute = true });
                SetStatus("Roblox client started.", true);
            }
        }
        catch (Exception ex)
        {
            SetStatus("Install failed: " + ex.Message, false);
            MessageBox.Show(ex.Message, "Build installation failed", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            _isInstalling = false;
            DownloadInstallButton.IsEnabled = true;
        }
    }

    private async Task RefreshSavedBuildsAsync()
    {
        try
        {
            var builds = await _services.Storage.GetBuildsAsync();
            SavedBuildCount.Text = builds.Count.ToString();
            SavedBuildList.ItemsSource = builds.OrderByDescending(x => x.Timestamp).Select(x => $"{x.Version}  ·  {x.VersionGuid}").ToArray();
            InstalledBuildCount.Text = Directory.Exists(Path.Combine(_dataRoot, "builds"))
                ? Directory.GetDirectories(Path.Combine(_dataRoot, "builds")).Length.ToString()
                : "0";
        }
        catch (Exception ex) { SetStatus("Could not load local library: " + ex.Message, false); }
    }

    private void SetStatus(string message, bool success)
    {
        FooterStatus.Text = "●  " + message;
        FooterStatus.Foreground = new SolidColorBrush(success ? Color.FromRgb(112, 213, 165) : Color.FromRgb(240, 163, 109));
    }

    private async void SaveResults_Click(object sender, RoutedEventArgs e)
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
            await File.WriteAllTextAsync(Path.Combine(_dataRoot, fileName), result);
            SetStatus($"Saved {fileName}", true);
        }
        catch (Exception ex) { SetStatus("Save failed: " + ex.Message, false); }
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo("explorer.exe", _dataRoot) { UseShellExecute = true }); }
        catch (Exception ex) { SetStatus("Cannot open folder: " + ex.Message, false); }
    }

    private void LaunchSavedBuild_Click(object sender, RoutedEventArgs e)
    {
        if (SavedBuildList.SelectedIndex < 0) { SetStatus("Select an installed build first.", false); return; }
        try
        {
            var buildsDirectory = Path.Combine(_dataRoot, "builds");
            var folders = Directory.Exists(buildsDirectory) ? Directory.GetDirectories(buildsDirectory) : [];
            var folder = folders.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ElementAtOrDefault(SavedBuildList.SelectedIndex);
            if (folder is null) throw new DirectoryNotFoundException("The selected build directory no longer exists.");
            var exe = Directory.EnumerateFiles(folder, "RobloxPlayerBeta.exe", SearchOption.AllDirectories).FirstOrDefault()
                ?? Directory.EnumerateFiles(folder, "RobloxPlayerLauncher.exe", SearchOption.AllDirectories).FirstOrDefault();
            if (exe is null) throw new FileNotFoundException("No Roblox player executable was found in this installation.");
            Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe)!, UseShellExecute = true });
            SetStatus("Roblox client started.", true);
        }
        catch (Exception ex) { SetStatus("Launch failed: " + ex.Message, false); }
    }

    private async void RemoveSavedBuild_Click(object sender, RoutedEventArgs e)
    {
        if (SavedBuildList.SelectedIndex < 0) { SetStatus("Select a saved build first.", false); return; }
        try
        {
            var builds = await _services.Storage.GetBuildsAsync();
            var selected = builds.OrderByDescending(x => x.Timestamp).ElementAtOrDefault(SavedBuildList.SelectedIndex);
            if (selected is null) return;
            await _services.Storage.RemoveBuildAsync(selected.VersionGuid);
            var folder = Path.Combine(_dataRoot, "builds", selected.VersionGuid);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
            await RefreshSavedBuildsAsync();
            SetStatus($"Removed {selected.Version}.", true);
        }
        catch (Exception ex) { SetStatus("Remove failed: " + ex.Message, false); }
    }
}