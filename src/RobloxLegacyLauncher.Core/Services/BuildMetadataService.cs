using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Networking;
using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class BuildMetadataService(HttpClient httpClient, BuildManifestParser parser) : IBuildMetadataService
{
    public async Task<BuildManifest> GetManifestAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(RobloxEndpoints.Manifest(versionGuid), cancellationToken);
        response.EnsureSuccessStatusCode();
        var text = await response.Content.ReadAsStringAsync(cancellationToken);
        return parser.Parse(text, versionGuid);
    }

    public IReadOnlyList<BuildPackage> GetKnownPackages(string versionGuid)
    {
        string[] names = ["RobloxApp.zip", "RobloxPlayerLauncher.exe", "RobloxPlayerBeta.exe", "redist.zip", "shaders.zip"];
        return names.Select(name => new BuildPackage { Name = name, DestinationFileName = name, DownloadUri = RobloxEndpoints.Package(versionGuid, name) }).ToArray();
    }
}