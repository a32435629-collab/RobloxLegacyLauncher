namespace RobloxLegacyLauncher.Infrastructure.FileSystem;

public sealed class PathProvider(string? root = null)
{
    public string Root { get; } = root ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");
    public string Builds => Path.Combine(Root, "Builds");
    public string Downloads => Path.Combine(Root, "Downloads");
    public string Cache => Path.Combine(Root, "Cache");
    public string Logs => Path.Combine(Root, "Logs");
    public string Manifests => Path.Combine(Root, "Manifests");
    public string Settings => Path.Combine(Root, "settings.json");
}