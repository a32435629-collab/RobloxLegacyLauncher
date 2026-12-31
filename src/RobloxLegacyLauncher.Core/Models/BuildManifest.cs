namespace RobloxLegacyLauncher.Core.Models;

public sealed class BuildManifest
{
    public string Version { get; init; } = "";
    public string SchemaVersion { get; init; } = "";
    public IReadOnlyList<BuildFile> Files { get; init; } = Array.Empty<BuildFile>();
}