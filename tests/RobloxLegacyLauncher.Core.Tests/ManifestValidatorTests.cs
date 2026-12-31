using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Validation;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class ManifestValidatorTests
{
    [Fact]
    public void AcceptsHttpsManifestEntries()
    {
        var manifest = new BuildManifest
        {
            Version = "f4ef37727acd4f8a",
            Files = [new BuildFile { Name = "RobloxApp.zip", Uri = new Uri("https://setup.rbxcdn.com/f4ef37727acd4f8a-RobloxApp.zip") }]
        };
        Assert.True(new ManifestValidator().IsValid(manifest));
    }

    [Fact]
    public void RejectsPathTraversal()
    {
        var manifest = new BuildManifest
        {
            Version = "f4ef37727acd4f8a",
            Files = [new BuildFile { Name = "..\\evil.exe", Uri = new Uri("https://example.com/evil.exe") }]
        };
        Assert.False(new ManifestValidator().IsValid(manifest));
    }
}