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
        ConnectTimeout = TimeSpan.FromSeconds(45),
        PooledConnectionLifetime = TimeSpan.FromMinutes(2),
        PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1),
        MaxConnectionsPerServer = 2,
        UseProxy = true,
        SslOptions = new SslClientAuthenticationOptions
        {
            // TLS 1.2 is broadly supported by Roblox's CDN mirrors and Windows hosts.
            EnabledSslProtocols = SslProtocols.Tls12
            // Keep platform certificate-chain and hostname validation enabled.
        }
    };

    public void Dispose() => Client.Dispose();
}