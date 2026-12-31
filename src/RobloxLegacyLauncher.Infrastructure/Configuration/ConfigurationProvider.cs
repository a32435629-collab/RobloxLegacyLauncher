using System.Text.Json;

namespace RobloxLegacyLauncher.Infrastructure.Configuration;

public sealed class ConfigurationProvider
{
    private readonly string _path;
    public ConfigurationProvider(string? path = null)
    {
        _path = path ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher", "appsettings.json");
    }
    public async Task<AppConfiguration> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path)) return new AppConfiguration();
        await using var stream = File.OpenRead(_path);
        return await JsonSerializer.DeserializeAsync<AppConfiguration>(stream, cancellationToken: cancellationToken) ?? new AppConfiguration();
    }
    public async Task SaveAsync(AppConfiguration configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var directory = Path.GetDirectoryName(Path.GetFullPath(_path))!;
        Directory.CreateDirectory(directory);
        var temp = _path + ".tmp";
        await using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true))
            await JsonSerializer.SerializeAsync(stream, configuration, new JsonSerializerOptions { WriteIndented = true }, cancellationToken);
        File.Move(temp, _path, true);
    }
}