namespace RobloxLegacyLauncher.Infrastructure.Configuration;

public sealed class AppConfiguration
{
    public string ProductName { get; set; } = "Roblox Legacy Launcher";
    public string DataDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");
    public string DeployHistoryUrl { get; set; } = "https://setup-rbxcdn.github.io/DeployHistory.txt";
    public int HttpTimeoutSeconds { get; set; } = 60;
    public bool VerifyDownloads { get; set; } = true;
}