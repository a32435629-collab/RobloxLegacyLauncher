namespace RobloxLegacyLauncher.Infrastructure.FileSystem;

public sealed class FileSystemService
{
    public bool FileExists(string path) => File.Exists(path);
    public bool DirectoryExists(string path) => Directory.Exists(path);
    public void EnsureDirectory(string path) => Directory.CreateDirectory(path);
    public async Task CopyAsync(string source, string destination, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        await using var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
        await using var output = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);
        await input.CopyToAsync(output, cancellationToken);
    }
    public void Move(string source, string destination)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destination))!);
        File.Move(source, destination, true);
    }
    public void DeleteFileIfExists(string path) { if (File.Exists(path)) File.Delete(path); }
}