using RobloxLegacyLauncher.Core.Models;
namespace RobloxLegacyLauncher.Core.Interfaces;

public interface IBuildMetadataService
{
    Task<BuildManifest> GetManifestAsync(string versionGuid, CancellationToken cancellationToken = default);
    IReadOnlyList<BuildPackage> GetKnownPackages(string versionGuid);
}