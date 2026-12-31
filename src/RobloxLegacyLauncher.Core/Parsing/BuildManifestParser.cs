using RobloxLegacyLauncher.Core.Models;
using System.Text.RegularExpressions;

namespace RobloxLegacyLauncher.Core.Parsing;

public sealed class BuildManifestParser
{
    public BuildManifest Parse(string text, string versionGuid)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(versionGuid)) throw new ArgumentException("Version identifier is required.", nameof(versionGuid));
        var files = new List<BuildFile>();
        foreach (var line in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;
            var name = Path.GetFileName(parts[0]);
            if (string.IsNullOrWhiteSpace(name) || name.Contains("..", StringComparison.Ordinal)) continue;
            var sha = parts.FirstOrDefault(x => Regex.IsMatch(x, @"(?i)^[0-9a-f]{64}$"));
            long? size = parts.Select(x => long.TryParse(x, out var n) ? (long?)n : null).FirstOrDefault(x => x.HasValue);
            var uri = new Uri($"https://setup.rbxcdn.com/{Uri.EscapeDataString(versionGuid)}-{Uri.EscapeDataString(name)}");
            files.Add(new BuildFile { Name = name, Uri = uri, Sha256 = sha, Size = size });
        }
        return new BuildManifest { Version = versionGuid, Files = files };
    }
}