using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbControlTests
{
    private const string ConnectedOutput = "already connected to 192.168.1.50:5555";

    private readonly AdbFixture _fixture = new();

    [Fact]
    public async Task Hdmi_input_falls_back_to_a_keyevent_when_the_tv_lists_no_such_input()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty).Returns(0, ConnectedOutput).Returns(0, string.Empty);

        var result = await _fixture.CreateController().Input.SwitchToHdmiAsync(2, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines().ShouldContain("-s 192.168.1.50:5555 shell input keyevent KEYCODE_TV_INPUT_HDMI_2");
    }

    [Fact]
    public async Task Failed_keyevent_fails_the_input_step()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty).Returns(0, ConnectedOutput).Returns(1, "error: device offline");

        var result = await _fixture.CreateController().Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvInputSwitchFailed);
    }

    [Fact]
    public async Task Input_is_not_sent_when_the_tv_is_unreachable()
    {
        _fixture.Runner.Returns(0, "cannot connect to 192.168.1.50:5555");

        var result = await _fixture.CreateController().Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvUnreachable);
        _fixture.Runner.Commands.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Power_off_sends_the_sleep_keyevent()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty);

        var result = await _fixture.CreateController().Power.TurnOffAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[1].ShouldEndWith("keyevent KEYCODE_SLEEP");
    }

    [Fact]
    public async Task Wake_up_sends_the_wakeup_keyevent()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty);
        var result = await _fixture.CreateController().WakeUp.WakeUpAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[1].ShouldEndWith("keyevent KEYCODE_WAKEUP");
    }

    [Fact]
    public async Task Commands_run_through_the_adb_executable_from_the_settings()
    {
        const string CustomAdb = @"C:\Tools\platform-tools\adb.exe";
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty).Returns(0, ConnectedOutput).Returns(0, string.Empty);

        await _fixture.CreateController(adbPath: CustomAdb).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        _fixture.Runner.Commands.ShouldAllBe(command => command.FileName == CustomAdb);
    }

    [Fact]
    public async Task Commands_run_through_the_downloaded_adb_when_no_path_is_set()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, string.Empty);

        await _fixture.CreateController().Power.TurnOffAsync(CancellationToken.None);

        _fixture.Runner.Commands.ShouldAllBe(command => command.FileName == AdbFixture.Paths.Executable);
    }

    [Fact]
    public async Task Missing_custom_adb_executable_is_reported_as_not_installed()
    {
        var fixture = new AdbFixture(isAdbInstalled: false);

        var result = await fixture.CreateController(adbPath: @"C:\nowhere\adb.exe").Power.TurnOffAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
        fixture.Runner.Commands.ShouldBeEmpty();
    }

    [Fact]
    public void Controller_exposes_the_configured_connect_port()
    {
        _fixture.CreateController(connectPort: 5556).ControlPort.Value.ShouldBe(5556);
    }

    [Fact]
    public void Masked_command_description_hides_secret_arguments()
    {
        var command = new TvGameMode.Tv.AndroidAdb.Process.ProcessCommand(
            "adb",
            ["pair", "1.2.3.4:5", new TvGameMode.Tv.AndroidAdb.Process.ProcessArgument("123456", IsSecret: true)],
            new Dictionary<string, string>());

        command.Describe().ShouldBe("adb pair 1.2.3.4:5 ******");
    }

    [Fact]
    public async Task System_runner_reports_a_missing_executable_as_missing_adb()
    {
        var command = new TvGameMode.Tv.AndroidAdb.Process.ProcessCommand(
            Path.Combine(Path.GetTempPath(), "tvgamemode-no-such-adb.exe"),
            ["version"],
            new Dictionary<string, string>());

        var result = await new TvGameMode.Tv.AndroidAdb.Process.SystemProcessRunner().RunAsync(command, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
    }
}
