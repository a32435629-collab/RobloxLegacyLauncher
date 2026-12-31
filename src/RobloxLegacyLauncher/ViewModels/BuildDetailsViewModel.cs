using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.ViewModels;

public sealed class BuildDetailsViewModel(IBuildMetadataService metadata) : ObservableObject
{
    private RobloxBuild? _build;
    private BuildManifest? _manifest;
    private string _status = "";
    public RobloxBuild? Build { get => _build; private set => Set(ref _build, value); }
    public BuildManifest? Manifest { get => _manifest; private set => Set(ref _manifest, value); }
    public string Status { get => _status; private set => Set(ref _status, value); }
    public async Task LoadAsync(RobloxBuild build, CancellationToken cancellationToken = default)
    {
        Build = build; Status = "Loading package manifest…";
        try { Manifest = await metadata.GetManifestAsync(build.VersionGuid, cancellationToken); Status = $"Manifest contains {Manifest.Files.Count} file(s)."; }
        catch (Exception ex) { Manifest = null; Status = $"Manifest unavailable: {ex.Message}"; }
    }
}