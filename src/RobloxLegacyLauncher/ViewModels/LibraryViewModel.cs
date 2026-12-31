using System.Collections.ObjectModel;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.ViewModels;

public sealed class LibraryViewModel(IBuildFinder finder, ILocalStorageService storage) : ObservableObject
{
    private string _query = "";
    private string _status = "Enter a version, deployment ID or Git hash.";
    private RobloxBuild? _selectedBuild;
    public ObservableCollection<RobloxBuild> Builds { get; } = [];
    public string Query { get => _query; set => Set(ref _query, value); }
    public string Status { get => _status; private set => Set(ref _status, value); }
    public RobloxBuild? SelectedBuild { get => _selectedBuild; set => Set(ref _selectedBuild, value); }

    public async Task SearchAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(Query)) { Status = "Enter a search query."; return; }
        Status = "Searching deployment history…";
        try
        {
            var results = await finder.SearchAsync(Query.Trim(), cancellationToken);
            Builds.Clear();
            foreach (var build in results) Builds.Add(build);
            SelectedBuild = Builds.FirstOrDefault();
            Status = $"Found {Builds.Count} build(s).";
        }
        catch (Exception ex) { Status = $"Search failed: {ex.Message}"; }
    }

    public async Task SaveAsync(RobloxBuild build, CancellationToken cancellationToken = default)
    {
        await storage.SaveBuildAsync(build, cancellationToken);
        Status = $"Saved {build.DisplayName}.";
    }
}