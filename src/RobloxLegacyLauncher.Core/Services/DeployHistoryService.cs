using System.Net.Http;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class DeployHistoryService(HttpClient httpClient, DeployHistoryParser parser) : IDeployHistoryService
{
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
        var combined = parser.Parse(await GetHistoryAsync(cancellationToken), channel);
        return combined
            .GroupBy(build => build.VersionGuid, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderByDescending(build => build.Timestamp).First())
            .OrderByDescending(build => build.Timestamp)
            .ThenByDescending(build => build.Version, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}