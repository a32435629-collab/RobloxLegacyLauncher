using System.Net;
using System.Security.Authentication;
using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Networking;
using RobloxLegacyLauncher.Core.Services;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class DownloadServiceNetworkingTests
{
    [Fact]
    public void DefaultHandler_EnablesModernTlsWithoutDisablingCertificateValidation()
    {
        using var handler = RobloxHttpClient.CreateHandler();

        Assert.Equal(SslProtocols.Tls12 | SslProtocols.Tls13, handler.SslOptions.EnabledSslProtocols);
        Assert.Null(handler.SslOptions.RemoteCertificateValidationCallback);
        Assert.True(handler.UseProxy);
    }

    [Fact]
    public async Task DownloadAsync_RetriesTransientConnectionFailure()
    {
        var handler = new RetryOnceHandler();
        using var client = new HttpClient(handler);
        var service = new DownloadService(client);
        var directory = Path.Combine(Path.GetTempPath(), "RobloxLegacyLauncher.Tests", Guid.NewGuid().ToString("N"));

        try
        {
            var package = new BuildPackage
            {
                Name = "RobloxApp.zip",
                DestinationFileName = "RobloxApp.zip",
                DownloadUri = new Uri("https://setup.rbxcdn.com/test-package.zip"),
                ExpectedCompressedSize = 4
            };

            var path = await service.DownloadAsync(package, directory);

            Assert.Equal(2, handler.RequestCount);
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, await File.ReadAllBytesAsync(path));
            Assert.False(File.Exists(path + ".partial"));
        }
        finally
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class RetryOnceHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            if (RequestCount == 1)
                throw new HttpRequestException("Simulated TLS handshake failure.");

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent([1, 2, 3, 4])
            };
            return Task.FromResult(response);
        }
    }
}
