using RobloxLegacyLauncher.Infrastructure.FileSystem;

namespace RobloxLegacyLauncher.Infrastructure.Tests;

public sealed class FileSystemServiceTests
{
    [Fact]
    public void CreatesDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try { new FileSystemService().EnsureDirectory(path); Assert.True(Directory.Exists(path)); }
        finally { if (Directory.Exists(path)) Directory.Delete(path, true); }
    }
}