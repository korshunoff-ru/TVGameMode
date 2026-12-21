using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class DisplayResolutionTests
{
    [Fact]
    public void Resolution_text_is_parsed_and_formatted_back()
    {
        var isParsed = DisplayResolution.TryParse("3840x2160", out var resolution);

        isParsed.ShouldBeTrue();
        (resolution.Width, resolution.Height).ShouldBe((3840, 2160));
        resolution.ToString().ShouldBe("3840x2160");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("3840")]
    [InlineData("3840x")]
    [InlineData("0x2160")]
    [InlineData("-1x10")]
    [InlineData("axb")]
    [InlineData("1x2x3")]
    public void Malformed_resolution_is_rejected(string? candidate) =>
        DisplayResolution.TryParse(candidate, out _).ShouldBeFalse();
}
