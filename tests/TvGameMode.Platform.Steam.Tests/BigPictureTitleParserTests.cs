using TvGameMode.Platform.Steam;

namespace TvGameMode.Platform.Steam.Tests;

public sealed class BigPictureTitleParserTests
{
    [Fact]
    public void Title_is_read_from_a_json_style_localization_file()
    {
        const string File = """webpackJsonp([1],{"SP_WindowTitle_Library":"Library","SP_WindowTitle_BigPicture":"Steam Big Picture Mode","Other":"x"})""";

        BigPictureTitleParser.Parse(File).ShouldBe("Steam Big Picture Mode");
    }

    [Fact]
    public void Localized_title_with_unicode_escapes_is_decoded()
    {
        const string File = """{"SP_WindowTitle_BigPicture":"Режим Big Picture"}""";

        BigPictureTitleParser.Parse(File).ShouldBe("Режим Big Picture");
    }

    [Fact]
    public void Title_with_escaped_quotes_is_kept_whole()
    {
        const string File = """{"SP_WindowTitle_BigPicture":"Big \"Picture\" Mode"}""";

        BigPictureTitleParser.Parse(File).ShouldBe("Big \"Picture\" Mode");
    }

    [Fact]
    public void Spaces_around_the_separator_are_allowed()
    {
        const string File = """{ "SP_WindowTitle_BigPicture" : "Big Picture" }""";

        BigPictureTitleParser.Parse(File).ShouldBe("Big Picture");
    }

    [Theory]
    [InlineData("Режим Big Picture", "Режим Big Picture", true)]
    [InlineData("Steam", "Режим Big Picture", false)]
    [InlineData("Режим Big Picture", "Steam Big Picture Mode", false)]
    [InlineData("Steam Big Picture Mode", null, true)]
    [InlineData("Режим Big Picture", null, true)]
    [InlineData("Steam", null, false)]
    [InlineData("Some Game", null, false)]
    public void Window_title_is_matched_against_the_localized_title_or_the_fallback_marker(string windowTitle, string? localized, bool expected)
    {
        BigPictureTitleMatcher.Matches(windowTitle, localized).ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("""{"SP_WindowTitle_Library":"Library"}""")]
    [InlineData("""{"SP_WindowTitle_BigPicture":""}""")]
    public void Missing_or_empty_title_is_reported_as_unknown(string content)
    {
        BigPictureTitleParser.Parse(content).ShouldBeNull();
    }
}
