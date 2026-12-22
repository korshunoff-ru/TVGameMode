using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchToTvTests
{
    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Switching_to_tv_runs_steps_in_the_specified_order()
    {
        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Log.Entries.ShouldBe(
        [
            "tv.probe",
            "tv.wakeup",
            "tv.source.capture",
            "steam.launch",
            "display.snapshot",
            "display.apply",
            "audio.default",
            "audio.volume",
            "tv.input",
        ]);
    }

    [Fact]
    public async Task Switching_to_tv_applies_the_tv_profile_to_displays()
    {
        await _fixture.RunAsync(Mode.Tv);

        var configuration = _fixture.Display.Applied.ShouldHaveSingleItem();
        configuration.Topology.ShouldBe(Topology.External);
        configuration.PrimaryMonitor.Value.ShouldBe("tv-monitor");
        configuration.TargetMonitor.Value.ShouldBe("tv-monitor");
        configuration.Mode!.Value.RefreshHz.ShouldBe(120);
        configuration.Mode.Value.Resolution.ToString().ShouldBe("3840x2160");
        configuration.Hdr.ShouldBe(HdrSetting.On);
    }

    [Fact]
    public async Task Switching_to_tv_selects_the_configured_hdmi_input()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Tv.InputSwitcher.Switched.ShouldBe([2]);
    }

    [Fact]
    public async Task Switching_to_tv_wakes_the_tv_and_waits_for_boot_wait_when_it_does_not_respond()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = true;

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.WakeOnLan.Sent.ShouldHaveSingleItem().Value.ShouldBe("A4:7E:39:1B:C2:08");
        _fixture.Reachability.Waited.ShouldBe([TimeSpan.FromSeconds(5)]);
        _fixture.Tv.InputSwitcher.Switched.ShouldBe([2]);
    }

    [Fact]
    public async Task Switching_to_tv_wakes_the_tv_through_its_controller_before_changing_the_input()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Tv.WakeUpControl.WakeUpCount.ShouldBe(1);
        _fixture.Log.Entries.ToList().IndexOf("tv.wakeup").ShouldBeLessThan(_fixture.Log.Entries.ToList().IndexOf("tv.input"));
    }

    [Fact]
    public async Task Switching_to_tv_continues_with_a_warning_when_the_wake_up_fails()
    {
        _fixture.Tv.WakeUpControl.Result = StepResult.Failed(new StepFailure(FailureKind.TvUnreachable));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Tv.InputSwitcher.Switched.ShouldBe([2]);
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_does_not_wake_a_tv_that_never_responded()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = false;

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Tv.WakeUpControl.WakeUpCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_pc_does_not_wake_the_tv()
    {
        await _fixture.RunAsync(Mode.Pc);

        _fixture.Tv.WakeUpControl.WakeUpCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_tv_skips_hdmi_when_tv_does_not_respond()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = false;

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(failure => failure.Kind == FailureKind.TvUnreachable);
        _fixture.Tv.InputSwitcher.Switched.ShouldBeEmpty();
        _fixture.Display.Applied.ShouldHaveSingleItem();
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_does_not_send_wake_on_lan_when_it_is_disabled()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { WakeOnLan = false } };
        _fixture.Reachability.IsReachable = false;

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.WakeOnLan.Sent.ShouldBeEmpty();
        _fixture.Reachability.Waited.ShouldBeEmpty();
    }

    [Fact]
    public async Task Switching_to_tv_does_not_touch_the_tv_when_network_control_is_off()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { IsEnabled = false } };

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Log.Entries.ShouldNotContain(entry => entry.StartsWith("tv.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Switching_to_tv_reports_a_failed_hdmi_command_as_warning_after_one_retry()
    {
        _fixture.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.TvInputSwitchFailed));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Tv.InputSwitcher.Switched.Count.ShouldBe(2);
        result.Steps.Single(report => report.Step == SwitchStepId.SwitchTvInput).Result.Status.ShouldBe(StepStatus.Warning);
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_gives_up_on_an_unresponsive_hdmi_command_after_three_seconds_per_attempt()
    {
        _fixture.Tv.InputSwitcher.NeverResponds = true;
        var run = _fixture.RunAsync(Mode.Tv);

        await _fixture.Time.AdvanceWhenTimerCreatedAsync(4, TimeSpan.FromSeconds(3));
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(5, TimeSpan.FromSeconds(3));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(failure => failure.Kind == FailureKind.TimedOut);
        _fixture.Display.Applied.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_waits_for_the_display_delay_before_touching_audio()
    {
        _fixture.Settings = _fixture.Settings with
        {
            TvProfile = _fixture.Settings.TvProfile with { DisplayDelay = TimeSpan.FromSeconds(2) },
        };
        var run = _fixture.RunAsync(Mode.Tv);

        await _fixture.Time.WaitForTimersAsync(4);
        _fixture.Audio.DefaultsSet.ShouldBeEmpty();
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(4, TimeSpan.FromSeconds(2));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_moves_the_picture_only_after_big_picture_is_open()
    {
        _fixture.Steam.IsBigPictureOpening = false;
        var run = _fixture.RunAsync(Mode.Tv);
        await _fixture.Time.WaitForTimersAsync(4);

        _fixture.Display.Applied.ShouldBeEmpty();
        _fixture.Steam.State = Core.Steam.SteamState.BigPicture;
        _fixture.Time.Advance(TimeSpan.FromMilliseconds(500));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Display.Applied.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Switching_to_tv_with_extended_screens_opens_steam_after_the_picture()
    {
        _fixture.Settings = _fixture.Settings with { TvProfile = _fixture.Settings.TvProfile with { Topology = Topology.Extend } };

        await _fixture.RunAsync(Mode.Tv);

        var entries = _fixture.Log.Entries.ToList();
        entries.IndexOf("steam.launch").ShouldBeGreaterThan(entries.IndexOf("display.apply"));
    }

    [Fact]
    public async Task Switching_to_tv_remembers_what_the_tv_was_showing()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Store.Current.PreviousTvSource.ShouldBe(Core.Tv.TvSource.App("netflix"));
    }

    [Fact]
    public async Task Repeated_switch_to_tv_keeps_the_remembered_source()
    {
        _fixture.Settings = _fixture.Settings with { LastMode = Mode.Tv, PreviousTvSource = Core.Tv.TvSource.Hdmi(1) };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Store.Current.PreviousTvSource.ShouldBe(Core.Tv.TvSource.Hdmi(1));
    }
}
