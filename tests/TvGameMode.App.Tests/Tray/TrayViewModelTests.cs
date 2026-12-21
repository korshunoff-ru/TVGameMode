using NSubstitute;
using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Tray;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Tests.Tray;

public sealed class TrayViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Tv_mode_header_names_the_tv_and_the_tv_item_is_checked()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(Mode.Tv);

        _fixture.Tray.Header.ShouldBe("Режим: ТВ (LG OLED C3)");
        _fixture.Tray.HeaderTone.ShouldBe(TrayHeaderTone.Active);
        _fixture.Tray.IsTvChecked.ShouldBeTrue();
        _fixture.Tray.IsPcChecked.ShouldBeFalse();
        _fixture.Tray.ToolTipText.ShouldBe(Strings.TrayTooltipTv);
        _fixture.Tray.Icon.ShouldBe(DeviceIcon.Tv);
    }

    [Fact]
    public async Task Tv_header_falls_back_to_the_display_name_without_network_control()
    {
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { SmartTv = new SmartTvSettings() },
            CancellationToken.None);

        _fixture.Coordinator.Coordinator.ApplyDetectedMode(Mode.Tv);

        _fixture.Tray.Header.ShouldBe("Режим: ТВ (tv-monitor)");
    }

    [Fact]
    public void Pc_mode_header_and_monitor_icon()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(Mode.Pc);

        _fixture.Tray.Header.ShouldBe(Strings.TrayModePc);
        _fixture.Tray.IsPcChecked.ShouldBeTrue();
        _fixture.Tray.Icon.ShouldBe(DeviceIcon.Monitor);
        _fixture.Tray.ToolTipText.ShouldBe(Strings.TrayTooltipPc);
    }

    [Fact]
    public void Unknown_mode_checks_nothing_and_says_so()
    {
        _fixture.Coordinator.Coordinator.ApplyDetectedMode(null);

        _fixture.Tray.Header.ShouldBe(Strings.TrayModeUnknown);
        _fixture.Tray.HeaderTone.ShouldBe(TrayHeaderTone.Neutral);
        _fixture.Tray.IsPcChecked.ShouldBeFalse();
        _fixture.Tray.IsTvChecked.ShouldBeFalse();
        _fixture.Tray.ToolTipText.ShouldBe(Strings.TrayTooltipUnknown);
    }

    [Fact]
    public async Task Unconfigured_application_blocks_the_mode_items_and_shows_a_warning_header()
    {
        await _fixture.Coordinator.Store.UpdateAsync(_ => new AppSettings(), CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();

        _fixture.Tray.Header.ShouldBe(Strings.TrayNotConfigured);
        _fixture.Tray.HeaderTone.ShouldBe(TrayHeaderTone.Warning);
        _fixture.Tray.ToolTipText.ShouldBe(Strings.TrayTooltipNotConfigured);
        _fixture.Tray.SwitchToPcCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Tray.SwitchToTvCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Configured_application_enables_the_mode_items()
    {
        _fixture.Tray.SwitchToPcCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Tray.SwitchToTvCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task Mode_items_are_blocked_and_the_icon_animates_while_switching()
    {
        var gate = new TaskCompletionSource();
        _fixture.Coordinator.Switch.Display.ApplyGate = gate;

        var switching = _fixture.Tray.SwitchToTvCommand.ExecuteAsync(null);

        _fixture.Tray.IsAnimating.ShouldBeTrue();
        _fixture.Tray.SwitchToPcCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Tray.SwitchToTvCommand.CanExecute(null).ShouldBeFalse();
        gate.SetResult();
        await switching;
        _fixture.Tray.IsAnimating.ShouldBeFalse();
        _fixture.Tray.IsTvChecked.ShouldBeTrue();
    }

    [Fact]
    public async Task Mode_item_runs_the_switch()
    {
        await _fixture.Tray.SwitchToTvCommand.ExecuteAsync(null);

        _fixture.Coordinator.Switch.Display.Applied.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Tray_visibility_follows_the_tray_icon_setting()
    {
        _fixture.Tray.IsVisible.ShouldBeTrue();

        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { App = settings.App with { TrayIcon = false } },
            CancellationToken.None);

        _fixture.Tray.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void Clicking_the_icon_restores_the_window()
    {
        var actions = new List<WindowAction>();
        _fixture.Window.WindowActionRequested += (_, action) => actions.Add(action);

        _fixture.Tray.ShowWindowCommand.Execute(null);

        actions.ShouldBe([WindowAction.Restore]);
    }

    [Fact]
    public void Settings_item_restores_the_window_and_opens_the_settings()
    {
        var actions = new List<WindowAction>();
        _fixture.Window.WindowActionRequested += (_, action) => actions.Add(action);

        _fixture.Tray.OpenSettingsCommand.Execute(null);

        actions.ShouldBe([WindowAction.Restore]);
        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
    }

    [Fact]
    public void Settings_item_does_not_discard_an_open_draft()
    {
        _fixture.Pages.OpenSettings(null);
        _fixture.ScreensAndAudio.TvProfile.Topology = Topology.Clone;

        _fixture.Tray.OpenSettingsCommand.Execute(null);

        _fixture.Session.Current.TvProfile.Topology.ShouldBe(Topology.Clone);
    }

    [Fact]
    public async Task Exit_item_stops_the_application_through_the_lifecycle()
    {
        await _fixture.Tray.ExitCommand.ExecuteAsync(null);

        await _fixture.Lifecycle.Received(1).ExitAsync(Arg.Any<CancellationToken>());
    }
}
