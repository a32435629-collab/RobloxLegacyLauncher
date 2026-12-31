namespace RobloxLegacyLauncher.Infrastructure.FileSystem;

public sealed class DirectoryManager(PathProvider paths)
{
    public void EnsureCreated()
    {
        foreach (var path in new[] { paths.Root, paths.Builds, paths.Downloads, paths.Cache, paths.Logs, paths.Manifests })
            Directory.CreateDirectory(path);
    }
    public long GetDirectorySize(string directory)
    {
        if (!Directory.Exists(directory)) return 0;
        return new DirectoryInfo(directory).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
    }
    public void ClearDirectory(string directory)
    {
        if (!Directory.Exists(directory)) return;
        foreach (var file in Directory.EnumerateFiles(directory)) File.Delete(file);
        foreach (var child in Directory.EnumerateDirectories(directory)) Directory.Delete(child, true);
    }
}