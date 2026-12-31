using System.Globalization;
using System.Text.RegularExpressions;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Parsing;

public sealed class BuildManifestParser
{
    private static readonly Regex Md5Pattern = new(@"(?i)^[0-9a-f]{32}$", RegexOptions.Compiled);

    public BuildManifest Parse(string text, string versionGuid)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (string.IsNullOrWhiteSpace(versionGuid))
            throw new ArgumentException("Version identifier is required.", nameof(versionGuid));

        var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();

        if (lines.Length < 5)
            throw new FormatException("The Roblox package manifest is empty or incomplete.");

        var schemaVersion = lines[0];
        var files = new List<BuildFile>();
        for (var i = 1; i + 3 < lines.Length; i += 4)
        {
            var name = lines[i];
            var md5 = lines[i + 1];
            if (name.Contains('/') || name.Contains('\\') || name is "." or ".." ||
                !Md5Pattern.IsMatch(md5) ||
                !long.TryParse(lines[i + 2], NumberStyles.None, CultureInfo.InvariantCulture, out var compressed) ||
                !long.TryParse(lines[i + 3], NumberStyles.None, CultureInfo.InvariantCulture, out var decompressed))
                continue;

            files.Add(new BuildFile
            {
                Name = name,
                Md5 = md5.ToLowerInvariant(),
                CompressedSize = compressed,
                DecompressedSize = decompressed,
                Uri = new Uri($"https://setup.rbxcdn.com/version-{Uri.EscapeDataString(versionGuid)}-{Uri.EscapeDataString(name)}")
            });
        }

        if (files.Count == 0)
            throw new FormatException($"No valid package entries were found in manifest schema '{schemaVersion}'.");

        return new BuildManifest { Version = versionGuid, SchemaVersion = schemaVersion, Files = files };
    }
}