namespace RobloxLegacyLauncher.Core.Models;

public sealed class BuildVersion
{
    public string Version { get; init; } = "";
    public string VersionGuid { get; init; } = "";
    public string GitHash { get; init; } = "";
    public DateTimeOffset? Timestamp { get; init; }
}