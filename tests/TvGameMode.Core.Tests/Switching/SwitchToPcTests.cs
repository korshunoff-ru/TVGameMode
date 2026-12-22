using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchToPcTests
{
    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Switching_to_pc_closes_big_picture_before_changing_displays()
    {
        _fixture.Settings = _fixture.Settings with
        {
            Steam = _fixture.Settings.Steam with { CloseBigPictureOnPc = true },
            SmartTv = _fixture.Settings.SmartTv with { TurnOffOnPc = true },
        };
        _fixture.Steam.State = SteamState.BigPicture;

        var result = await _fixture.RunAsync(Mode.Pc);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Log.Entries.ShouldBe(
        [
            "steam.close-bp",
            "display.snapshot",
            "display.apply",
            "audio.default",
            "audio.volume",
            "tv.off",
        ]);
    }

    [Fact]
    public async Task Switching_to_pc_leaves_big_picture_alone_when_the_option_is_off()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { CloseBigPictureOnPc = false } };
        _fixture.Steam.State = SteamState.BigPicture;

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Steam.CloseBigPictureCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_pc_does_not_close_big_picture_when_it_is_not_open()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { CloseBigPictureOnPc = true } };
        _fixture.Steam.State = SteamState.Running;

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Steam.CloseBigPictureCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_pc_applies_the_pc_profile_and_pc_audio()
    {
        await _fixture.RunAsync(Mode.Pc);

        var configuration = _fixture.Display.Applied.ShouldHaveSingleItem();
        configuration.Topology.ShouldBe(Topology.Internal);
        configuration.PrimaryMonitor.Value.ShouldBe("pc-monitor");
        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem().Endpoint.Id.Value.ShouldBe("pc-audio");
        _fixture.Audio.VolumesSet.ShouldHaveSingleItem().Percent.ShouldBe(35);
    }

    [Fact]
    public async Task Switching_to_pc_does_not_wake_the_tv_or_launch_steam()
    {
        await _fixture.RunAsync(Mode.Pc);

        _fixture.Log.Entries.ShouldNotContain("tv.probe");
        _fixture.Log.Entries.ShouldNotContain("tv.input");
        _fixture.Steam.Launches.ShouldBeEmpty();
    }

    [Fact]
    public async Task Switching_to_pc_does_not_pause_for_the_tv_display_delay()
    {
        _fixture.Settings = _fixture.Settings with
        {
            TvProfile = _fixture.Settings.TvProfile with { DisplayDelay = TimeSpan.FromSeconds(5) },
            PcProfile = _fixture.Settings.PcProfile with { DisplayDelay = TimeSpan.FromSeconds(5) },
        };

        var result = await _fixture.RunAsync(Mode.Pc);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Time.CreatedTimers.ShouldBe(1);
    }

    [Fact]
    public async Task Switching_to_pc_keeps_the_tv_on_when_turning_it_off_is_not_requested()
    {
        await _fixture.RunAsync(Mode.Pc);

        _fixture.Tv.PowerControl.TurnOffCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_pc_reports_a_failed_tv_power_off_as_warning()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { TurnOffOnPc = true } };
        _fixture.Tv.PowerControl.Result = StepResult.Failed(new StepFailure(FailureKind.TvPowerOffFailed));

        var result = await _fixture.RunAsync(Mode.Pc);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(failure => failure.Kind == FailureKind.TvPowerOffFailed);
        _fixture.Tv.PowerControl.TurnOffCount.ShouldBe(1);
    }

    [Fact]
    public async Task Switching_to_pc_returns_the_tv_to_the_remembered_source()
    {
        _fixture.Settings = _fixture.Settings with { PreviousTvSource = Core.Tv.TvSource.Hdmi(3) };

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Tv.SourceControl.Restored.ShouldBe([Core.Tv.TvSource.Hdmi(3)]);
        _fixture.Store.Current.PreviousTvSource.ShouldBeNull();
    }
}
