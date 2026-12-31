namespace RobloxLegacyLauncher.Core.Networking;

public static class RobloxEndpoints
{
    public const string DeployHistory = "https://setup-rbxcdn.github.io/DeployHistory.txt";
    public const string SetupCdn = "https://setup.rbxcdn.com/";

    // Roblox publishes the same deployment files to several CDN mirrors.
    // The S3 mirror requires the setup.roblox.com bucket prefix in its path.
    private static readonly string[] PackageMirrors =
    [
        "https://setup.rbxcdn.com/",
        "https://setup-ak.rbxcdn.com/",
        "https://setup-cfly.rbxcdn.com/",
        "https://roblox-setup.cachefly.net/",
        "https://s3.amazonaws.com/setup.roblox.com/"
    ];

    public static Uri Manifest(string versionGuid) =>
        new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-rbxPkgManifest.txt");

    public static Uri Package(string versionGuid, string packageName) =>
        new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-{Uri.EscapeDataString(packageName)}");

    public static IReadOnlyList<Uri> GetPackageMirrors(Uri originalUri)
    {
        ArgumentNullException.ThrowIfNull(originalUri);
        var fileName = originalUri.AbsolutePath.TrimStart('/');
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Package URL does not contain a file path.", nameof(originalUri));

        return PackageMirrors
            .Select(baseUrl => new Uri(baseUrl + fileName))
            .DistinctBy(uri => uri.AbsoluteUri, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}