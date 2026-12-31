namespace RobloxLegacyLauncher.Core.Models;

public sealed record DownloadProgressInfo(long BytesReceived, long? TotalBytes, string FileName)
{
    public double? Percentage => TotalBytes is > 0 ? Math.Clamp(BytesReceived * 100d / TotalBytes.Value, 0, 100) : null;
}