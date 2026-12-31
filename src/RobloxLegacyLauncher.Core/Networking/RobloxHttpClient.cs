namespace RobloxLegacyLauncher.Core.Networking;

public sealed class RobloxHttpClient : IDisposable
{
    public HttpClient Client { get; }
    public RobloxHttpClient(HttpMessageHandler? handler = null, TimeSpan? timeout = null)
    {
        Client = handler is null ? new HttpClient() : new HttpClient(handler, disposeHandler: true);
        Client.Timeout = timeout ?? TimeSpan.FromMinutes(10);
        Client.DefaultRequestHeaders.UserAgent.ParseAdd("RobloxLegacyLauncher/0.2 (+https://github.com/a32435629-collab/RobloxLegacyLauncher)");
    }
    public void Dispose() => Client.Dispose();
}