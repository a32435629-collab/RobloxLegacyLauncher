namespace RobloxLegacyLauncher.Core.Models;

public sealed class LauncherSettings
{
    public string DataDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");
    public string BuildsDirectory { get; set; } = "";
    public string DownloadsDirectory { get; set; } = "";
    public string DefaultChannel { get; set; } = "WindowsPlayer";
    public bool VerifySha256 { get; set; } = true;
    public int MaxConcurrentDownloads { get; set; } = 2;

    public void Normalize()
    {
        BuildsDirectory = string.IsNullOrWhiteSpace(BuildsDirectory) ? Path.Combine(DataDirectory, "Builds") : BuildsDirectory;
        DownloadsDirectory = string.IsNullOrWhiteSpace(DownloadsDirectory) ? Path.Combine(DataDirectory, "Downloads") : DownloadsDirectory;
        MaxConcurrentDownloads = Math.Clamp(MaxConcurrentDownloads, 1, 8);
    }
}