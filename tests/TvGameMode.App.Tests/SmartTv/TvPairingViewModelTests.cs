using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvPairingViewModelTests : IDisposable
{
    private static readonly PairingKey Key = new(SettingsFactory.Ip("192.168.1.42"));

    private readonly ShellFixture _fixture = new();

    public TvPairingViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private Task PairAsync() => _fixture.TvConnection.Pairing.PairCommand.ExecuteAsync(null);

    private void TypeCode()
    {
        _fixture.TvConnection.Pairing.AdbPairPort = "37123";
        _fixture.TvConnection.Pairing.AdbPairingCode = "123456";
    }

    private Core.Tests.Support.Fakes.FakeTvPairing Pairing => _fixture.Coordinator.Switch.Tv.PairingControl;

    [Fact]
    public async Task Pairing_stores_the_authorization_immediately()
    {
        TypeCode();
        await PairAsync();

        _fixture.Coordinator.Store.Current.Pairings[Key].ShouldBe(AdbAuthorization.Granted);
        _fixture.TvConnection.IsConnected.ShouldBeTrue();
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Pairing_is_requested_for_the_address_in_the_draft()
    {
        _fixture.SmartTv.Ip = "192.168.1.60";

        TypeCode();
        await PairAsync();

        Pairing.Requests.Single().Ip.ShouldBe(SettingsFactory.Ip("192.168.1.60"));
    }

    [Fact]
    public async Task Rejected_pairing_stores_nothing_and_shows_an_error()
    {
        Pairing.Outcome = Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingRejected));

        TypeCode();
        await PairAsync();

        _fixture.Coordinator.Store.Current.Pairings.ShouldBeEmpty();
        _fixture.TvConnection.IsConnected.ShouldBeFalse();
        _fixture.TvConnection.Pairing.FailureText.ShouldNotBeNullOrEmpty();
    }

    [Fact]
    public async Task Pairing_with_an_invalid_ip_does_not_contact_the_tv()
    {
        _fixture.SmartTv.Ip = "192.168";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.SmartTv.IpError.ShouldBe(Strings.ErrorTvIp);
    }

    [Fact]
    public async Task Android_pairing_sends_ports_and_code_then_marks_the_tv_authorized()
    {
        TypeCode();

        await PairAsync();

        var request = Pairing.Requests.Single();
        request.PairPort.ShouldBe(SettingsFactory.ControlPort(37123));
        request.Code.ShouldNotBeNull().Digits.ShouldBe("123456");
        _fixture.Coordinator.Store.Current.Pairings[Key].ShouldBe(AdbAuthorization.Granted);
    }

    [Fact]
    public async Task Successful_android_pairing_clears_the_one_time_port_and_code()
    {
        TypeCode();

        await PairAsync();

        _fixture.TvConnection.Pairing.AdbPairPort.ShouldBeEmpty();
        _fixture.TvConnection.Pairing.AdbPairingCode.ShouldBeEmpty();
    }

    [Fact]
    public async Task Failed_android_pairing_keeps_the_typed_code_for_another_attempt()
    {
        Pairing.Outcome = Result.Fail<PairingGrant>(new StepFailure(FailureKind.AdbPairingFailed));
        TypeCode();

        await PairAsync();

        _fixture.TvConnection.Pairing.AdbPairingCode.ShouldBe("123456");
        _fixture.TvConnection.IsConnected.ShouldBeFalse();
    }

    [Fact]
    public async Task Android_without_a_code_connects_with_the_confirmation_on_the_tv_screen()
    {
        await _fixture.TvConnection.Pairing.PairWithoutCodeCommand.ExecuteAsync(null);

        var request = Pairing.Requests.Single();
        request.Code.ShouldBeNull();
        request.PairPort.ShouldBeNull();
    }

    [Fact]
    public async Task Android_code_without_a_pairing_port_is_rejected_before_any_request()
    {
        _fixture.TvConnection.Pairing.AdbPairingCode = "123456";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.TvConnection.Pairing.AdbPairPortError.ShouldBe(Strings.ErrorPairPortRequired);
    }

    [Fact]
    public async Task Android_code_shorter_than_six_digits_is_rejected()
    {
        _fixture.TvConnection.Pairing.AdbPairPort = "37123";
        _fixture.TvConnection.Pairing.AdbPairingCode = "123";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.TvConnection.Pairing.AdbPairingCodeError.ShouldBe(Strings.ErrorPairingCode);
    }

    [Fact]
    public async Task Android_connect_port_outside_the_range_is_rejected()
    {
        _fixture.TvConnection.Pairing.AdbConnectPort = "99999";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.TvConnection.Pairing.AdbConnectPortError.ShouldBe(Strings.ErrorPort);
    }

    [Fact]
    public void Browsing_for_adb_puts_the_chosen_file_into_the_draft()
    {
        _fixture.Files.Add(@"C:\Tools\platform-tools\adb.exe");
        _fixture.Picker.AdbResult = @"C:\Tools\platform-tools\adb.exe";

        _fixture.TvConnection.Pairing.BrowseAdbCommand.Execute(null);

        _fixture.TvConnection.Pairing.AdbPath.ShouldBe(@"C:\Tools\platform-tools\adb.exe");
        _fixture.Session.Current.SmartTv.Adb.Path.ShouldBe(@"C:\Tools\platform-tools\adb.exe");
    }

    [Fact]
    public void Cancelled_adb_browse_keeps_the_current_path()
    {
        _fixture.Files.Add(@"C:\Tools\adb.exe");
        _fixture.TvConnection.Pairing.AdbPath = @"C:\Tools\adb.exe";
        _fixture.Picker.AdbResult = null;

        _fixture.TvConnection.Pairing.BrowseAdbCommand.Execute(null);

        _fixture.TvConnection.Pairing.AdbPath.ShouldBe(@"C:\Tools\adb.exe");
    }

    [Fact]
    public void Clearing_the_adb_path_returns_to_the_downloaded_copy()
    {
        _fixture.Files.Add(@"C:\Tools\adb.exe");
        _fixture.TvConnection.Pairing.AdbPath = @"C:\Tools\adb.exe";

        _fixture.TvConnection.Pairing.AdbPath = "  ";

        _fixture.Session.Current.SmartTv.Adb.Path.ShouldBeNull();
    }

    [Fact]
    public async Task Pairing_uses_the_adb_path_from_the_settings()
    {
        _fixture.Files.Add(@"C:\Tools\adb.exe");
        _fixture.TvConnection.Pairing.AdbPath = @"C:\Tools\adb.exe";

        TypeCode();
        await PairAsync();

        _fixture.TvFactory.Connections.Single().Settings.Adb.Path.ShouldBe(@"C:\Tools\adb.exe");
    }

    [Fact]
    public async Task Pairing_uses_the_connect_port_from_the_draft_for_android()
    {
        _fixture.TvConnection.Pairing.AdbConnectPort = "40000";

        TypeCode();
        await PairAsync();

        _fixture.TvFactory.Connections.Single().Settings.Adb.ConnectPort.Value.ShouldBe(40000);
    }

    [Fact]
    public void Missing_adb_file_is_marked_and_not_stored()
    {
        _fixture.TvConnection.Pairing.AdbPath = @"C:\Nowhere\adb.exe";

        _fixture.TvConnection.Pairing.AdbPathError.ShouldBe(Strings.ErrorAdbPath);
        _fixture.Coordinator.Store.Current.SmartTv.Adb.Path.ShouldBeNull();
    }

    [Fact]
    public async Task Empty_code_fields_are_marked_before_any_request()
    {
        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.TvConnection.Pairing.AdbPairingCodeError.ShouldNotBeNull();
        _fixture.TvConnection.Pairing.AdbPairPortError.ShouldNotBeNull();
    }
}
