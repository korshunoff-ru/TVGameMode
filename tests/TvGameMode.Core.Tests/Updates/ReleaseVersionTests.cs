using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Tests.Updates;

public sealed class ReleaseVersionTests
{
    [Theory]
    [InlineData("v0.2.0", "0.1.9")]
    [InlineData("1.0.0", "1.0.0-alpha.1")]
    [InlineData("0.1.0-alpha.10", "0.1.0-alpha.2")]
    [InlineData("0.1.0-beta", "0.1.0-alpha.9")]
    [InlineData("0.1.0-alpha.1", "0.1.0-alpha")]
    public void First_version_is_newer(string newer, string older)
    {
        (Parse(newer) > Parse(older)).ShouldBeTrue();
        (Parse(older) > Parse(newer)).ShouldBeFalse();
    }

    [Fact]
    public void Tag_prefix_and_build_metadata_do_not_matter()
    {
        Parse("v0.1.0-alpha.2+4458fb4c").ShouldBe(Parse("0.1.0-alpha.2"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("latest")]
    public void Text_that_is_not_a_version_is_rejected(string? text) => ReleaseVersion.Parse(text).ShouldBeNull();

    private static ReleaseVersion Parse(string text) => ReleaseVersion.Parse(text)!;
}
