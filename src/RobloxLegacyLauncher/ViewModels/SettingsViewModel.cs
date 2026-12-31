using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.ViewModels;

public sealed class SettingsViewModel(ILocalStorageService storage) : ObservableObject
{
    private LauncherSettings _settings = new();
    private string _status = "";
    public LauncherSettings Settings { get => _settings; private set => Set(ref _settings, value); }
    public string Status { get => _status; private set => Set(ref _status, value); }
    public async Task LoadAsync(CancellationToken cancellationToken = default) => Settings = await storage.LoadSettingsAsync(cancellationToken);
    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        try { await storage.SaveSettingsAsync(Settings, cancellationToken); Status = "Settings saved."; }
        catch (Exception ex) { Status = $"Could not save settings: {ex.Message}"; }
    }
}