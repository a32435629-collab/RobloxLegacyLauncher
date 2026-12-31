using System.Net.Http;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Networking;
using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class DeployHistoryService(HttpClient httpClient, DeployHistoryParser parser) : IDeployHistoryService
{
    public async Task<string> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(RobloxEndpoints.DeployHistory, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(string channel = "WindowsPlayer", CancellationToken cancellationToken = default)
        => parser.Parse(await GetHistoryAsync(cancellationToken), channel);
}