namespace RobloxLegacyLauncher.Core.Networking;

public static class RobloxEndpoints
{
    public const string DeployHistory = "https://setup-rbxcdn.github.io/DeployHistory.txt";
    public const string SetupCdn = "https://setup.rbxcdn.com/";
    public static Uri Manifest(string versionGuid) => new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-rbxPkgManifest.txt");
    public static Uri Package(string versionGuid, string packageName) => new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-{Uri.EscapeDataString(packageName)}");
}