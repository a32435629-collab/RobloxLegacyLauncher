using RobloxLegacyLauncher.Core.Models;
using RobloxLegacyLauncher.Core.Validation;

namespace RobloxLegacyLauncher.Core.Tests;

public sealed class BuildValidatorTests
{
    [Fact]
    public void AcceptsWellFormedBuild()
    {
        var build = new RobloxBuild { Version = "0.611.0.6110429", VersionGuid = "f4ef37727acd4f8a", Channel = "WindowsPlayer" };
        Assert.True(new BuildValidator().IsValid(build));
    }
    [Fact]
    public void RejectsMalformedBuild() => Assert.False(new BuildValidator().IsValid(new RobloxBuild()));
}