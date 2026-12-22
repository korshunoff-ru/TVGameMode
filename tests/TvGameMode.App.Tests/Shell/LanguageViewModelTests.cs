using NSubstitute;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Shell;

public sealed class LanguageViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void System_default_comes_first_followed_by_the_available_languages()
    {
        _fixture.Language.Options.Select(option => option.Id).ShouldBe(["system", "en", "ru"]);
    }

    [Fact]
    public void Language_follows_the_system_until_the_user_chooses_one()
    {
        _fixture.Language.SelectedId.ShouldBe("system");
    }

    [Fact]
    public void Language_that_is_not_available_is_shown_as_the_system_default()
    {
        _fixture.Coordinator.Store.Current = _fixture.Coordinator.Store.Current with
        {
            App = _fixture.Coordinator.Store.Current.App with { Language = "de" },
        };

        _fixture.Language.SelectedId.ShouldBe("system");
    }

    [Fact]
    public async Task Choosing_a_language_saves_it_and_restarts_the_app()
    {
        await _fixture.Language.ChangeCommand.ExecuteAsync("en");

        _fixture.Coordinator.Store.Current.App.Language.ShouldBe("en");
        await _fixture.Restarter.Received(1).RestartAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Selecting_the_current_language_does_not_restart_the_app()
    {
        _fixture.Language.SelectedId = "system";

        _fixture.Restarter.DidNotReceive().RestartAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Selecting_another_language_through_the_dropdown_restarts_the_app()
    {
        _fixture.Language.SelectedId = "en";

        _fixture.Restarter.Received(1).RestartAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Other_settings_are_kept_when_the_language_changes()
    {
        var before = _fixture.Coordinator.Store.Current;

        await _fixture.Language.ChangeCommand.ExecuteAsync("ru");

        _fixture.Coordinator.Store.Current.ShouldBe(before with { App = before.App with { Language = "ru" } });
    }
}
