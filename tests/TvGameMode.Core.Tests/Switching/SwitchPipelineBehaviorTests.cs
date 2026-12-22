using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchPipelineBehaviorTests
{
    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Second_switch_is_rejected_while_the_first_is_running()
    {
        _fixture.Display.ApplyGate = new TaskCompletionSource();
        var first = _fixture.RunAsync(Mode.Tv);
        await WaitForCallAsync("display.apply");

        var second = await _fixture.RunAsync(Mode.Pc);
        _fixture.Display.ApplyGate.SetResult();
        var firstResult = await first;

        second.Outcome.ShouldBe(SwitchOutcome.Rejected);
        firstResult.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Display.Applied.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task A_new_switch_is_accepted_after_the_previous_one_finished()
    {
        await _fixture.RunAsync(Mode.Tv);

        var result = await _fixture.RunAsync(Mode.Pc);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
    }

    [Fact]
    public async Task Progress_reports_every_step_with_its_number_and_the_total()
    {
        var progress = new ListProgress<SwitchProgress>();

        await _fixture.RunAsync(Mode.Tv, progress);

        progress.Reports.Select(report => report.Step).ShouldBe(
        [
            SwitchStepId.EnsureTvAwake,
            SwitchStepId.RelocateTv,
            SwitchStepId.WakeTv,
            SwitchStepId.CaptureTvSource,
            SwitchStepId.StartSteam,
            SwitchStepId.ApplyDisplays,
            SwitchStepId.SwitchAudio,
            SwitchStepId.SetVolume,
            SwitchStepId.SwitchTvInput,
        ]);
        progress.Reports.Select(report => report.Number).ShouldBe([1, 2, 3, 4, 5, 6, 7, 8, 9]);
        progress.Reports.ShouldAllBe(report => report.Total == 9);
    }

    [Fact]
    public async Task Steps_that_do_not_apply_are_not_counted_in_progress()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { CloseBigPictureOnPc = false } };
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { IsEnabled = false } };
        var progress = new ListProgress<SwitchProgress>();

        await _fixture.RunAsync(Mode.Pc, progress);

        progress.Reports.Select(report => report.Step).ShouldBe(
        [
            SwitchStepId.ApplyDisplays,
            SwitchStepId.SwitchAudio,
            SwitchStepId.SetVolume,
        ]);
    }

    [Fact]
    public async Task Hanging_display_change_is_aborted_by_the_global_limit_and_the_snapshot_is_restored()
    {
        _fixture.Display.ApplyGate = new TaskCompletionSource();
        var run = _fixture.RunAsync(Mode.Tv);
        await WaitForCallAsync("display.apply");

        _fixture.Time.Advance(TimeSpan.FromSeconds(54));
        run.IsCompleted.ShouldBeFalse();
        _fixture.Time.Advance(TimeSpan.FromSeconds(1));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.Failed);
        result.Failures.ShouldContain(new StepFailure(FailureKind.TimedOut));
        _fixture.Display.Restored.ShouldHaveSingleItem();
        _fixture.Audio.DefaultsSet.ShouldBeEmpty();
    }

    [Fact]
    public async Task Global_limit_adds_boot_wait_and_display_delay_to_twenty_seconds()
    {
        _fixture.Settings = _fixture.Settings with
        {
            SmartTv = _fixture.Settings.SmartTv with { BootWait = TimeSpan.FromSeconds(10) },
            TvProfile = _fixture.Settings.TvProfile with { DisplayDelay = TimeSpan.FromSeconds(4) },
        };
        _fixture.Display.ApplyGate = new TaskCompletionSource();
        var run = _fixture.RunAsync(Mode.Tv);
        await WaitForCallAsync("display.apply");

        _fixture.Time.Advance(TimeSpan.FromSeconds(63));
        run.IsCompleted.ShouldBeFalse();
        _fixture.Time.Advance(TimeSpan.FromSeconds(1));

        (await run).Outcome.ShouldBe(SwitchOutcome.Failed);
    }

    [Fact]
    public async Task Timeout_after_displays_were_applied_completes_with_warnings()
    {
        _fixture.Steam.GetStateGate = new TaskCompletionSource();
        _fixture.Settings = _fixture.Settings with { TvProfile = _fixture.Settings.TvProfile with { Topology = Core.Domain.Topology.Extend } };
        var run = _fixture.RunAsync(Mode.Tv);
        await WaitForCallAsync("audio.volume");

        _fixture.Time.Advance(TimeSpan.FromSeconds(55));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(new StepFailure(FailureKind.TimedOut));
        _fixture.Display.Restored.ShouldBeEmpty();
    }

    [Fact]
    public async Task Cancellation_requested_by_the_caller_is_propagated()
    {
        using var cancellation = new CancellationTokenSource();
        _fixture.Display.ApplyGate = new TaskCompletionSource();
        var run = _fixture.Pipeline.RunAsync(new SwitchRequest(_fixture.Settings, Mode.Tv), null, cancellation.Token);
        await WaitForCallAsync("display.apply");

        await cancellation.CancelAsync();

        await Should.ThrowAsync<OperationCanceledException>(() => run);
        _fixture.Display.Restored.ShouldHaveSingleItem();
    }

    private async Task WaitForCallAsync(string entry)
    {
        const int MaxYields = 5_000;
        for (var attempt = 0; attempt < MaxYields && !_fixture.Log.Entries.Contains(entry); attempt++)
            await Task.Delay(1);

        _fixture.Log.Entries.ShouldContain(entry);
    }
}
