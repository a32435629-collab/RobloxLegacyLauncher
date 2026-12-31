using System.Text.RegularExpressions;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Parsing;

public sealed class VersionParser
{
    public BuildVersion? Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var version = Regex.Match(value, @"\d+\.\d+\.\d+\.\d+");
        var guid = Regex.Match(value, @"(?i)[0-9a-f]{16,32}");
        var git = Regex.Match(value, @"(?i)[0-9a-f]{40}");
        if (!version.Success && !guid.Success && !git.Success) return null;
        return new BuildVersion { Version = version.Success ? version.Value : "", VersionGuid = guid.Success ? guid.Value : "", GitHash = git.Success ? git.Value : "" };
    }
}