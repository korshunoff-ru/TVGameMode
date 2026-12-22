using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Coordination;

public sealed class ModeCoordinatorTests
{
    private readonly CoordinatorFixture _fixture = new();

    private ModeCoordinator Coordinator => _fixture.Coordinator;

    [Fact]
    public void Configured_settings_make_the_coordinator_configured() =>
        Coordinator.State.IsConfigured.ShouldBeTrue();

    [Fact]
    public async Task Toggle_from_unknown_mode_switches_to_tv()
    {
        await Coordinator.ToggleAsync(CancellationToken.None);

        Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
        _fixture.Switch.Display.Applied.ShouldHaveSingleItem().TargetMonitor.Value.ShouldBe("tv-monitor");
    }

    [Fact]
    public async Task Toggle_from_pc_switches_to_tv_and_back_from_tv_to_pc()
    {
        Coordinator.ApplyDetectedMode(Mode.Pc);
        await Coordinator.ToggleAsync(CancellationToken.None);
        Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);

        await Coordinator.ToggleAsync(CancellationToken.None);

        Coordinator.State.ActiveMode.ShouldBe(Mode.Pc);
        _fixture.Switch.Display.Applied[1].TargetMonitor.Value.ShouldBe("pc-monitor");
    }

    [Fact]
    public async Task Unconfigured_coordinator_refuses_to_switch()
    {
        _fixture.Store.Current = new AppSettings();
        Coordinator.RefreshConfiguration();

        await Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        Coordinator.State.IsConfigured.ShouldBeFalse();
        _fixture.Switch.Display.Applied.ShouldBeEmpty();
    }

    [Fact]
    public async Task Successful_switch_saves_last_mode_and_reports_ok_status()
    {
        await Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Store.Current.LastMode.ShouldBe(Mode.Tv);
        Coordinator.State.Status.ShouldBe(StatusKind.Ok);
        Coordinator.State.IsSwitching.ShouldBeFalse();
    }

    [Fact]
    public async Task Switch_with_warnings_still_saves_last_mode_and_marks_status_as_warning()
    {
        _fixture.Switch.Steam.LaunchResult = StepResult.Failed(new StepFailure(FailureKind.SteamLaunchFailed));

        await Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Store.Current.LastMode.ShouldBe(Mode.Tv);
        Coordinator.State.Status.ShouldBe(StatusKind.Warning);
        Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
    }

    [Fact]
    public async Task Failed_switch_keeps_previous_mode_and_does_not_save_last_mode()
    {
        Coordinator.ApplyDetectedMode(Mode.Pc);
        _fixture.Switch.Display.ApplyResult = StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed));

        await Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        Coordinator.State.ActiveMode.ShouldBe(Mode.Pc);
        Coordinator.State.Status.ShouldBe(StatusKind.Error);
        _fixture.Store.Current.LastMode.ShouldBeNull();
    }

    [Fact]
    public async Task State_is_busy_with_progress_while_switching()
    {
        _fixture.Switch.Display.ApplyGate = new TaskCompletionSource();
        var run = Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);
        await WaitUntilAsync(() => _fixture.Switch.Log.Entries.Contains("display.apply"));

        var busy = Coordinator.State;
        _fixture.Switch.Display.ApplyGate.SetResult();
        await run;

        busy.IsSwitching.ShouldBeTrue();
        busy.Status.ShouldBe(StatusKind.Busy);
        busy.Progress!.Step.ShouldBe(Core.Switching.SwitchStepId.ApplyDisplays);
        Coordinator.State.Progress.ShouldBeNull();
    }

    [Fact]
    public async Task Switch_requested_while_busy_is_ignored_and_detected_mode_does_not_overwrite_state()
    {
        _fixture.Switch.Display.ApplyGate = new TaskCompletionSource();
        var run = Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);
        await WaitUntilAsync(() => _fixture.Switch.Log.Entries.Contains("display.apply"));

        await Coordinator.SwitchAsync(Mode.Pc, CancellationToken.None);
        Coordinator.ApplyDetectedMode(Mode.Pc);
        _fixture.Switch.Display.ApplyGate.SetResult();
        await run;

        _fixture.Switch.Display.Applied.ShouldHaveSingleItem();
        Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
    }

    [Fact]
    public void Detected_mode_updates_the_active_mode()
    {
        Coordinator.ApplyDetectedMode(Mode.Tv);
        Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);

        Coordinator.ApplyDetectedMode(null);

        Coordinator.State.ActiveMode.ShouldBeNull();
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        const int MaxYields = 5_000;
        for (var attempt = 0; attempt < MaxYields && !condition(); attempt++)
            await Task.Delay(1);

        condition().ShouldBeTrue();
    }
}
