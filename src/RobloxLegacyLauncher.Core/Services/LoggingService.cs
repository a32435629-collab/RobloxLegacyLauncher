namespace RobloxLegacyLauncher.Core.Services;

public sealed class LoggingService
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    public LoggingService(string? directory = null)
    {
        directory ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RobloxLegacyLauncher", "Logs");
        Directory.CreateDirectory(directory);
        _filePath = Path.Combine(directory, $"launcher-{DateTime.Now:yyyyMMdd}.log");
    }
    public Task InfoAsync(string message, CancellationToken ct = default) => WriteAsync("INFO", message, ct);
    public Task WarnAsync(string message, CancellationToken ct = default) => WriteAsync("WARN", message, ct);
    public Task ErrorAsync(string message, Exception? exception = null, CancellationToken ct = default) => WriteAsync("ERROR", exception is null ? message : $"{message}{Environment.NewLine}{exception}", ct);
    private async Task WriteAsync(string level, string message, CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try { await File.AppendAllTextAsync(_filePath, $"[{DateTimeOffset.Now:O}] [{level}] {message}{Environment.NewLine}", ct); }
        finally { _gate.Release(); }
    }
}