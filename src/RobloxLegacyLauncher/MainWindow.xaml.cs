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
    private IReadOnlyList<RobloxBuild> _allResults = Array.Empty<RobloxBuild>();
    private IReadOnlyList<RobloxBuild> _lastResults = Array.Empty<RobloxBuild>();
    private IReadOnlyList<RobloxBuild> _savedBuilds = Array.Empty<RobloxBuild>();
    private bool _isInstalling;
    private bool _librarySearchStarted;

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
        if (page == "Library")
        {
            _ = RefreshSavedBuildsAsync();
            if (!_librarySearchStarted)
            {
                _librarySearchStarted = true;
                LibraryQuery.Text = string.Empty;
                BuildResults.Text = "Loading the Windows Player archive…";
                FindBuild_Click(LibraryQuery, new RoutedEventArgs());
            }
        }
    }

    private async void FindBuild_Click(object sender, RoutedEventArgs e)
    {
        var query = (LibraryPage.Visibility == Visibility.Visible ? LibraryQuery.Text : BuildQuery.Text).Trim();
        if (sender is Button button) button.IsEnabled = false;
        SetStatus(string.IsNullOrWhiteSpace(query) ? "Loading Windows Player history and historical archive (2010–present)…" : "Searching Roblox deployment history and historical archives…", true);
        try
        {
            _allResults = await _services.BuildFinder.SearchAsync(query);
            ApplyBuildFilter();
            if (_lastResults.Count == 0)
            {
                BuildResults.Text = $"No parsed WindowsPlayer builds matched '{query}'.";
                SearchStatus.Text = "Sources were queried, but no matching records were returned. This does not prove that Roblox never published the build; old history entries and binaries may have been removed.";
                SetStatus("Search complete · no matches", true);
                return;
            }

            ShowSelectedBuild();
            SearchStatus.Text = $"Found {_allResults.Count} record(s); {_lastResults.Count} shown by the current source filter. Archived copies bypass the Roblox CDN manifest.";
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

    private void BuildSourceFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_allResults.Count > 0) ApplyBuildFilter();
    }

    private void ApplyBuildFilter()
    {
        var mode = BuildSourceFilter.SelectedIndex;
        _lastResults = _allResults.Where(build => mode switch
        {
            1 => build.ArchiveUri is not null,
            2 => build.ArchiveUri is null,
            _ => true
        }).ToArray();

        BuildList.ItemsSource = _lastResults.Select(build =>
            $"{(build.ArchiveUri is null ? "[CDN]" : "[ARCHIVE]")}  {build.Channel}  ·  {build.Version}  ·  {build.VersionGuid}").ToArray();
        BuildList.SelectedIndex = _lastResults.Count > 0 ? 0 : -1;

        if (_allResults.Count > 0 && _lastResults.Count == 0)
        {
            BuildResults.Text = "No builds match this source filter. Select All sources or search another version.";
            SearchStatus.Text = $"The search returned {_allResults.Count} record(s), but none match the selected source.";
        }
    }

    private void BuildList_SelectionChanged(object sender, SelectionChangedEventArgs e) => ShowSelectedBuild();

    private void ShowSelectedBuild()
    {
        if (BuildList.SelectedIndex < 0 || BuildList.SelectedIndex >= _lastResults.Count) return;
        var build = _lastResults[BuildList.SelectedIndex];
        BuildResults.Text = $"Channel: {build.Channel}{Environment.NewLine}Version: {build.Version}{Environment.NewLine}Deployment ID: version-{build.VersionGuid}{Environment.NewLine}Git hash: {build.GitHash}{Environment.NewLine}Date: {build.Timestamp?.ToLocalTime().ToString("g") ?? "Not present in history"}{Environment.NewLine}Source: {(build.ArchiveUri is null ? "Roblox deployment CDN" : "Historical archive")}{(build.ArchiveUri is null ? "" : Environment.NewLine + build.ArchiveUri)}";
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
            var stagingDirectory = installDirectory + ".installing";
            Directory.CreateDirectory(downloadDirectory);

            if (build.ArchiveUri is not null)
            {
                SetStatus($"Downloading archived historical client {build.Version}…", true);
                await _services.LegacyArchive.DownloadBuildAsync(build, stagingDirectory);
            }
            else
            {
                SetStatus($"Reading Roblox package manifest for {build.Version}…", true);
                var manifest = await _services.Metadata.GetManifestAsync(build.VersionGuid);
                var packages = manifest.Files
                    .Where(file => file.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    .Select(file => new BuildPackage
                    {
                        Name = file.Name,
                        DestinationFileName = file.Name,
                        DownloadUri = file.Uri,
                        ExpectedMd5 = file.Md5,
                        ExpectedCompressedSize = file.CompressedSize
                    })
                    .ToArray();

                if (packages.Length == 0)
                    throw new InvalidDataException("The Roblox package manifest contains no downloadable ZIP packages.");

                var downloaded = new string[packages.Length];
                using (var semaphore = new SemaphoreSlim(3, 3))
                {
                    var completed = 0;
                    var tasks = packages.Select(async (package, index) =>
                    {
                        await semaphore.WaitAsync();
                        try
                        {
                            SetStatus($"Downloading {index + 1}/{packages.Length}: {package.Name}", true);
                            var packageProgress = new Progress<DownloadProgressInfo>(info =>
                                SetStatus($"Downloading {package.Name}: {info.BytesReceived / 1024d / 1024d:F1} MB", true));
                            var filePath = await _services.Downloads.DownloadAsync(package, downloadDirectory, packageProgress);
                            if (!string.IsNullOrWhiteSpace(package.ExpectedMd5))
                            {
                                SetStatus($"Verifying {package.Name}…", true);
                                if (!await _services.Integrity.VerifyMd5Async(filePath, package.ExpectedMd5))
                                    throw new InvalidDataException($"MD5 verification failed for {package.Name}. The package will not be installed.");
                            }
                            downloaded[index] = filePath;
                            var count = Interlocked.Increment(ref completed);
                            SetStatus($"Downloaded and checked {count}/{packages.Length} packages.", true);
                        }
                        finally { semaphore.Release(); }
                    });
                    await Task.WhenAll(tasks);
                }

                SetStatus("Extracting Roblox client packages…", true);
                if (Directory.Exists(stagingDirectory)) Directory.Delete(stagingDirectory, true);
                Directory.CreateDirectory(stagingDirectory);
                for (var i = 0; i < downloaded.Length; i++)
                {
                    var relativeDirectory = GetPackageExtractionDirectory(packages[i].Name);
                    if (relativeDirectory is null) continue;
                    var destination = Path.Combine(stagingDirectory, relativeDirectory);
                    Directory.CreateDirectory(destination);
                    ZipFile.ExtractToDirectory(downloaded[i], destination, true);
                }
            }

            var executableNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "RobloxPlayerBeta.exe", "RobloxPlayerLauncher.exe", "Roblox.exe", "RobloxApp.exe"
            };
            var playerPath = Directory.EnumerateFiles(stagingDirectory, "*.exe", SearchOption.AllDirectories)
                .FirstOrDefault(path => executableNames.Contains(Path.GetFileName(path)));
            if (playerPath is null)
                throw new FileNotFoundException(
                    "The downloaded build does not contain a recognized Roblox Windows client executable. " +
                    "The archive may be incomplete or contain source-era files that cannot be launched by this installer.");

            if (Directory.Exists(installDirectory)) Directory.Delete(installDirectory, true);
            Directory.Move(stagingDirectory, installDirectory);
            playerPath = Path.Combine(installDirectory, Path.GetRelativePath(stagingDirectory, playerPath));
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

    private static string? GetPackageExtractionDirectory(string packageName)
    {
        return packageName.ToLowerInvariant() switch
        {
            "robloxapp.zip" or "libraries.zip" or "webview2.zip" or "redist.zip" => "",
            "shaders.zip" => "shaders",
            "ssl.zip" => "ssl",
            "content-avatar.zip" => Path.Combine("content", "avatar"),
            "content-configs.zip" => Path.Combine("content", "configs"),
            "content-fonts.zip" => Path.Combine("content", "fonts"),
            "content-sky.zip" => Path.Combine("content", "sky"),
            "content-sounds.zip" => Path.Combine("content", "sounds"),
            "content-textures2.zip" => Path.Combine("content", "textures"),
            "content-models.zip" => Path.Combine("content", "models"),
            "content-textures3.zip" => Path.Combine("PlatformContent", "pc", "textures"),
            "content-terrain.zip" => Path.Combine("PlatformContent", "pc", "terrain"),
            "content-platform-fonts.zip" => Path.Combine("PlatformContent", "pc", "fonts"),
            "content-platform-dictionaries.zip" => Path.Combine("PlatformContent", "pc", "shared_compression_dictionaries"),
            "extracontent-luapackages.zip" => Path.Combine("ExtraContent", "LuaPackages"),
            "extracontent-translations.zip" => Path.Combine("ExtraContent", "translations"),
            "extracontent-models.zip" => Path.Combine("ExtraContent", "models"),
            "extracontent-textures.zip" => Path.Combine("ExtraContent", "textures"),
            "extracontent-places.zip" => Path.Combine("ExtraContent", "places"),
            "webview2runtimeinstaller.zip" => null,
            _ => throw new NotSupportedException($"No extraction destination is defined for Roblox package '{packageName}'.")
        };
    }

    private async Task RefreshSavedBuildsAsync()
    {
        try
        {
            var builds = await _services.Storage.GetBuildsAsync();
            _savedBuilds = builds.OrderByDescending(x => x.Timestamp).ToArray();
            SavedBuildCount.Text = _savedBuilds.Count.ToString();
            SavedBuildList.ItemsSource = _savedBuilds.Select(x => $"{x.Version}  ·  {x.VersionGuid}").ToArray();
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
            var selected = _savedBuilds.ElementAtOrDefault(SavedBuildList.SelectedIndex);
            if (selected is null) throw new InvalidOperationException("The selected saved build is unavailable.");
            var folder = Path.Combine(_dataRoot, "builds", selected.VersionGuid);
            if (!Directory.Exists(folder)) throw new DirectoryNotFoundException("The selected build directory no longer exists.");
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
            var selected = _savedBuilds.ElementAtOrDefault(SavedBuildList.SelectedIndex);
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