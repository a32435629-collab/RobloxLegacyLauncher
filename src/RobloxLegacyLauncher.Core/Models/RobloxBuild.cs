namespace RobloxLegacyLauncher.Core.Models;

public sealed class RobloxBuild
{
    public string Channel { get; init; } = "WindowsPlayer";
    public string Version { get; init; } = "";
    public string VersionGuid { get; init; } = "";
    public string GitHash { get; init; } = "";
    public DateTimeOffset? Timestamp { get; init; }
    public string RawLine { get; init; } = "";
    public string DisplayName => $"{Channel} {Version}";
    public string DeploymentId => VersionGuid;
}