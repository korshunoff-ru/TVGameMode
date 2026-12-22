using System.Globalization;
using NSubstitute;
using TvGameMode.App.Localization;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Shell;

public sealed class LanguageViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Options_are_the_available_languages_named_in_their_own_language()
    {
        _fixture.Language.Options.Select(option => option.Name).ShouldBe(["English", "Русский"], ignoreOrder: true);
    }

    [Fact]
    public void Options_do_not_contain_a_system_default_entry()
    {
        _fixture.Language.Options.Select(option => option.Id).ShouldBe(["en", "ru"], ignoreOrder: true);
    }

    [Fact]
    public void Chosen_language_is_shown_as_selected()
    {
        SetLanguage("en");

        _fixture.Language.SelectedId.ShouldBe("en");
    }

    [Fact]
    public void Language_that_is_not_available_is_shown_as_the_language_of_the_system()
    {
        SetLanguage("de");

        _fixture.Language.SelectedId.ShouldBe("ru");
    }

    [Fact]
    public async Task Choosing_a_language_applies_it_without_restarting_the_app()
    {
        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        _fixture.UiCulture.Received(1).Use(Arg.Is<CultureInfo>(culture => culture.Name == "en"));
        _fixture.LocalizedResources.Received(1).Reload();
        _fixture.Coordinator.Store.Current.App.Language.ShouldBe("en");
    }

    [Fact]
    public async Task Bindings_are_refreshed_after_the_new_language_is_saved_and_again_after_the_devices_are_requeried()
    {
        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        _fixture.Bindings.Received(2).RefreshAll();
    }

    [Fact]
    public async Task View_models_that_keep_ready_made_texts_are_told_about_the_new_language()
    {
        var aware = Substitute.For<ILanguageAware>();
        _fixture.LanguageAware.Add(aware);

        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        aware.Received(1).OnLanguageChanged();
    }

    [Fact]
    public async Task Device_names_are_requeried_after_the_language_changes()
    {
        var changes = 0;
        _fixture.Catalog.Changed += (_, _) => changes++;

        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        changes.ShouldBe(1);
    }

    [Fact]
    public void Selecting_the_current_language_changes_nothing()
    {
        SetLanguage("ru");

        _fixture.Language.SelectedId = "ru";

        _fixture.UiCulture.DidNotReceive().Use(Arg.Any<CultureInfo>());
    }

    [Fact]
    public async Task Selected_language_is_announced_after_the_change()
    {
        var announced = new List<string?>();
        _fixture.Language.PropertyChanged += (_, args) => announced.Add(args.PropertyName);

        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        announced.ShouldContain("SelectedId");
    }

    [Fact]
    public async Task Other_settings_are_kept_when_the_language_changes()
    {
        var before = _fixture.Coordinator.Store.Current;

        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        _fixture.Coordinator.Store.Current.ShouldBe(before with { App = before.App with { Language = "en" } });
    }

    private void SetLanguage(string language) =>
        _fixture.Coordinator.Store.Current = _fixture.Coordinator.Store.Current with
        {
            App = _fixture.Coordinator.Store.Current.App with { Language = language },
        };
}
