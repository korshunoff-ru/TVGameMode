using System.Text.Json.Nodes;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Tests.Support;
using TvGameMode.Tv.WebOs;

namespace TvGameMode.Tv.Tests.WebOs;

public sealed class WebOsTests
{
    private static readonly TimeSpan ApprovalTimeout = TimeSpan.FromSeconds(30);

    private readonly DrivenTimeProvider _time = new();

    [Fact]
    public async Task Input_is_switched_with_the_stored_key_over_wss_on_port_3001()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.Registered, RecordedSsap.UnrelatedNotification, RecordedSsap.SwitchInputOk);
        var connector = new FakeWebSocketConnector(socket);

        var result = await CreateController(connector, new Secret(RecordedSsap.StoredKey)).Input.SwitchToHdmiAsync(2, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        connector.Connections.Single().ToString().ShouldBe("wss://192.168.1.50:3001/");
        var register = JsonNode.Parse(socket.Sent[0])!;
        register["type"]!.GetValue<string>().ShouldBe("register");
        register["payload"]!["client-key"]!.GetValue<string>().ShouldBe(RecordedSsap.StoredKey);
        var request = JsonNode.Parse(socket.Sent[1])!;
        request["uri"]!.GetValue<string>().ShouldBe("ssap://tv/switchInput");
        request["payload"]!["inputId"]!.GetValue<string>().ShouldBe("HDMI_2");
        socket.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Key_that_the_tv_no_longer_accepts_is_reported_as_invalid()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret("stale")).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingKeyInvalid);
        socket.Sent.Count.ShouldBe(1);
        socket.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Missing_key_is_reported_as_invalid_without_waiting_for_the_prompt()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown);

        var result = await CreateController(new FakeWebSocketConnector(socket), null).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingKeyInvalid);
    }

    [Fact]
    public async Task Error_reply_to_the_input_request_fails_the_step()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.Registered, RecordedSsap.SwitchInputError);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret(RecordedSsap.StoredKey)).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvInputSwitchFailed);
    }

    [Fact]
    public async Task Unreachable_tv_fails_the_step_with_the_connection_failure()
    {
        var result = await CreateController(new FakeWebSocketConnector(null), new Secret(RecordedSsap.StoredKey)).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvUnreachable);
    }

    [Fact]
    public async Task Tv_that_closes_the_socket_before_answering_the_input_request_fails_the_step()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.Registered, null);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret(RecordedSsap.StoredKey)).Input.SwitchToHdmiAsync(1, CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvInputSwitchFailed);
    }

    [Fact]
    public async Task Power_off_sends_turn_off_and_accepts_a_closing_socket_as_success()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.Registered, null);

        var result = await CreateController(new FakeWebSocketConnector(socket), new Secret(RecordedSsap.StoredKey)).Power.TurnOffAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        JsonNode.Parse(socket.Sent[1])!["uri"]!.GetValue<string>().ShouldBe("ssap://system/turnOff");
    }

    [Fact]
    public async Task Pairing_waits_for_the_prompt_and_returns_the_client_key()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown, RecordedSsap.Registered);

        var result = await CreateController(new FakeWebSocketConnector(socket), null).Pairing.PairAsync(NewPairingRequest(), CancellationToken.None);

        result.Value?.Credential?.Value.ShouldBe(RecordedSsap.StoredKey);
        JsonNode.Parse(socket.Sent[0])!["payload"]!["client-key"].ShouldBeNull();
    }

    [Fact]
    public async Task Pairing_declined_on_the_tv_is_rejected()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown, RecordedSsap.UserDenied);

        var result = await CreateController(new FakeWebSocketConnector(socket), null).Pairing.PairAsync(NewPairingRequest(), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingRejected);
    }

    [Fact]
    public async Task Pairing_without_an_answer_times_out_after_thirty_seconds()
    {
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown);
        var pairing = CreateController(new FakeWebSocketConnector(socket), null).Pairing.PairAsync(NewPairingRequest(), CancellationToken.None);

        var result = await _time.DriveAsync(pairing, ApprovalTimeout);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingTimedOut);
        socket.IsDisposed.ShouldBeTrue();
    }

    [Fact]
    public async Task Caller_cancellation_is_not_reported_as_a_pairing_timeout()
    {
        using var cancellation = new CancellationTokenSource();
        var socket = new ScriptedWebSocket(RecordedSsap.PromptShown);
        var pairing = CreateController(new FakeWebSocketConnector(socket), null).Pairing.PairAsync(NewPairingRequest(), cancellation.Token);

        await cancellation.CancelAsync();

        await Should.ThrowAsync<OperationCanceledException>(() => pairing);
    }

    [Fact]
    public void Controller_exposes_the_webos_control_port()
    {
        CreateController(new FakeWebSocketConnector(null), null).ControlPort.Value.ShouldBe(3001);
    }

    [Fact]
    public void Message_that_is_not_json_is_ignored()
    {
        WebOsMessage.Parse("not json").ShouldBeNull();
    }

    private static PairingRequest NewPairingRequest() => new(Ips.Tv, null, null);

    private ITvController CreateController(FakeWebSocketConnector connector, Secret? key)
    {
        var factory = new WebOsControllerFactory(connector, _time);
        var settings = new SmartTvSettings { Platform = TvPlatform.Webos, Ip = Ips.Tv };
        return factory.Create(new TvConnection(settings, key));
    }
}
