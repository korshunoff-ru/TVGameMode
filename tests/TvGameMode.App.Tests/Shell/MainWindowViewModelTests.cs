using NSubstitute;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Notifications;

namespace TvGameMode.App.Tests.Shell;

public sealed class MainWindowViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();
    private readonly List<WindowAction> _actions = [];

    public MainWindowViewModelTests() => _fixture.Window.WindowActionRequested += (_, action) => _actions.Add(action);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public async Task Close_with_tray_icon_and_close_to_tray_hides_the_window_and_keeps_the_process()
    {
        await _fixture.Header.CloseCommand.ExecuteAsync(null);

        _actions.ShouldBe([WindowAction.HideToTray]);
        await _fixture.Lifecycle.DidNotReceive().ExitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task First_hiding_to_the_tray_is_explained_once()
    {
        _fixture.Coordinator.Window.IsHidden = true;

        await _fixture.Header.CloseCommand.ExecuteAsync(null);
        await _fixture.Header.CloseCommand.ExecuteAsync(null);

        _fixture.Coordinator.SystemNotifications.Sent.ShouldHaveSingleItem().Topic.ShouldBe(NotificationTopic.HiddenToTray);
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Close_without_close_to_tray_exits_the_application()
    {
        _fixture.Coordinator.Store.Current = _fixture.Coordinator.Store.Current with
        {
            App = _fixture.Coordinator.Store.Current.App with { CloseToTray = false },
        };

        await _fixture.Header.CloseCommand.ExecuteAsync(null);

        _actions.ShouldBeEmpty();
        await _fixture.Lifecycle.Received(1).ExitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Close_without_tray_icon_exits_even_when_close_to_tray_is_stored()
    {
        _fixture.Coordinator.Store.Current = _fixture.Coordinator.Store.Current with
        {
            App = _fixture.Coordinator.Store.Current.App with { TrayIcon = false, CloseToTray = true },
        };

        await _fixture.Header.CloseCommand.ExecuteAsync(null);

        await _fixture.Lifecycle.Received(1).ExitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Minimize_asks_the_window_to_minimize()
    {
        _fixture.Header.MinimizeCommand.Execute(null);

        _actions.ShouldBe([WindowAction.Minimize]);
    }

    [Fact]
    public void Show_window_asks_the_window_to_restore()
    {
        _fixture.Window.ShowWindow();

        _actions.ShouldBe([WindowAction.Restore]);
    }

    [Fact]
    public void Gear_toggles_the_settings_view_and_its_highlight()
    {
        _fixture.Header.ToggleSettingsCommand.Execute(null);
        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
        _fixture.Header.IsSettingsOpen.ShouldBeTrue();

        _fixture.Header.ToggleSettingsCommand.Execute(null);
        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
        _fixture.Header.IsSettingsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Settings_open_on_the_requested_page()
    {
        _fixture.Window.OpenSettings(SettingsPage.App);

        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.App);
    }

    [Fact]
    public void Back_closes_the_settings()
    {
        _fixture.Window.OpenSettings(null);

        _fixture.Window.GoBackCommand.Execute(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
    }

    [Fact]
    public async Task Switching_brings_the_main_screen_back()
    {
        _fixture.Window.OpenSettings(null);

        await _fixture.Panel.ToggleCommand.ExecuteAsync(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
    }
}
