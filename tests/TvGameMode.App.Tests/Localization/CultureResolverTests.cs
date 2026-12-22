using System.Globalization;
using TvGameMode.App.Localization;

namespace TvGameMode.App.Tests.Localization;

public sealed class CultureResolverTests
{
    private static readonly string[] Available = ["en", "ru"];

    [Fact]
    public void Explicit_language_wins_over_the_system_language()
    {
        var culture = CultureResolver.Resolve("ru", Available, CultureInfo.GetCultureInfo("en-US"));

        culture.Name.ShouldBe("ru");
    }

    [Fact]
    public void System_language_is_used_when_it_is_available()
    {
        var culture = CultureResolver.Resolve("system", Available, CultureInfo.GetCultureInfo("ru-RU"));

        culture.Name.ShouldBe("ru");
    }

    [Fact]
    public void Regional_system_language_falls_back_to_its_parent_language()
    {
        var culture = CultureResolver.Resolve("system", Available, CultureInfo.GetCultureInfo("en-GB"));

        culture.Name.ShouldBe("en");
    }

    [Fact]
    public void Unsupported_system_language_falls_back_to_english()
    {
        var culture = CultureResolver.Resolve("system", Available, CultureInfo.GetCultureInfo("de-DE"));

        culture.Name.ShouldBe("en");
    }

    [Fact]
    public void Unavailable_explicit_language_is_treated_as_the_system_language()
    {
        var culture = CultureResolver.Resolve("de", Available, CultureInfo.GetCultureInfo("ru-RU"));

        culture.Name.ShouldBe("ru");
    }

    [Fact]
    public void Unknown_language_code_is_treated_as_the_system_language()
    {
        var culture = CultureResolver.Resolve("not-a-language", Available, CultureInfo.GetCultureInfo("ru-RU"));

        culture.Name.ShouldBe("ru");
    }

    [Fact]
    public void Language_codes_are_matched_regardless_of_case()
    {
        var culture = CultureResolver.Resolve("RU", Available, CultureInfo.GetCultureInfo("en-US"));

        culture.Name.ShouldBe("ru");
    }
}
