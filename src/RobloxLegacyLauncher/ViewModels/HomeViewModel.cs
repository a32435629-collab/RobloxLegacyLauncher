using RobloxLegacyLauncher.Core.Interfaces;

namespace RobloxLegacyLauncher.ViewModels;

public sealed class HomeViewModel(ILocalStorageService storage) : ObservableObject
{
    private int _savedBuildCount;
    public int SavedBuildCount { get => _savedBuildCount; private set => Set(ref _savedBuildCount, value); }
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
        => SavedBuildCount = (await storage.GetBuildsAsync(cancellationToken)).Count;
}