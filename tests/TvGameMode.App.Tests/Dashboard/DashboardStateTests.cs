using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Tests.Dashboard;

public sealed class DashboardStateTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public async Task Unconfigured_dashboard_names_the_missing_items_and_blocks_switching()
    {
        await MakeUnconfiguredAsync();

        _fixture.Banner.IsVisible.ShouldBeTrue();
        _fixture.Panel.Message.Title.ShouldBe(Strings.DashboardBannerTitle);
        _fixture.Panel.Message.Text.ShouldContain(Strings.MissingPcMonitor);
        _fixture.Panel.Message.Text.ShouldContain(Strings.MissingCombo);
        _fixture.Panel.ToggleCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Panel.SwitchToTvCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Pc_mode_offers_to_play_on_the_tv()
    {
        Detect(Mode.Pc);

        _fixture.Panel.Message.ShouldBe(new HomeMessage(Strings.HomeOnPc, PromiseFormatter.Of(_fixture.Coordinator.Store.Current, Mode.Pc)));
        _fixture.Panel.MainText.ShouldBe(Strings.HomePlayOnTv);
        _fixture.Panel.ReapplyText.ShouldBe(Strings.HomeReapplyPc);
        _fixture.Panel.ToggleCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Banner.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void Tv_mode_offers_to_return_to_the_pc()
    {
        Detect(Mode.Tv);

        _fixture.Panel.Message.Title.ShouldBe(Strings.HomeOnTv);
        _fixture.Panel.MainText.ShouldBe(Strings.HomeBackToPc);
        _fixture.Panel.ReapplyText.ShouldBe(Strings.HomeReapplyTv);
    }

    [Fact]
    public void Unknown_mode_lights_no_screen_and_offers_both_modes()
    {
        Detect(null);

        _fixture.Panel.IsModeKnown.ShouldBeFalse();
        _fixture.Panel.Message.ShouldBe(new HomeMessage(Strings.HomeUnknown, Strings.HomeUnknownHint));
        _fixture.Scene.Pc.IsLit.ShouldBeFalse();
        _fixture.Scene.Tv.IsLit.ShouldBeFalse();
        _fixture.Panel.SwitchToPcCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Panel.SwitchToTvCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task Main_button_switches_to_the_other_mode_and_lights_its_screen()
    {
        Detect(Mode.Pc);

        await _fixture.Panel.ToggleCommand.ExecuteAsync(null);

        _fixture.Panel.Message.Title.ShouldBe(Strings.HomeOnTv);
        _fixture.Scene.Tv.IsLit.ShouldBeTrue();
        _fixture.Scene.Pc.IsLit.ShouldBeFalse();
    }

    [Fact]
    public async Task Reapply_applies_the_active_profile_again()
    {
        Detect(Mode.Tv);

        await _fixture.Panel.ReapplyCommand.ExecuteAsync(null);

        _fixture.Coordinator.Switch.Display.Applied.Count.ShouldBe(1);
        _fixture.Panel.Message.Title.ShouldBe(Strings.HomeOnTv);
    }

    [Fact]
    public async Task Switching_shows_the_step_and_the_target_and_blocks_the_buttons()
    {
        var gate = new TaskCompletionSource();
        _fixture.Coordinator.Switch.Display.ApplyGate = gate;

        var switching = _fixture.Panel.SwitchToTvCommand.ExecuteAsync(null);
        await _fixture.Coordinator.Switch.Display.ApplyReached.Task;

        var progress = _fixture.Dashboard.Progress;
        progress.IsSwitching.ShouldBeTrue();
        progress.StepText.ShouldBe(SwitchStepTexts.Of(SwitchStepId.ApplyDisplays));
        progress.CounterText.ShouldBe("шаг 6 из 9");
        progress.Fraction.ShouldBe(5.0 / 9, 0.0001);
        _fixture.Panel.Message.Title.ShouldBe(Strings.HomeSwitchingToTv);
        _fixture.Scene.Tv.IsTarget.ShouldBeTrue();
        _fixture.Panel.ToggleCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Panel.ReapplyCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Combo.RecordCommand.CanExecute(null).ShouldBeFalse();
        gate.SetResult();
        await switching;
        progress.IsSwitching.ShouldBeFalse();
        _fixture.Scene.Tv.IsTarget.ShouldBeFalse();
    }

    [Fact]
    public async Task Switch_with_warnings_activates_the_mode_and_shows_a_warning()
    {
        _fixture.Coordinator.Switch.Steam.LaunchResult = StepResult.Warning(new StepFailure(FailureKind.SteamLaunchFailed));

        await _fixture.Panel.SwitchToTvCommand.ExecuteAsync(null);

        _fixture.Panel.Message.ShouldBe(new HomeMessage(Strings.HomeOnTv, Strings.HomeWarning, HomeMessageTone.Warning));
        _fixture.Panel.HasProblem.ShouldBeTrue();
        _fixture.Panel.ToggleCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task Failed_switch_keeps_the_mode_and_shows_an_error()
    {
        Detect(Mode.Pc);
        _fixture.Coordinator.Switch.Display.ApplyResult = StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed));

        await _fixture.Panel.ToggleCommand.ExecuteAsync(null);

        _fixture.Panel.Message.ShouldBe(new HomeMessage(Strings.HomeOnPc, Strings.HomeError, HomeMessageTone.Error));
        _fixture.Scene.Pc.IsLit.ShouldBeTrue();
    }

    [Fact]
    public void Log_link_opens_the_log()
    {
        _fixture.Panel.OpenLogCommand.Execute(null);

        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.Logs);
    }

    [Fact]
    public async Task Banner_button_opens_the_first_tab_that_has_missing_fields()
    {
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { Displays = new DisplayAssignment() },
            CancellationToken.None);
        SettingsTab? requested = null;
        _fixture.Dashboard.OpenSettingsRequested += (_, tab) => requested = tab;

        _fixture.Banner.OpenSettingsCommand.Execute(null);

        requested.ShouldBe(SettingsTab.ScreensAndAudio);
    }

    [Fact]
    public async Task Banner_button_falls_back_to_the_first_tab_when_only_the_combo_is_missing()
    {
        await _fixture.Coordinator.Store.UpdateAsync(settings => settings with { Combo = default }, CancellationToken.None);
        SettingsTab? requested = null;
        _fixture.Dashboard.OpenSettingsRequested += (_, tab) => requested = tab;

        _fixture.Banner.OpenSettingsCommand.Execute(null);

        _fixture.Banner.MissingText.ShouldContain(Strings.MissingCombo);
        requested.ShouldBe(SettingsTab.ScreensAndAudio);
    }

    private void Detect(Mode? mode) => _fixture.Coordinator.Coordinator.ApplyDetectedMode(mode);

    private async Task MakeUnconfiguredAsync()
    {
        await _fixture.Coordinator.Store.UpdateAsync(_ => new AppSettings(), CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();
    }
}
