namespace RobloxLegacyLauncher.Core.Exceptions;
public sealed class BuildNotFoundException : Exception
{
    public BuildNotFoundException(string message) : base(message) { }
    public BuildNotFoundException(string message, Exception innerException) : base(message, innerException) { }
}