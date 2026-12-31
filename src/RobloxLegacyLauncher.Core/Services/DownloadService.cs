using System.Net;
using System.Net.Http;
using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Networking;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class DownloadService(HttpClient httpClient) : IDownloadService
{
    private readonly HttpRetryPolicy _retry = new(maxRetries: 2, baseDelay: TimeSpan.FromSeconds(1));

    public async Task<string> DownloadAsync(
        BuildPackage package,
        string destinationDirectory,
        IProgress<DownloadProgressInfo>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(package);
        if (string.IsNullOrWhiteSpace(destinationDirectory))
            throw new ArgumentException("Destination directory is required.", nameof(destinationDirectory));

        Directory.CreateDirectory(destinationDirectory);
        var safeName = Path.GetFileName(string.IsNullOrWhiteSpace(package.DestinationFileName)
            ? package.Name : package.DestinationFileName);
        if (string.IsNullOrWhiteSpace(safeName))
            throw new DownloadException("Package filename is invalid.");

        var destination = Path.Combine(destinationDirectory, safeName);
        var temp = destination + ".partial";
        var failures = new List<string>();

        foreach (var mirror in RobloxEndpoints.GetPackageMirrors(package.DownloadUri))
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await _retry.ExecuteAsync(async token =>
                {
                    TryDelete(temp);
                    using var request = new HttpRequestMessage(HttpMethod.Get, mirror)
                    {
                        Version = HttpVersion.Version11,
                        VersionPolicy = HttpVersionPolicy.RequestVersionExact
                    };
                    using var response = await httpClient.SendAsync(
                        request, HttpCompletionOption.ResponseHeadersRead, token);
                    response.EnsureSuccessStatusCode();

                    var total = response.Content.Headers.ContentLength;
                    await using var input = await response.Content.ReadAsStreamAsync(token);
                    await using var output = new FileStream(
                        temp, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

                    var buffer = new byte[81920];
                    long received = 0;
                    int read;
                    while ((read = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), token)) > 0)
                    {
                        await output.WriteAsync(buffer.AsMemory(0, read), token);
                        received += read;
                        progress?.Report(new DownloadProgressInfo(received, total, safeName));
                    }

                    await output.FlushAsync(token);
                    return true;
                }, cancellationToken);

                var downloadedSize = new FileInfo(temp).Length;
                if (package.ExpectedCompressedSize is > 0 &&
                    downloadedSize != package.ExpectedCompressedSize.Value)
                {
                    throw new DownloadException(
                        $"Downloaded size mismatch for '{safeName}'. Expected " +
                        $"{package.ExpectedCompressedSize.Value} bytes, received {downloadedSize} bytes.");
                }

                File.Move(temp, destination, overwrite: true);
                return destination;
            }
            catch (OperationCanceledException)
            {
                TryDelete(temp);
                throw;
            }
            catch (Exception ex)
            {
                TryDelete(temp);
                failures.Add($"{mirror.Host}: {GetExceptionDetails(ex)}");
            }
        }

        throw new DownloadException(
            $"Could not download '{safeName}' from any Roblox CDN mirror. " +
            string.Join(" | ", failures));
    }

    private static string GetExceptionDetails(Exception exception)
    {
        var parts = new List<string>();
        for (var current = exception; current is not null; current = current.InnerException!)
        {
            var message = current.Message.Trim();
            if (message.Length > 0 && (parts.Count == 0 || !parts[^1].Equals(message, StringComparison.Ordinal)))
                parts.Add(message);
        }

        if (exception is HttpRequestException http && http.StatusCode is not null)
            parts.Insert(0, $"HTTP status {(int)http.StatusCode} ({http.StatusCode}).");

        return string.Join(" --> ", parts);
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}