using System.Globalization;
using System.Text.RegularExpressions;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Parsing;

public sealed class DeployHistoryParser
{
    private static readonly Regex Hash = new(@"(?i)\\b[0-9a-f]{14,32}\\b", RegexOptions.Compiled);
    private static readonly Regex Git = new(@"(?i)\\b[0-9a-f]{40}\\b", RegexOptions.Compiled);
    private static readonly Regex Version = new(@"\\b\\d+\\.\\d+\\.\\d+\\.\\d+\\b", RegexOptions.Compiled);
    private static readonly Regex FileVersion = new(@"file ver(?:s|i)on:\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)\\s*,\\s*(\\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Date = new(@"\\d{1,2}/\\d{1,2}/\\d{4}\\s+\\d{1,2}:\\d{2}:\\d{2}\\s+[AP]M", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public IReadOnlyList<RobloxBuild> Parse(string text, string channel = "WindowsPlayer")
    {
        ArgumentNullException.ThrowIfNull(text);
        var results = new List<RobloxBuild>();
        foreach (var raw in text.Split(new[] { '\\r', '\\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;

            // Older DeployHistory files call the desktop player simply "Client".
            var isLegacyPlayer = channel.Equals("WindowsPlayer", StringComparison.OrdinalIgnoreCase)
                && line.Contains("Client", StringComparison.OrdinalIgnoreCase)
                && !line.Contains("RccService", StringComparison.OrdinalIgnoreCase);
            if (!isLegacyPlayer && !line.Contains(channel, StringComparison.OrdinalIgnoreCase)) continue;

            var guid = Hash.Match(line);
            if (!guid.Success) continue;

            DateTimeOffset? timestamp = null;
            var dateMatch = Date.Match(line);
            if (dateMatch.Success && DateTimeOffset.TryParse(dateMatch.Value, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal, out var parsed))
                timestamp = parsed;

            var version = Version.Match(line);
            var fileVersion = FileVersion.Match(line);
            var versionText = version.Success
                ? version.Value
                : fileVersion.Success
                    ? string.Join(".", Enumerable.Range(1, 4).Select(index => fileVersion.Groups[index].Value))
                    : timestamp?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "Legacy";

            var git = Git.Match(line);
            results.Add(new RobloxBuild
            {
                Channel = channel,
                Version = versionText,
                VersionGuid = guid.Value,
                GitHash = git.Success ? git.Value : "",
                Timestamp = timestamp,
                RawLine = line
            });
        }

        return results
            .GroupBy(build => build.VersionGuid, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderByDescending(build => build.Timestamp).First())
            .ToArray();
    }
}