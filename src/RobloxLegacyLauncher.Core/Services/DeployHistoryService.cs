using System.Net.Http;
using System.Text.Json;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class DeployHistoryService(HttpClient httpClient, DeployHistoryParser parser) : IDeployHistoryService
{
    private const string LatestPlayerEndpoint = "https://clientsettingscdn.roblox.com/v2/client-version/WindowsPlayer";
    private const string CommunityPlayerCsv = "https://raw.githubusercontent.com/CedarCoder1/Roblox-Versions-Archive/main/csv/WinPlayer.csv";

    private static readonly string[] HistorySources =
    [
        "https://setup.rbxcdn.com/DeployHistory.txt",
        "https://setup-ak.rbxcdn.com/DeployHistory.txt",
        "https://setup-cfly.rbxcdn.com/DeployHistory.txt",
        "https://roblox-setup.cachefly.net/DeployHistory.txt",
        "https://setup-rbxcdn.github.io/DeployHistory.txt"
    ];

    public async Task<string> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        var histories = new List<string>();
        var failures = new List<string>();
        foreach (var source in HistorySources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                using var response = await httpClient.GetAsync(source, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    failures.Add($"{source}: HTTP {(int)response.StatusCode}");
                    continue;
                }
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                if (!string.IsNullOrWhiteSpace(body)) histories.Add(body);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception ex) { failures.Add($"{source}: {ex.Message}"); }
        }

        if (histories.Count == 0)
            throw new HttpRequestException("Could not retrieve Roblox deployment history from any configured source. " + string.Join(" | ", failures));
        return string.Join(Environment.NewLine, histories);
    }

    public async Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(string channel = "WindowsPlayer", CancellationToken cancellationToken = default)
    {
        var combined = parser.Parse(await GetHistoryAsync(cancellationToken), channel).ToList();
        if (channel.Equals("WindowsPlayer", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var latestJson = await httpClient.GetStringAsync(LatestPlayerEndpoint, cancellationToken);
                using var document = JsonDocument.Parse(latestJson);
                var root = document.RootElement;
                if (root.TryGetProperty("clientVersionUpload", out var uploadElement)
                    && root.TryGetProperty("version", out var versionElement))
                {
                    var upload = uploadElement.GetString() ?? string.Empty;
                    if (upload.StartsWith("version-", StringComparison.OrdinalIgnoreCase))
                    {
                        var guid = upload["version-".Length..];
                        if (guid.Length >= 14 && guid.All(Uri.IsHexDigit))
                            combined.Add(new RobloxBuild { Channel = "WindowsPlayer", Version = versionElement.GetString() ?? "Latest", VersionGuid = guid, RawLine = "Live ClientSettings API: " + latestJson });
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception ex) when (ex is HttpRequestException or JsonException) { /* History remains useful when live lookup is unavailable. */ }
        }
        if (channel.Equals("WindowsPlayer", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                var csv = await httpClient.GetStringAsync(CommunityPlayerCsv, cancellationToken);
                combined.AddRange(ParseCommunityArchive(csv));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (HttpRequestException) { /* Community archive is supplemental; official history remains usable. */ }
        }

        return combined
            .GroupBy(build => build.VersionGuid, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderByDescending(build => build.Timestamp).First())
            .OrderByDescending(build => build.RawLine.StartsWith("Live ClientSettings API:", StringComparison.Ordinal))
            .ThenByDescending(build => build.Timestamp)
            .ThenByDescending(build => build.Version, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static IEnumerable<RobloxBuild> ParseCommunityArchive(string csv)
    {
        foreach (var line in csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            // The first three CSV columns are stable and contain no quoted commas.
            var fields = line.Split(',', 4);
            if (fields.Length < 3 || !fields[0].StartsWith("version-", StringComparison.OrdinalIgnoreCase))
                continue;

            var guid = fields[0]["version-".Length..].Trim();
            if (guid.Length < 14 || !guid.All(Uri.IsHexDigit))
                continue;

            DateTimeOffset? timestamp = null;
            if (DateTimeOffset.TryParseExact(fields[2].Trim(),
                    new[] { "d/M/yyyy", "dd/MM/yyyy", "d/M/yy", "dd/MM/yy" },
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.AssumeUniversal, out var parsed))
                timestamp = parsed;

            yield return new RobloxBuild
            {
                Channel = "WindowsPlayer",
                Version = fields[1].Trim(),
                VersionGuid = guid,
                Timestamp = timestamp,
                RawLine = "Community archive CSV: " + line
            };
        }
    }
}