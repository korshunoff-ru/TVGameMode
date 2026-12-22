using TvGameMode.App.Localization;

namespace TvGameMode.App.Tests.Localization;

public sealed class LanguageCatalogTests
{
    private readonly LanguageCatalog _catalog = new();

    [Fact]
    public void Catalog_lists_the_neutral_english_and_the_russian_satellite()
    {
        _catalog.Codes.ShouldBe(["en", "ru"], ignoreOrder: true);
    }

    [Fact]
    public void Languages_are_named_in_their_own_language_with_a_capital_letter()
    {
        _catalog.Options.Select(option => option.Name).ShouldBe(["English", "Русский"], ignoreOrder: true);
    }
}
