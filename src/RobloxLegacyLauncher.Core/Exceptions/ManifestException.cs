namespace RobloxLegacyLauncher.Core.Exceptions;
public sealed class ManifestException : Exception
{
    public ManifestException(string message, Exception? innerException = null) : base(message, innerException) { }
}