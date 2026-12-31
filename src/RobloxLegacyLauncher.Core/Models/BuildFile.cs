namespace RobloxLegacyLauncher.Core.Models;

public sealed class BuildFile
{
    public string Name { get; init; } = "";
    public Uri Uri { get; init; } = new("https://setup.rbxcdn.com/");
    public string? Md5 { get; init; }
    public long? CompressedSize { get; init; }
    public long? DecompressedSize { get; init; }
}