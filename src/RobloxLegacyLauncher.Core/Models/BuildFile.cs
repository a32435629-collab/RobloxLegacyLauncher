namespace RobloxLegacyLauncher.Core.Models;

public sealed class BuildFile
{
    public string Name { get; init; } = "";
    public Uri Uri { get; init; } = new("https://setup.rbxcdn.com/");
    public string? Sha256 { get; init; }
    public long? Size { get; init; }
}