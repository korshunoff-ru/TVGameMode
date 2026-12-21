using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchDisplaysTests
{
    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Switching_to_tv_aborts_before_any_change_when_the_tv_display_is_not_connected()
    {
        _fixture.Display.Monitors = [.. _fixture.Display.Monitors.Where(monitor => monitor.Id.Value == "pc-monitor")];

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Failed);
        result.Failures.ShouldContain(new StepFailure(FailureKind.DisplayNotFound, "tv-monitor"));
        _fixture.Display.Applied.ShouldBeEmpty();
        _fixture.Display.Restored.ShouldBeEmpty();
        _fixture.Audio.DefaultsSet.ShouldBeEmpty();
        _fixture.Steam.Launches.ShouldBeEmpty();
    }

    [Fact]
    public async Task Switching_to_pc_does_not_require_the_tv_display_for_pc_only_topology()
    {
        _fixture.Display.Monitors = [.. _fixture.Display.Monitors.Where(monitor => monitor.Id.Value == "pc-monitor")];

        var result = await _fixture.RunAsync(Mode.Pc);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
    }

    [Fact]
    public async Task Failed_display_change_restores_the_snapshot_and_stops_the_pipeline()
    {
        _fixture.Display.ApplyResult = StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Failed);
        _fixture.Display.Restored.ShouldHaveSingleItem().ShouldBe(_fixture.Display.Snapshot.Value);
        _fixture.Audio.DefaultsSet.ShouldBeEmpty();
        _fixture.Steam.Launches.ShouldBeEmpty();
        result.Steps[^1].Step.ShouldBe(SwitchStepId.ApplyDisplays);
    }

    [Fact]
    public async Task Display_fallback_is_a_warning_and_the_pipeline_continues()
    {
        _fixture.Display.ApplyResult = StepResult.Warning(new StepFailure(FailureKind.DisplayFallbackUsed));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Display.Restored.ShouldBeEmpty();
        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem();
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Missing_snapshot_stops_the_switch_before_changing_displays()
    {
        _fixture.Display.Snapshot = Result.Fail<Core.Display.DisplaySnapshot>(new StepFailure(FailureKind.SnapshotUnavailable));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Failed);
        _fixture.Display.Applied.ShouldBeEmpty();
    }

    [Fact]
    public async Task Tv_primary_flag_is_ignored_for_single_display_topologies_and_used_for_extend()
    {
        _fixture.Settings = _fixture.Settings with
        {
            TvProfile = _fixture.Settings.TvProfile with { Topology = Topology.Extend, TvIsPrimary = false },
        };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Display.Applied.ShouldHaveSingleItem().PrimaryMonitor.Value.ShouldBe("pc-monitor");
    }

    [Fact]
    public async Task Resolution_is_not_changed_when_the_profile_leaves_it_unset()
    {
        _fixture.Settings = _fixture.Settings with
        {
            TvProfile = _fixture.Settings.TvProfile with { Resolution = null, RefreshHz = null },
        };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Display.Applied.ShouldHaveSingleItem().Mode.ShouldBeNull();
    }
}
