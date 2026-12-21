using System.Text.Json.Nodes;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Tests.Support;
using TvGameMode.Tv.Tizen;

namespace TvGameMode.Tv.Tests.Tizen;

public sealed class TizenTests
{
    private const string Connected = """{"data":{"clients":[{"attributes":{"name":"VGFtZQ=="},"connectTime":1700000000,"deviceName":"VGFtZQ==","id":"abc","isHost":false}],"id":"abc","token":"13579246"},"event":"ms.channel.connect"}""";
    private const string ConnectedWithoutToken = """{"data":{"clients":[],"id":"abc"},"event":"ms.channel.connect"}""";
    private const string Unauthorized = """{"data":{"message":"This app doesn't have permission"},"event":"ms.channel.unauthorized"}""";
    private const string TimedOut = """{"event":"ms.channel.timeOut"}""";
    private const string ReadyNotice = """{"event":"ms.channel.ready"}""";
    private const string DeviceInfoCycleOnly = """{"device":{"modelName":"UE40CYCLE_1","name":"TV"}}""";

    private static readonly TimeSpan ApprovalTimeout = TimeSpan.FromSeconds(30);

    private readonly DrivenTimeProvider _time = new();
    private readonly FakeTextHttpClient _http = new();

    [Fact]
    public async Task Input_key_is_sent_over_the_remote_control_channel_with_the_stored_token()
    {
        var socket = new ScriptedWebSocket(ReadyNotice, Connected);
        var connector = new FakeWebSocketConnector(socket);

        var result = await CreateController(connector, new Secret("13579246")).Input.SwitchToHdmiAsync(3, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        var address = connector.Connections.Single();
        address.Host.ShouldBe("192.168.1.50");
        address.Port.ShouldBe(8002);
        address.AbsolutePath.ShouldBe("/api/v2/channels/samsung.remote.control");
        address.Query.ShouldBe("?name=VHZHYW1lTW9kZQ%3D%3D&token=13579246");
        var key = JsonNode.Parse(socket.Sent.Single())!;
        key["method"]!.GetValue<string>().ShouldBe("ms.remote.control");
        key["params"]!["DataOfCmd"]!.GetValue<string>().ShouldBe("KEY_HDMI3");
        key["params"]!["TypeOfRemote"]!.GetValue<string>().ShouldBe("SendRemoteKey");
        socket.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Rejected_token_is_reported_as_invalid()
    {
        var socket = new ScriptedWebSocket(Unauthorized);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret("old")).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingKeyInvalid);
        socket.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task Missing_token_is_reported_as_invalid_without_connecting()
    {
        var connector = new FakeWebSocketConnector(new ScriptedWebSocket());

        var result = await CreateController(connector, null).Power.TurnOffAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingKeyInvalid);
        connector.Connections.ShouldBeEmpty();
    }

    [Fact]
    public async Task Unreachable_tv_fails_the_step()
    {
        var result = await CreateController(new FakeWebSocketConnector(null), new Secret("t")).Power.TurnOffAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvUnreachable);
    }

    [Fact]
    public async Task Power_off_sends_the_power_key()
    {
        var socket = new ScriptedWebSocket(Connected);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret("t")).Power.TurnOffAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        JsonNode.Parse(socket.Sent.Single())!["params"]!["DataOfCmd"]!.GetValue<string>().ShouldBe("KEY_POWER");
    }

    [Fact]
    public async Task Model_with_cycle_only_hdmi_key_returns_a_typed_warning_and_sends_nothing()
    {
        _http.Responses["http://192.168.1.50:8001/api/v2/"] = DeviceInfoCycleOnly;
        var socket = new ScriptedWebSocket(Connected);
        var rules = new TizenModelRules(["UE40CYCLE"]);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret("t"), rules).Input.SwitchToHdmiAsync(2, CancellationToken.None);

        result.Status.ShouldBe(StepStatus.Warning);
        result.Failure?.Kind.ShouldBe(FailureKind.TvDirectInputUnsupported);
        socket.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task Unknown_model_is_assumed_to_support_direct_selection()
    {
        var socket = new ScriptedWebSocket(Connected);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret("t")).Input.SwitchToHdmiAsync(2, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Pairing_returns_the_token_issued_after_the_user_allows_the_request()
    {
        var socket = new ScriptedWebSocket(Connected);
        var connector = new FakeWebSocketConnector(socket);

        var result = await CreateController(connector, null).Pairing.PairAsync(NewRequest(), CancellationToken.None);

        result.Value?.Credential?.Value.ShouldBe("13579246");
        connector.Connections.Single().Query.ShouldNotContain("token");
    }

    [Fact]
    public async Task Pairing_denied_on_the_tv_is_rejected()
    {
        var result = await CreateController(new FakeWebSocketConnector(new ScriptedWebSocket(Unauthorized)), null).Pairing.PairAsync(NewRequest(), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingRejected);
    }

    [Fact]
    public async Task Pairing_without_a_token_in_the_answer_is_rejected()
    {
        var result = await CreateController(new FakeWebSocketConnector(new ScriptedWebSocket(ConnectedWithoutToken)), null).Pairing.PairAsync(NewRequest(), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingRejected);
    }

    [Fact]
    public async Task Pairing_timed_out_event_from_the_tv_is_reported_as_timeout()
    {
        var result = await CreateController(new FakeWebSocketConnector(new ScriptedWebSocket(TimedOut)), null).Pairing.PairAsync(NewRequest(), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingTimedOut);
    }

    [Fact]
    public async Task Pairing_without_an_answer_times_out_after_thirty_seconds()
    {
        var pairing = CreateController(new FakeWebSocketConnector(new ScriptedWebSocket()), null).Pairing.PairAsync(NewRequest(), CancellationToken.None);

        var result = await _time.DriveAsync(pairing, ApprovalTimeout);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingTimedOut);
    }

    [Fact]
    public void Controller_exposes_the_tizen_control_port()
    {
        CreateController(new FakeWebSocketConnector(null), null).ControlPort.Value.ShouldBe(8002);
    }

    [Fact]
    public void Message_that_is_not_json_is_ignored()
    {
        TizenMessage.Parse("not json").ShouldBeNull();
    }

    private static PairingRequest NewRequest() => new(Ips.Tv, null, null);

    private ITvController CreateController(FakeWebSocketConnector connector, Secret? token, TizenModelRules? rules = null)
    {
        var capability = new DeviceInfoInputCapability(_http, rules ?? TizenModelRules.Default);
        var factory = new TizenControllerFactory(connector, capability, _time);
        var settings = new SmartTvSettings { Platform = TvPlatform.Tizen, Ip = Ips.Tv };
        return factory.Create(new TvConnection(settings, token));
    }
}
