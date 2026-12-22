using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbInputTests
{
    private const string ConnectedOutput = "already connected to 192.168.1.50:5555";

    private const string DumpWithoutSession = """
        UserState (0):
          inputMap: inputId -> TvInputState
            com.mediatek.tis/.CompositeInputService/HW5: info: TvInputInfo{id=com.mediatek.tis/.CompositeInputService/HW5, pkg=com.mediatek.tis, mLabel=AV, customLable=null}; state: 2
            com.mediatek.tis/.HdmiInputService/HW2: info: TvInputInfo{id=com.mediatek.tis/.HdmiInputService/HW2, pkg=com.mediatek.tis, mLabel=HDMI 1, customLable=null}; state: 0
            com.mediatek.tis/.HdmiInputService/HW3: info: TvInputInfo{id=com.mediatek.tis/.HdmiInputService/HW3, pkg=com.mediatek.tis, mLabel=HDMI 2, customLable=null}; state: 1
          sessionStateMap: ITvInputSession -> SessionState
        """;

    private const string DumpWithHdmiTwoSession = DumpWithoutSession + """

            android.os.Binder@ac71cbb: com.android.server.tv.TvInputManagerService$SessionState@d2a7a6b
              inputId: com.mediatek.tis/.HdmiInputService/HW3
              sessionId: 3e5bd957
        """;

    private const string RepeatedInputLine =
        "\n    com.mediatek.tis/.HdmiInputService/HW2: TvInputInfo{id=com.mediatek.tis/.HdmiInputService/HW2, pkg=com.mediatek.tis, mLabel=HDMI 1, customLable=null}";

    private readonly AdbFixture _fixture = new();

    [Fact]
    public async Task Hdmi_input_is_opened_through_the_passthrough_uri_of_the_matching_tv_input()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithoutSession).Returns(0, ConnectedOutput).Returns(0, string.Empty);

        var result = await _fixture.CreateController().Input.SwitchToHdmiAsync(2, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines()[^1].ShouldBe(
            "-s 192.168.1.50:5555 shell am start -a android.intent.action.VIEW -d content://android.media.tv/passthrough/com.mediatek.tis%2F.HdmiInputService%2FHW3");
    }

    [Fact]
    public async Task Failed_passthrough_start_fails_the_input_step()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithoutSession).Returns(0, ConnectedOutput).Returns(1, "error");

        var result = await _fixture.CreateController().Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvInputSwitchFailed);
    }

    [Fact]
    public async Task Active_input_is_the_hdmi_input_of_the_open_tv_session()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithHdmiTwoSession);

        var result = await _fixture.CreateController().ActiveInput.ReadAsync(CancellationToken.None);

        result.Value?.ActiveHdmi.ShouldBe(2);
    }

    [Fact]
    public async Task Available_inputs_are_the_hdmi_inputs_the_tv_lists()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithoutSession);

        var result = await _fixture.CreateController().ActiveInput.ReadAsync(CancellationToken.None);

        result.Value?.AvailableHdmi.ShouldBe([1, 2]);
    }

    [Fact]
    public async Task An_input_listed_twice_in_the_dump_is_counted_once()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithoutSession + RepeatedInputLine);

        var result = await _fixture.CreateController().ActiveInput.ReadAsync(CancellationToken.None);

        result.Value?.AvailableHdmi.ShouldBe([1, 2]);
    }

    [Fact]
    public async Task Active_input_is_unknown_when_no_tv_session_is_open()
    {
        _fixture.Runner.Returns(0, ConnectedOutput).Returns(0, DumpWithoutSession);

        var result = await _fixture.CreateController().ActiveInput.ReadAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value?.ActiveHdmi.ShouldBeNull();
    }

    [Fact]
    public async Task Active_input_reports_the_failure_when_the_tv_is_unreachable()
    {
        _fixture.Runner.Returns(0, "cannot connect to 192.168.1.50:5555");

        var result = await _fixture.CreateController().ActiveInput.ReadAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvUnreachable);
    }
}
