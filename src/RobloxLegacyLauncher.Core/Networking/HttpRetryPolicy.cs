namespace RobloxLegacyLauncher.Core.Networking;

public sealed class HttpRetryPolicy(int maxRetries = 3, TimeSpan? baseDelay = null)
{
    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        var delay = baseDelay ?? TimeSpan.FromMilliseconds(500);
        for (var attempt = 0; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try { return await operation(cancellationToken); }
            catch (HttpRequestException) when (attempt < Math.Max(0, maxRetries))
            { await Task.Delay(delay, cancellationToken); delay = TimeSpan.FromMilliseconds(Math.Min(delay.TotalMilliseconds * 2, 8000)); }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested && attempt < Math.Max(0, maxRetries))
            { await Task.Delay(delay, cancellationToken); delay = TimeSpan.FromMilliseconds(Math.Min(delay.TotalMilliseconds * 2, 8000)); }
        }
    }
}