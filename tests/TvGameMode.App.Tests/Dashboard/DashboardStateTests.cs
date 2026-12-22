using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Dashboard;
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
    public async Task Unconfigured_dashboard_shows_the_banner_with_missing_items_and_blocks_switching()
    {
        await MakeUnconfiguredAsync();

        _fixture.Banner.IsVisible.ShouldBeTrue();
        _fixture.Banner.MissingText.ShouldContain(Strings.MissingPcMonitor);
        _fixture.Banner.MissingText.ShouldContain(Strings.MissingCombo);
        _fixture.Dashboard.PcCard.SwitchCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Dashboard.TvCard.SwitchCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Dashboard.TvCard.SwitchToolTip.ShouldBe(Strings.SwitchNeedsSetup);
    }

    [Fact]
    public async Task Unconfigured_cards_mark_unset_fields_as_missing()
    {
        await MakeUnconfiguredAsync();

        var content = _fixture.Dashboard.PcCard.Content;

        content.Screen.ShouldBe(new FieldText(Strings.ValueNotSet, ValueTone.Missing));
        content.Audio.ShouldBe(new FieldText(Strings.DropdownNotSelected, ValueTone.Missing));
        _fixture.Combo.Buttons.ShouldBeEmpty();
        _fixture.Combo.EmptyText.ShouldBe(Strings.ComboNotAssigned);
    }

    [Fact]
    public void Configured_dashboard_hides_the_banner_and_enables_both_buttons()
    {
        _fixture.Banner.IsVisible.ShouldBeFalse();
        _fixture.Dashboard.PcCard.SwitchCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Dashboard.TvCard.SwitchCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Combo.Buttons.ShouldBe(["LB", "RB", "Start"]);
    }

    [Fact]
    public void Active_profile_is_highlighted_and_its_button_is_primary()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(Mode.Tv);

        _fixture.Dashboard.TvCard.IsActive.ShouldBeTrue();
        _fixture.Dashboard.TvCard.IsPrimaryButton.ShouldBeTrue();
        _fixture.Dashboard.TvCard.SwitchToolTip.ShouldBe(Strings.SwitchReapply);
        _fixture.Dashboard.PcCard.IsActive.ShouldBeFalse();
        _fixture.Dashboard.PcCard.IsPrimaryButton.ShouldBeFalse();
    }

    [Fact]
    public void Unknown_mode_highlights_no_profile()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(null);

        _fixture.Dashboard.PcCard.IsActive.ShouldBeFalse();
        _fixture.Dashboard.TvCard.IsActive.ShouldBeFalse();
    }

    [Fact]
    public async Task Active_profile_button_applies_the_profile_again()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(Mode.Tv);

        await _fixture.Dashboard.TvCard.SwitchCommand.ExecuteAsync(null);

        _fixture.Coordinator.Switch.Display.Applied.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Switching_shows_the_step_counter_and_blocks_both_buttons()
    {
        var gate = new TaskCompletionSource();
        _fixture.Coordinator.Switch.Display.ApplyGate = gate;

        var switching = _fixture.Dashboard.TvCard.SwitchCommand.ExecuteAsync(null);
        await _fixture.Coordinator.Switch.Display.ApplyReached.Task;

        var progress = _fixture.Dashboard.Progress;
        progress.IsSwitching.ShouldBeTrue();
        progress.StepText.ShouldBe(SwitchStepTexts.Of(SwitchStepId.ApplyDisplays));
        progress.CounterText.ShouldBe("шаг 6 из 9");
        progress.Fraction.ShouldBe(5.0 / 9, 0.0001);
        _fixture.Dashboard.PcCard.SwitchCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Dashboard.TvCard.SwitchCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Combo.RecordCommand.CanExecute(null).ShouldBeFalse();
        gate.SetResult();
        await switching;
        progress.IsSwitching.ShouldBeFalse();
    }

    [Fact]
    public async Task Switch_with_warnings_still_activates_the_profile_and_releases_the_buttons()
    {
        _fixture.Coordinator.Switch.Steam.LaunchResult = StepResult.Warning(new StepFailure(FailureKind.SteamLaunchFailed));

        await _fixture.Dashboard.TvCard.SwitchCommand.ExecuteAsync(null);

        _fixture.Dashboard.TvCard.IsActive.ShouldBeTrue();
        _fixture.Dashboard.PcCard.SwitchCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Dashboard.Progress.IsSwitching.ShouldBeFalse();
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

    private async Task MakeUnconfiguredAsync()
    {
        await _fixture.Coordinator.Store.UpdateAsync(_ => new AppSettings(), CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();
    }
}
