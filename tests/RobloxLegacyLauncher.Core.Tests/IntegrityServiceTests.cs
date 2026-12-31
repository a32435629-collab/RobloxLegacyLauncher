using RobloxLegacyLauncher.Core.Services;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class IntegrityServiceTests
{
    [Fact]
    public async Task ComputesKnownSha256()
    {
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, "abc");
            var hash = await new IntegrityService().ComputeSha256Async(path);
            Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", hash);
            Assert.True(await new IntegrityService().VerifySha256Async(path, hash));
        }
        finally { File.Delete(path); }
    }
}