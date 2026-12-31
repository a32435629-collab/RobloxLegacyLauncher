using RobloxLegacyLauncher.Infrastructure.Storage;

namespace RobloxLegacyLauncher.Infrastructure.Tests;

public sealed class JsonStorageTests
{
    [Fact]
    public async Task WritesAndReadsObject()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var path = Path.Combine(dir, "data.json");
        try
        {
            var storage = new JsonStorage();
            await storage.WriteAsync(path, new Sample("hello"));
            var value = await storage.ReadAsync<Sample>(path);
            Assert.Equal("hello", value?.Value);
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }
    private sealed record Sample(string Value);
}