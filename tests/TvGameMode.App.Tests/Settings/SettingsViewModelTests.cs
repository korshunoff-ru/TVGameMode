using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Tests.Settings;

public sealed class SettingsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public SettingsViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private AppSettings Stored => _fixture.Coordinator.Store.Current;

    [Fact]
    public void Valid_change_is_stored_at_once_without_any_message()
    {
        _fixture.Devices.TvProfile.Topology = Topology.Clone;

        Stored.TvProfile.Topology.ShouldBe(Topology.Clone);
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public void Several_quick_changes_are_all_stored()
    {
        _fixture.Devices.TvProfile.Topology = Topology.Extend;
        _fixture.Devices.TvProfile.TvIsPrimary = false;
        _fixture.AppPage.Notifications = false;

        Stored.TvProfile.Topology.ShouldBe(Topology.Extend);
        Stored.TvProfile.TvIsPrimary.ShouldBeFalse();
        Stored.App.Notifications.ShouldBeFalse();
    }

    [Fact]
    public async Task Change_keeps_the_combo_and_the_language_that_changed_while_settings_were_open()
    {
        var newCombo = new Combo(GamepadButtons.X | GamepadButtons.Y);
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { Combo = newCombo, App = settings.App with { Language = "en" } },
            CancellationToken.None);

        _fixture.AppPage.Notifications = false;

        Stored.Combo.ShouldBe(newCombo);
        Stored.App.Language.ShouldBe("en");
    }

    [Fact]
    public async Task Pages_follow_a_change_made_outside_the_settings()
    {
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { App = settings.App with { HoldTime = TimeSpan.FromSeconds(2) } },
            CancellationToken.None);

        _fixture.AppPage.HoldTimeSeconds.ShouldBe(2);
    }

    [Fact]
    public void Reopened_settings_forget_the_rejected_input()
    {
        _fixture.AppPage.SteamPath = @"C:\Games\game.exe";
        _fixture.Settings.HomeCommand.Execute(null);

        _fixture.Pages.OpenSettings(null);

        _fixture.AppPage.SteamPathError.ShouldBeNull();
        _fixture.Session.ErrorOf(SettingsField.SteamPath).ShouldBeNull();
    }

    [Fact]
    public async Task Choosing_the_last_missing_device_makes_the_setup_complete()
    {
        await _fixture.Coordinator.Store.UpdateAsync(settings => settings with { Displays = new DisplayAssignment() }, CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();

        _fixture.Devices.PcMonitorId = "pc-monitor";
        _fixture.Devices.TvMonitorId = "tv-monitor";

        _fixture.Coordinator.Coordinator.State.IsConfigured.ShouldBeTrue();
    }

    [Fact]
    public void Autostart_is_applied_with_the_change()
    {
        _fixture.AppPage.Autostart = false;

        _fixture.Autostart.IsEnabled.ShouldBeFalse();
    }

    [Fact]
    public void Failed_autostart_change_shows_a_warning()
    {
        _fixture.Autostart.Result = StepResult.Failed(new StepFailure(FailureKind.AutostartFailed));

        _fixture.AppPage.Autostart = !_fixture.AppPage.Autostart;

        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastAutostartFailedTitle);
    }

    [Fact]
    public void Home_returns_to_the_main_screen()
    {
        _fixture.Settings.HomeCommand.Execute(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
    }

    [Fact]
    public void Opening_with_a_requested_page_selects_it_and_keeps_the_last_page_otherwise()
    {
        _fixture.Pages.OpenSettings(SettingsPage.App);
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.App);

        _fixture.Settings.HomeCommand.Execute(null);
        _fixture.Pages.OpenSettings(null);

        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.App);
    }
}
