using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Tests.Settings;

public sealed class SettingsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();
    private readonly AppSettings _original;

    public SettingsViewModelTests()
    {
        _original = _fixture.Coordinator.Store.Current;
        _fixture.Pages.OpenSettings(null);
    }

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Cancel_after_changing_everything_leaves_the_saved_settings_untouched()
    {
        ChangeEverythingOnScreensTab();
        _fixture.Session.IsDirty.ShouldBeTrue();

        _fixture.Settings.CancelCommand.Execute(null);

        _fixture.Coordinator.Store.Current.ShouldBe(_original);
        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastChangesNotSavedTitle);
    }

    [Fact]
    public void Reopening_settings_after_cancel_shows_the_saved_values_again()
    {
        ChangeEverythingOnScreensTab();
        _fixture.Settings.CancelCommand.Execute(null);

        _fixture.Pages.OpenSettings(null);

        _fixture.ScreensAndAudio.TvProfile.Topology.ShouldBe(_original.TvProfile.Topology);
        _fixture.ScreensAndAudio.TvProfile.ChangeVolume.ShouldBe(_original.TvProfile.Volume is VolumeSetting.Level);
        _fixture.ScreensAndAudio.AlsoSetCommunications.ShouldBe(_original.Audio.AlsoSetCommunications);
        _fixture.Session.IsDirty.ShouldBeFalse();
    }

    [Fact]
    public void Draft_changes_do_not_reach_the_store_until_save()
    {
        _fixture.ScreensAndAudio.TvProfile.Topology = Topology.Clone;

        _fixture.Coordinator.Store.Current.ShouldBe(_original);
        _fixture.Session.Current.TvProfile.Topology.ShouldBe(Topology.Clone);
    }

    [Fact]
    public void Cancel_without_changes_closes_silently()
    {
        _fixture.Settings.CancelCommand.Execute(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public void Gear_while_settings_are_open_acts_as_cancel()
    {
        _fixture.ScreensAndAudio.TvProfile.Topology = Topology.Clone;

        _fixture.Header.ToggleSettingsCommand.Execute(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
        _fixture.Coordinator.Store.Current.ShouldBe(_original);
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastChangesNotSavedTitle);
    }

    [Fact]
    public async Task Invalid_draft_is_not_saved_and_opens_the_tab_with_the_first_error()
    {
        _fixture.Session.Update(settings => settings with { Steam = settings.Steam with { Path = @"C:\Games\game.exe" } });
        _fixture.Settings.SelectedPage = SettingsPage.ScreensAndAudio;

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Store.Current.ShouldBe(_original);
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.General);
        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
        _fixture.Session.Issues.ShouldContain(issue => issue.Field == SettingsField.SteamPath);
        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Error);
    }

    [Fact]
    public async Task Valid_draft_is_saved_applied_and_closes_the_settings()
    {
        _fixture.ScreensAndAudio.TvProfile.Topology = Topology.Extend;
        _fixture.Session.Update(settings => settings with { App = settings.App with { Autostart = false } });

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Store.Current.TvProfile.Topology.ShouldBe(Topology.Extend);
        _fixture.Autostart.IsEnabled.ShouldBeFalse();
        _fixture.Pages.IsSettingsOpen.ShouldBeFalse();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastSettingsSavedTitle);
    }

    [Fact]
    public async Task Saving_keeps_the_combo_and_last_mode_that_changed_while_settings_were_open()
    {
        _fixture.ScreensAndAudio.TvProfile.Topology = Topology.Extend;
        var newCombo = new Combo(GamepadButtons.X | GamepadButtons.Y);
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { Combo = newCombo, LastMode = Mode.Pc },
            CancellationToken.None);

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Store.Current.Combo.ShouldBe(newCombo);
        _fixture.Coordinator.Store.Current.LastMode.ShouldBe(Mode.Pc);
    }

    [Fact]
    public async Task Saving_an_incomplete_setup_warns_about_what_is_missing()
    {
        _fixture.Session.Update(settings => settings with { Displays = new DisplayAssignment() });

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        var toast = _fixture.Toasts.Toasts.Single();
        toast.Kind.ShouldBe(ToastKind.Warning);
        toast.Body!.ShouldContain(Strings.MissingPcMonitor);
        _fixture.Coordinator.Coordinator.State.IsConfigured.ShouldBeFalse();
    }

    [Fact]
    public async Task Saving_the_last_missing_field_reports_that_the_setup_is_complete()
    {
        await _fixture.Coordinator.Store.UpdateAsync(settings => settings with { Displays = new DisplayAssignment() }, CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();
        _fixture.Settings.CancelCommand.Execute(null);
        _fixture.Pages.OpenSettings(null);
        _fixture.ScreensAndAudio.PcMonitorId = "pc-monitor";
        _fixture.ScreensAndAudio.TvMonitorId = "tv-monitor";

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Coordinator.State.IsConfigured.ShouldBeTrue();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastSetupCompletedTitle);
    }

    [Fact]
    public async Task Failed_autostart_change_adds_a_warning_toast()
    {
        _fixture.Autostart.Result = TvGameMode.Core.Results.StepResult.Failed(new TvGameMode.Core.Results.StepFailure(TvGameMode.Core.Results.FailureKind.AutostartFailed));

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Toasts.Toasts.Select(toast => toast.Title).ShouldContain(Strings.ToastAutostartFailedTitle);
    }

    [Fact]
    public void Footer_is_hidden_on_the_logs_tab_only()
    {
        _fixture.Settings.IsFooterVisible.ShouldBeTrue();

        _fixture.Settings.SelectedPage = SettingsPage.Logs;

        _fixture.Settings.IsFooterVisible.ShouldBeFalse();
    }

    [Fact]
    public void Opening_with_a_requested_tab_selects_it_and_keeps_the_last_tab_otherwise()
    {
        _fixture.Pages.OpenSettings(SettingsTab.General);
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.General);

        _fixture.Settings.CancelCommand.Execute(null);
        _fixture.Pages.OpenSettings(null);

        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.General);
    }

    private void ChangeEverythingOnScreensTab()
    {
        var screens = _fixture.ScreensAndAudio;
        screens.TvProfile.Topology = Topology.Clone;
        screens.TvProfile.TvIsPrimary = false;
        screens.TvProfile.AudioId = "pc-audio";
        screens.TvProfile.ChangeVolume = true;
        screens.TvProfile.VolumePercent = 77;
        screens.TvProfile.DisplayDelaySeconds = 6;
        screens.PcProfile.Topology = Topology.Extend;
        screens.PcProfile.ChangeVolume = true;
        screens.AlsoSetCommunications = true;
    }
}
