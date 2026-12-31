using System.Text.Json;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class LocalStorageService : ILocalStorageService
{
    private readonly string _root;
    private readonly string _buildsFile;
    private readonly string _settingsFile;
    private readonly JsonSerializerOptions _json = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public LocalStorageService(string? rootDirectory = null)
    {
        _root = rootDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher");
        Directory.CreateDirectory(_root);
        _buildsFile = Path.Combine(_root, "builds.json");
        _settingsFile = Path.Combine(_root, "settings.json");
    }

    public async Task<IReadOnlyList<RobloxBuild>> GetBuildsAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_buildsFile)) return Array.Empty<RobloxBuild>();
        await using var stream = File.OpenRead(_buildsFile);
        return await JsonSerializer.DeserializeAsync<List<RobloxBuild>>(stream, _json, cancellationToken) ?? [];
    }

    public async Task SaveBuildAsync(RobloxBuild build, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(build);
        var builds = (await GetBuildsAsync(cancellationToken)).Where(x => !x.VersionGuid.Equals(build.VersionGuid, StringComparison.OrdinalIgnoreCase)).Append(build).ToList();
        await WriteAtomicAsync(_buildsFile, builds, cancellationToken);
    }

    public async Task RemoveBuildAsync(string versionGuid, CancellationToken cancellationToken = default)
    {
        var builds = (await GetBuildsAsync(cancellationToken)).Where(x => !x.VersionGuid.Equals(versionGuid, StringComparison.OrdinalIgnoreCase)).ToList();
        await WriteAtomicAsync(_buildsFile, builds, cancellationToken);
    }

    public async Task<LauncherSettings> LoadSettingsAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_settingsFile)) { var defaults = new LauncherSettings { DataDirectory = _root }; defaults.Normalize(); return defaults; }
        await using var stream = File.OpenRead(_settingsFile);
        var settings = await JsonSerializer.DeserializeAsync<LauncherSettings>(stream, _json, cancellationToken) ?? new LauncherSettings();
        settings.Normalize();
        return settings;
    }

    public Task SaveSettingsAsync(LauncherSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings.Normalize();
        return WriteAtomicAsync(_settingsFile, settings, cancellationToken);
    }

    private async Task WriteAtomicAsync<T>(string path, T value, CancellationToken ct)
    {
        var temp = path + ".tmp";
        await using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true))
            await JsonSerializer.SerializeAsync(stream, value, _json, ct);
        File.Move(temp, path, true);
    }
}