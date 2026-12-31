namespace RobloxLegacyLauncher.Core.Exceptions;
public sealed class DownloadException : Exception
{
    public DownloadException(string message, Exception? innerException = null) : base(message, innerException) { }
}