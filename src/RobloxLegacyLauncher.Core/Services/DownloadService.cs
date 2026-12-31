using System.Net.Http;
using RobloxLegacyLauncher.Core.Exceptions;
using RobloxLegacyLauncher.Core.Interfaces;
using RobloxLegacyLauncher.Core.Models;

namespace RobloxLegacyLauncher.Core.Services;

public sealed class DownloadService(HttpClient httpClient) : IDownloadService
{
    public async Task<string> DownloadAsync(BuildPackage package, string destinationDirectory, IProgress<DownloadProgressInfo>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(package);
        if (string.IsNullOrWhiteSpace(destinationDirectory)) throw new ArgumentException("Destination directory is required.", nameof(destinationDirectory));
        Directory.CreateDirectory(destinationDirectory);
        var safeName = Path.GetFileName(string.IsNullOrWhiteSpace(package.DestinationFileName) ? package.Name : package.DestinationFileName);
        if (string.IsNullOrWhiteSpace(safeName)) throw new DownloadException("Package filename is invalid.");
        var destination = Path.Combine(destinationDirectory, safeName);
        var temp = destination + ".partial";
        try
        {
            using var response = await httpClient.GetAsync(package.DownloadUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();
            var total = response.Content.Headers.ContentLength;
            await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var output = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
            var buffer = new byte[81920]; long received = 0; int read;
            while ((read = await input.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                received += read;
                progress?.Report(new DownloadProgressInfo(received, total, safeName));
            }
            await output.FlushAsync(cancellationToken);
            output.Close();
            if (package.ExpectedCompressedSize is > 0 && new FileInfo(temp).Length != package.ExpectedCompressedSize.Value)
                throw new DownloadException($"Downloaded size mismatch for '{safeName}'. Expected {package.ExpectedCompressedSize.Value} bytes, received {new FileInfo(temp).Length} bytes.");
            File.Move(temp, destination, true);
            return destination;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            throw new DownloadException($"Failed to download '{safeName}': {ex.Message}", ex);
        }
        catch
        {
            try { if (File.Exists(temp)) File.Delete(temp); } catch { }
            throw;
        }
    }
}