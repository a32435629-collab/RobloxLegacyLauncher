using System.Net;
using System.Net.Security;
using System.Security.Authentication;

namespace RobloxLegacyLauncher.Core.Networking;

public sealed class RobloxHttpClient : IDisposable
{
    public HttpClient Client { get; }

    public RobloxHttpClient(HttpMessageHandler? handler = null, TimeSpan? timeout = null)
    {
        handler ??= CreateHandler();
        Client = new HttpClient(handler, disposeHandler: true)
        {
            Timeout = timeout ?? TimeSpan.FromMinutes(10)
        };
        Client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "RobloxLegacyLauncher/0.2 (+https://github.com/a32435629-collab/RobloxLegacyLauncher)");
    }

    public static SocketsHttpHandler CreateHandler() => new()
    {
        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
        ConnectTimeout = TimeSpan.FromSeconds(30),
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
        MaxConnectionsPerServer = 8,
        UseProxy = true,
        SslOptions = new SslClientAuthenticationOptions
        {
            EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
            // Keep the platform certificate-chain and hostname validation enabled.
        }
    };

    public void Dispose() => Client.Dispose();
}