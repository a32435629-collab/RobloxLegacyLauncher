namespace RobloxLegacyLauncher.Core.Models;

public sealed record BuildChannel(string Name, string Platform = "Windows", string Product = "Player")
{
    public static BuildChannel WindowsPlayer { get; } = new("WindowsPlayer");
}