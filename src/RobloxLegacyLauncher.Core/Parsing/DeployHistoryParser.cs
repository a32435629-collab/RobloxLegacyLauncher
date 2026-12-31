using System.Globalization;
using System.Text.RegularExpressions;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Parsing;

public sealed class DeployHistoryParser
{
    private static readonly Regex Hash = new(@"(?i)\b[0-9a-f]{16,32}\b", RegexOptions.Compiled);
    private static readonly Regex Git = new(@"(?i)\b[0-9a-f]{40}\b", RegexOptions.Compiled);
    private static readonly Regex Version = new(@"\b\d+\.\d+\.\d+\.\d+\b", RegexOptions.Compiled);

    public IReadOnlyList<RobloxBuild> Parse(string text, string channel = "WindowsPlayer")
    {
        ArgumentNullException.ThrowIfNull(text);
        var results = new List<RobloxBuild>();
        foreach (var raw in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var line = raw.Trim();
            if (line.Length == 0 || !line.Contains(channel, StringComparison.OrdinalIgnoreCase)) continue;
            var guid = Hash.Match(line);
            var version = Version.Match(line);
            if (!guid.Success || !version.Success) continue;
            var git = Git.Match(line);
            DateTimeOffset? timestamp = null;
            var dateMatch = Regex.Match(line, @"\d{1,2}/\d{1,2}/\d{4}\s+\d{1,2}:\d{2}:\d{2}\s+[AP]M", RegexOptions.IgnoreCase);
            if (dateMatch.Success && DateTimeOffset.TryParse(dateMatch.Value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var parsed)) timestamp = parsed;
            results.Add(new RobloxBuild { Channel = channel, Version = version.Value, VersionGuid = guid.Value, GitHash = git.Success ? git.Value : "", Timestamp = timestamp, RawLine = line });
        }
        return results.GroupBy(x => x.VersionGuid, StringComparer.OrdinalIgnoreCase).Select(x => x.First()).ToArray();
    }
}