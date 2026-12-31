namespace RobloxLegacyLauncher.Core.Models;

public sealed class BuildPackage
{
    public string Name { get; init; } = "";
    public Uri DownloadUri { get; init; } = new("https://setup.rbxcdn.com/");
    public string DestinationFileName { get; init; } = "";
}