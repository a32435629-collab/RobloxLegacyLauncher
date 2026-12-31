using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Validation;

public sealed class BuildValidator
{
    public bool IsValid(RobloxBuild? build) => build is not null
        && !string.IsNullOrWhiteSpace(build.Channel)
        && System.Text.RegularExpressions.Regex.IsMatch(build.VersionGuid ?? "", @"(?i)^[0-9a-f]{16,32}$")
        && System.Text.RegularExpressions.Regex.IsMatch(build.Version ?? "", @"^\d+\.\d+\.\d+\.\d+$");
    public void Validate(RobloxBuild? build)
    {
        if (!IsValid(build)) throw new ArgumentException("Build metadata is incomplete or malformed.", nameof(build));
    }
}