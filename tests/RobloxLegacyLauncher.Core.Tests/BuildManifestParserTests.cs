using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class BuildManifestParserTests
{
    [Fact]
    public void ParsesSchemaAndFourLinePackageEntries()
    {
        const string manifest = """
            v0
            RobloxApp.zip
            d41d8cd98f00b204e9800998ecf8427e
            12345
            67890
            shaders.zip
            900150983cd24fb0d6963f7d28e17f72
            456
            789
            """;

        var parsed = new BuildManifestParser().Parse(manifest, "f4ef37727acd4f8a");

        Assert.Equal("v0", parsed.SchemaVersion);
        Assert.Equal(2, parsed.Files.Count);
        Assert.Equal("RobloxApp.zip", parsed.Files[0].Name);
        Assert.Equal("d41d8cd98f00b204e9800998ecf8427e", parsed.Files[0].Md5);
        Assert.Equal(12345, parsed.Files[0].CompressedSize);
        Assert.Equal(67890, parsed.Files[0].DecompressedSize);
        Assert.Equal("https://setup.rbxcdn.com/version-f4ef37727acd4f8a-RobloxApp.zip", parsed.Files[0].Uri.AbsoluteUri);
    }

    [Fact]
    public void RejectsManifestWithoutValidPackages()
    {
        Assert.Throws<FormatException>(() =>
            new BuildManifestParser().Parse("v0\nnot-a-package\nnot-a-hash\nx\ny", "build-id"));
    }
}