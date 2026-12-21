using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvPairingViewModelTests : IDisposable
{
    private static readonly PairingKey WebOsKey = new(TvPlatform.Webos, SettingsFactory.Ip("192.168.1.42"));
    private static readonly PairingKey AndroidKey = new(TvPlatform.Android, SettingsFactory.Ip("192.168.1.42"));

    private readonly ShellFixture _fixture = new();

    public TvPairingViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private Task PairAsync() => _fixture.SmartTv.Pairing.PairCommand.ExecuteAsync(null);

    private Core.Tests.Support.Fakes.FakeTvPairing Pairing => _fixture.Coordinator.Switch.Tv.PairingControl;

    [Fact]
    public async Task Webos_pairing_stores_the_key_immediately_without_saving_settings()
    {
        Pairing.Outcome = Result.Ok(new PairingGrant(new Secret("client-key")));

        await PairAsync();

        _fixture.Coordinator.Store.Current.Pairings[WebOsKey].Value.ShouldBe("client-key");
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeTrue();
        _fixture.SmartTv.Pairing.StatusText.ShouldBe(Strings.PairingWebOsPaired);
        _fixture.Session.IsDirty.ShouldBeFalse();
    }

    [Fact]
    public async Task Pairing_is_requested_for_the_address_in_the_draft()
    {
        _fixture.SmartTv.Ip = "192.168.1.60";

        await PairAsync();

        Pairing.Requests.Single().Ip.ShouldBe(SettingsFactory.Ip("192.168.1.60"));
    }

    [Fact]
    public async Task Webos_pairing_tells_the_user_to_confirm_on_the_tv_and_then_reports_success()
    {
        await PairAsync();

        _fixture.Toasts.Toasts.Select(toast => toast.Title).ShouldBe([Strings.ToastPairingWaitTitle, Strings.ToastPairedTitle]);
    }

    [Fact]
    public async Task Rejected_pairing_stores_nothing_and_shows_an_error()
    {
        Pairing.Outcome = Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingRejected));

        await PairAsync();

        _fixture.Coordinator.Store.Current.Pairings.ShouldBeEmpty();
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeFalse();
        var error = _fixture.Toasts.Toasts.Last();
        error.Kind.ShouldBe(ToastKind.Error);
        error.Title.ShouldBe(Strings.ToastPairingRejectedTitle);
    }

    [Fact]
    public async Task Pairing_with_an_invalid_ip_does_not_contact_the_tv()
    {
        _fixture.SmartTv.Ip = "192.168";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.SmartTv.IpError.ShouldBe(Strings.ErrorTvIp);
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastIpMissingTitle);
    }

    [Fact]
    public async Task Android_pairing_sends_ports_and_code_then_marks_the_tv_authorized()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPairPort = "37123";
        _fixture.SmartTv.Pairing.AdbPairingCode = "123456";

        await PairAsync();

        var request = Pairing.Requests.Single();
        request.PairPort.ShouldBe(SettingsFactory.ControlPort(37123));
        request.Code.ShouldNotBeNull().Digits.ShouldBe("123456");
        _fixture.Coordinator.Store.Current.Pairings[AndroidKey].ShouldBe(AdbAuthorization.Granted);
        _fixture.SmartTv.Pairing.StatusText.ShouldBe(Strings.PairingAndroidPaired);
    }

    [Fact]
    public async Task Successful_android_pairing_clears_the_one_time_port_and_code()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPairPort = "37123";
        _fixture.SmartTv.Pairing.AdbPairingCode = "123456";

        await PairAsync();

        _fixture.SmartTv.Pairing.AdbPairPort.ShouldBeEmpty();
        _fixture.SmartTv.Pairing.AdbPairingCode.ShouldBeEmpty();
    }

    [Fact]
    public async Task Failed_android_pairing_keeps_the_typed_code_for_another_attempt()
    {
        Pairing.Outcome = Result.Fail<PairingGrant>(new StepFailure(FailureKind.AdbPairingFailed));
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPairPort = "37123";
        _fixture.SmartTv.Pairing.AdbPairingCode = "123456";

        await PairAsync();

        _fixture.SmartTv.Pairing.AdbPairingCode.ShouldBe("123456");
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeFalse();
    }

    [Fact]
    public async Task Android_without_a_code_connects_with_the_confirmation_on_the_tv_screen()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;

        await PairAsync();

        var request = Pairing.Requests.Single();
        request.Code.ShouldBeNull();
        request.PairPort.ShouldBeNull();
    }

    [Fact]
    public async Task Android_code_without_a_pairing_port_is_rejected_before_any_request()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPairingCode = "123456";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.SmartTv.Pairing.AdbPairPortError.ShouldBe(Strings.ErrorPairPortRequired);
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastAdbFieldsTitle);
    }

    [Fact]
    public async Task Android_code_shorter_than_six_digits_is_rejected()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPairPort = "37123";
        _fixture.SmartTv.Pairing.AdbPairingCode = "123";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.SmartTv.Pairing.AdbPairingCodeError.ShouldBe(Strings.ErrorPairingCode);
    }

    [Fact]
    public async Task Android_connect_port_outside_the_range_is_rejected()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbConnectPort = "99999";

        await PairAsync();

        Pairing.Requests.ShouldBeEmpty();
        _fixture.SmartTv.Pairing.AdbConnectPortError.ShouldBe(Strings.ErrorPort);
    }

    [Fact]
    public void Browsing_for_adb_puts_the_chosen_file_into_the_draft()
    {
        _fixture.Picker.AdbResult = @"C:\Tools\platform-tools\adb.exe";

        _fixture.SmartTv.Pairing.BrowseAdbCommand.Execute(null);

        _fixture.SmartTv.Pairing.AdbPath.ShouldBe(@"C:\Tools\platform-tools\adb.exe");
        _fixture.Session.Current.SmartTv.Adb.Path.ShouldBe(@"C:\Tools\platform-tools\adb.exe");
    }

    [Fact]
    public void Cancelled_adb_browse_keeps_the_current_path()
    {
        _fixture.SmartTv.Pairing.AdbPath = @"C:\Tools\adb.exe";
        _fixture.Picker.AdbResult = null;

        _fixture.SmartTv.Pairing.BrowseAdbCommand.Execute(null);

        _fixture.SmartTv.Pairing.AdbPath.ShouldBe(@"C:\Tools\adb.exe");
    }

    [Fact]
    public void Clearing_the_adb_path_returns_to_the_downloaded_copy()
    {
        _fixture.SmartTv.Pairing.AdbPath = @"C:\Tools\adb.exe";

        _fixture.SmartTv.Pairing.AdbPath = "  ";

        _fixture.Session.Current.SmartTv.Adb.Path.ShouldBeNull();
    }

    [Fact]
    public async Task Missing_adb_file_blocks_saving_and_is_marked_on_the_field()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPath = @"C:\Nowhere\adb.exe";

        var result = await _fixture.Saver.SaveAsync(_fixture.Session, CancellationToken.None);

        result.Outcome.ShouldBe(ViewModels.Settings.SaveOutcome.Invalid);
        _fixture.SmartTv.Pairing.AdbPathError.ShouldBe(Strings.ErrorAdbPath);
    }

    [Fact]
    public async Task Pairing_uses_the_adb_path_from_the_unsaved_draft()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbPath = @"C:\Tools\adb.exe";
        _fixture.Files.Add(@"C:\Tools\adb.exe");

        await PairAsync();

        _fixture.TvFactory.Connections.Single().Settings.Adb.Path.ShouldBe(@"C:\Tools\adb.exe");
    }

    [Fact]
    public async Task Pairing_uses_the_connect_port_from_the_draft_for_android()
    {
        _fixture.SmartTv.Platform = TvPlatform.Android;
        _fixture.SmartTv.Pairing.AdbConnectPort = "40000";

        await PairAsync();

        _fixture.TvFactory.Connections.Single().Settings.Adb.ConnectPort.Value.ShouldBe(40000);
    }
}
