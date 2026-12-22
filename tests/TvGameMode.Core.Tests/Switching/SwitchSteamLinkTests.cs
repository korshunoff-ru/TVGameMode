using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Validation;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchSteamLinkTests
{
    private readonly SwitchFixture _fixture = new();

    public SwitchSteamLinkTests()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { UseSteamLink = true } };
        _fixture.Tv.SteamLinkApp.Connected = _fixture.Stream.Start;
    }

    [Fact]
    public async Task Switching_to_tv_opens_steam_link_without_touching_screens_or_audio()
    {
        var run = _fixture.RunAsync(Mode.Tv);
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(5, TimeSpan.FromSeconds(5));

        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Display.Applied.ShouldBeEmpty();
        _fixture.Audio.DefaultsSet.ShouldBeEmpty();
        _fixture.Steam.Launches.ShouldHaveSingleItem().InBigPicture.ShouldBeFalse();
        _fixture.Log.Entries.TakeLast(2).ShouldBe(["tv.steamlink.open", "tv.steamlink.connect"]);
    }

    [Fact]
    public async Task Switching_to_tv_fails_when_steam_link_cannot_be_opened()
    {
        _fixture.Tv.SteamLinkApp.OpenResult = StepResult.Failed(new StepFailure(FailureKind.SteamLinkMissing));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Failed);
        _fixture.Log.Entries.ShouldNotContain("tv.steamlink.connect");
    }

    [Fact]
    public async Task Switching_back_to_pc_returns_the_tv_source_without_touching_screens()
    {
        _fixture.Settings = _fixture.Settings with { PreviousTvSource = Core.Tv.TvSource.Hdmi(1) };

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Display.Applied.ShouldBeEmpty();
        _fixture.Tv.SourceControl.Restored.ShouldBe([Core.Tv.TvSource.Hdmi(1)]);
    }

    [Fact]
    public async Task Switching_back_to_pc_leaves_the_stream_before_closing_big_picture()
    {
        _fixture.Settings = _fixture.Settings with
        {
            PreviousTvSource = Core.Tv.TvSource.Hdmi(1),
            Steam = _fixture.Settings.Steam with { CloseBigPictureOnPc = true },
        };
        _fixture.Steam.State = SteamState.BigPicture;

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Log.Entries.ShouldBe(["steam.stop-streaming", "tv.steamlink.close", "tv.source.restore", "steam.close-bp"]);
    }

    [Fact]
    public async Task Pc_monitor_is_turned_off_after_steam_link_connects_when_asked()
    {
        TurnOffPcMonitor();

        var run = _fixture.RunAsync(Mode.Tv);
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(5, TimeSpan.FromSeconds(5));
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(7, TimeSpan.FromSeconds(5));
        await run;

        _fixture.Log.Entries.TakeLast(2).ShouldBe(["tv.steamlink.connect", "monitor.off"]);
    }

    [Fact]
    public async Task Pc_monitor_is_woken_first_when_returning()
    {
        TurnOffPcMonitor();

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Log.Entries[0].ShouldBe("monitor.on");
    }

    private void TurnOffPcMonitor() =>
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { TurnOffPcMonitor = true } };

    [Fact]
    public async Task Connect_is_pressed_again_and_the_switch_warns_when_no_stream_starts()
    {
        _fixture.Tv.SteamLinkApp.Connected = null;

        var run = _fixture.RunAsync(Mode.Tv);
        await _fixture.Time.AdvanceUntilCompletedAsync(run, TimeSpan.FromSeconds(1));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Log.Entries.Count(entry => entry == "tv.steamlink.connect").ShouldBe(2);
    }

    [Fact]
    public void Steam_link_needs_no_displays_and_no_audio()
    {
        var settings = _fixture.Settings with
        {
            Displays = _fixture.Settings.Displays with { Pc = null, Tv = null },
            PcProfile = _fixture.Settings.PcProfile with { Audio = null },
            TvProfile = _fixture.Settings.TvProfile with { Audio = null },
        };

        SettingsCompleteness.FindMissing(settings).ShouldBeEmpty();
    }
}
