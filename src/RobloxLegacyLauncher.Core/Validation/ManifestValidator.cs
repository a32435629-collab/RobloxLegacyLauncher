using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Validation;

public sealed class ManifestValidator
{
    public bool IsValid(BuildManifest? manifest) => manifest is not null
        && !string.IsNullOrWhiteSpace(manifest.Version)
        && manifest.Files is not null
        && manifest.Files.All(f => !string.IsNullOrWhiteSpace(f.Name) && Path.GetFileName(f.Name) == f.Name && f.Uri.IsAbsoluteUri && f.Uri.Scheme == Uri.UriSchemeHttps);
    public void Validate(BuildManifest? manifest)
    {
        if (!IsValid(manifest)) throw new ArgumentException("Manifest contains invalid version or file entries.", nameof(manifest));
    }
}