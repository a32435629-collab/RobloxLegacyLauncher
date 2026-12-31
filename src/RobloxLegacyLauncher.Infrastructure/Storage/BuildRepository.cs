using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Infrastructure.Storage;

public sealed class BuildRepository(JsonStorage storage, string filePath)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    public async Task<IReadOnlyList<RobloxBuild>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return await storage.ReadAsync<List<RobloxBuild>>(filePath, cancellationToken) ?? []; }
        finally { _gate.Release(); }
    }
    public async Task UpsertAsync(RobloxBuild build, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await storage.ReadAsync<List<RobloxBuild>>(filePath, cancellationToken) ?? [];
            items.RemoveAll(x => x.VersionGuid.Equals(build.VersionGuid, StringComparison.OrdinalIgnoreCase));
            items.Add(build);
            await storage.WriteAsync(filePath, items, cancellationToken);
        }
        finally { _gate.Release(); }
    }
    public async Task RemoveAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var items = await storage.ReadAsync<List<RobloxBuild>>(filePath, cancellationToken) ?? [];
            items.RemoveAll(x => x.VersionGuid.Equals(versionGuid, StringComparison.OrdinalIgnoreCase));
            await storage.WriteAsync(filePath, items, cancellationToken);
        }
        finally { _gate.Release(); }
    }
}