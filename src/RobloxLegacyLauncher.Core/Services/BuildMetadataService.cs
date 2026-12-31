using System.Net;
using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Networking;
using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class BuildMetadataService(HttpClient httpClient, BuildManifestParser parser) : IBuildMetadataService
{
    public async Task<BuildManifest> GetManifestAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        var failures = new List<string>();
        foreach (var uri in RobloxEndpoints.GetManifestMirrors(versionGuid))
        {
            try
            {
                using var response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden)
                {
                    failures.Add($"{uri.Host}{uri.AbsolutePath}: HTTP {(int)response.StatusCode} ({response.StatusCode})");
                    continue;
                }
                response.EnsureSuccessStatusCode();
                var text = await response.Content.ReadAsStringAsync(cancellationToken);
                return parser.Parse(text, versionGuid);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { failures.Add($"{uri.Host}: {ex.Message}"); }
        }

        throw new ManifestException(
            $"Roblox package manifest for version '{versionGuid}' is unavailable from configured official mirrors. " +
            "The deployment may have been removed from Roblox CDN; an archived copy is required. " +
            string.Join(" | ", failures));
    }

    public IReadOnlyList<BuildPackage> GetKnownPackages(string versionGuid)
    {
        string[] names = ["RobloxApp.zip", "RobloxPlayerLauncher.exe", "RobloxPlayerBeta.exe", "redist.zip", "shaders.zip"];
        return names.Select(name => new BuildPackage { Name = name, DestinationFileName = name, DownloadUri = RobloxEndpoints.Package(versionGuid, name) }).ToArray();
    }
}