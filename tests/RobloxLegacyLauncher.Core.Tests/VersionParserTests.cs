using RobloxLegacyLauncher.Core.Parsing;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class VersionParserTests
{
    [Theory]
    [InlineData("0.611.0.6110429", "0.611.0.6110429")]
    [InlineData("build 1.2.3.4 abcdefabcdefabcdefabcdefabcdefab", "1.2.3.4")]
    public void ExtractsVersion(string input, string expected)
        => Assert.Equal(expected, new VersionParser().Parse(input)?.Version);
    
    [Fact]
    public void ReturnsNullForInvalidInput() => Assert.Null(new VersionParser().Parse("not a version"));
}