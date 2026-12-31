namespace RobloxLegacyLauncher.Core.Networking;

public static class RobloxEndpoints
{
    public const string DeployHistory = "https://setup-rbxcdn.github.io/DeployHistory.txt";
    public const string SetupCdn = "https://setup.rbxcdn.com/";

    private static readonly string[] PackageMirrors =
    [
        "https://setup.rbxcdn.com/",
        "https://setup-aws.rbxcdn.com/",
        "https://setup-ak.rbxcdn.com/",
        "https://roblox-setup.cachefly.net/",
        "https://s3.amazonaws.com/setup.roblox.com/"
    ];

    public static Uri Manifest(string versionGuid) =>
        new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-rbxPkgManifest.txt");

    public static Uri Package(string versionGuid, string packageName) =>
        new($"{SetupCdn}version-{Uri.EscapeDataString(versionGuid)}-{Uri.EscapeDataString(packageName)}");

    public static IReadOnlyList<Uri> GetManifestMirrors(string versionGuid) =>
        GetMirrors($"version-{Uri.EscapeDataString(versionGuid)}-rbxPkgManifest.txt");

    public static IReadOnlyList<Uri> GetPackageMirrors(Uri originalUri)
    {
        ArgumentNullException.ThrowIfNull(originalUri);
        var fileName = originalUri.AbsolutePath.TrimStart('/');
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("Package URL does not contain a file path.", nameof(originalUri));
        return GetMirrors(fileName);
    }

    private static IReadOnlyList<Uri> GetMirrors(string fileName)
    {
        var paths = new[] { fileName, "channel/common/" + fileName };
        return PackageMirrors
            .SelectMany(baseUrl => paths.Select(path => new Uri(baseUrl + path)))
            .DistinctBy(uri => uri.AbsoluteUri, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}