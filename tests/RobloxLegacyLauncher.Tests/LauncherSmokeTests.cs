using RobloxLegacyLauncher.Infrastructure.DependencyInjection;

namespace RobloxLegacyLauncher.Tests;

public sealed class LauncherSmokeTests
{
    [Fact]
    public void ServiceGraphCreatesRequiredLocalDirectories()
    {
        var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        try
        {
            var services = ServiceRegistration.Create(dataDirectory: root);
            Assert.NotNull(services.BuildFinder);
            Assert.True(Directory.Exists(services.Paths.Builds));
            Assert.True(Directory.Exists(services.Paths.Downloads));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }
}