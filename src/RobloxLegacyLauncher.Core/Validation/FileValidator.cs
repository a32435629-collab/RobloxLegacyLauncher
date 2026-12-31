namespace RobloxLegacyLauncher.Core.Validation;

public sealed class FileValidator
{
    public bool ExistsAndNotEmpty(string path) => File.Exists(path) && new FileInfo(path).Length > 0;
    public bool IsSafeFileName(string name) => !string.IsNullOrWhiteSpace(name) && name == Path.GetFileName(name) && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
}