using System.Globalization;
using NSubstitute;
using TvGameMode.App.Localization;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Localization;

public sealed class LanguageBootstrapperTests
{
    private readonly CoordinatorFixture _fixture = new();
    private readonly IUiCulture _uiCulture = Substitute.For<IUiCulture>();
    private readonly ILocalizedResources _resources = Substitute.For<ILocalizedResources>();
    private readonly LanguageBootstrapper _bootstrapper;

    public LanguageBootstrapperTests()
    {
        var resolver = new LanguageResolver(new LanguageCatalog());
        _bootstrapper = new LanguageBootstrapper(resolver, new LanguageApplier(_uiCulture, _resources), _fixture.Store);
    }

    [Fact]
    public async Task First_start_takes_the_language_of_the_system_and_saves_it()
    {
        await _bootstrapper.StartAsync(CancellationToken.None);

        _uiCulture.Received(1).Use(Arg.Is<CultureInfo>(culture => culture.Name == "ru"));
        _fixture.Store.Current.App.Language.ShouldBe("ru");
    }

    [Fact]
    public async Task Texts_are_loaded_for_the_chosen_language_on_start()
    {
        await _bootstrapper.StartAsync(CancellationToken.None);

        _resources.Received(1).Reload();
    }

    [Fact]
    public async Task Language_chosen_by_the_user_is_used_instead_of_the_system_one()
    {
        SetLanguage("en");

        await _bootstrapper.StartAsync(CancellationToken.None);

        _uiCulture.Received(1).Use(Arg.Is<CultureInfo>(culture => culture.Name == "en"));
        _fixture.Store.Current.App.Language.ShouldBe("en");
    }

    [Fact]
    public async Task Language_chosen_by_the_user_is_not_saved_again()
    {
        SetLanguage("en");
        var changes = 0;
        _fixture.Store.SettingsChanged += (_, _) => changes++;

        await _bootstrapper.StartAsync(CancellationToken.None);

        changes.ShouldBe(0);
    }

    [Fact]
    public async Task Language_that_is_no_longer_available_is_replaced_by_the_resolved_one()
    {
        SetLanguage("de");

        await _bootstrapper.StartAsync(CancellationToken.None);

        _fixture.Store.Current.App.Language.ShouldBe("ru");
    }

    private void SetLanguage(string language) =>
        _fixture.Store.Current = _fixture.Store.Current with { App = _fixture.Store.Current.App with { Language = language } };
}
