namespace RobloxLegacyLauncher.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private string _currentPage = "Overview";
    public HomeViewModel Home { get; }
    public LibraryViewModel Library { get; }
    public DownloadsViewModel Downloads { get; }
    public SettingsViewModel Settings { get; }
    public string CurrentPage { get => _currentPage; set => Set(ref _currentPage, value); }

    public MainViewModel(
        RobloxLegacyLauncher.Core.Interfaces.IBuildFinder finder,
        RobloxLegacyLauncher.Core.Interfaces.ILocalStorageService storage,
        RobloxLegacyLauncher.Core.Interfaces.IDownloadService downloads,
        RobloxLegacyLauncher.Core.Interfaces.IBuildMetadataService metadata)
    {
        Home = new HomeViewModel(storage);
        Library = new LibraryViewModel(finder, storage);
        Downloads = new DownloadsViewModel(downloads);
        Settings = new SettingsViewModel(storage);
    }
}