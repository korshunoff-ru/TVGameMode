using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbSourceAndSteamLinkTests
{
    private const string Connected = "already connected to 192.168.1.50:5555";
    private const string NoHdmiSession = "sessionStateMap: ITvInputSession -> SessionState";
    private const string ResumedApp = "  topResumedActivity=ActivityRecord{1a2b3c u0 com.netflix.ninja/.MainActivity t12}";

    private readonly AdbFixture _fixture = new();

    [Fact]
    public async Task Source_is_the_app_in_the_foreground_when_no_hdmi_input_is_open()
    {
        _fixture.Runner.Returns(0, Connected).Returns(0, NoHdmiSession).Returns(0, Connected).Returns(0, ResumedApp);

        var result = await _fixture.CreateController().Source.CaptureAsync(CancellationToken.None);

        result.Value.ShouldBe(TvSource.App("com.netflix.ninja"));
    }

    [Fact]
    public async Task Home_screen_is_opened_when_the_remembered_app_cannot_be_launched()
    {
        _fixture.Runner.Returns(0, Connected).Returns(0, "** No activities found to run, monkey aborted.").Returns(0, Connected);

        var result = await _fixture.CreateController().Source.RestoreAsync(TvSource.App("com.example.launcher"), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[^1].ShouldBe("-s 192.168.1.50:5555 shell input keyevent KEYCODE_HOME");
    }

    [Fact]
    public async Task Steam_link_is_launched_when_it_is_installed()
    {
        _fixture.Runner.Returns(0, Connected).Returns(0, "package:/data/app/steamlink/base.apk").Returns(0, Connected);

        var result = await _fixture.CreateController().SteamLink.OpenAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[^1].ShouldBe(
            "-s 192.168.1.50:5555 shell monkey -p com.valvesoftware.steamlink -c android.intent.category.LEANBACK_LAUNCHER 1");
    }

    [Fact]
    public async Task Steam_link_is_stopped_to_end_the_stream()
    {
        _fixture.Runner.Returns(0, Connected).Returns(0, string.Empty);

        var result = await _fixture.CreateController().SteamLink.CloseAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[^1].ShouldBe("-s 192.168.1.50:5555 shell am force-stop com.valvesoftware.steamlink");
    }

    [Fact]
    public async Task Missing_steam_link_is_reported_without_launching()
    {
        _fixture.Runner.Returns(0, Connected).Returns(1, string.Empty);

        var result = await _fixture.CreateController().SteamLink.OpenAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.SteamLinkMissing);
        _fixture.CommandLines().ShouldNotContain(line => line.Contains("monkey", StringComparison.Ordinal));
    }
}
