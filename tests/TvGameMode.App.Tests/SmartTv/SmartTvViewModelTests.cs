using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class SmartTvViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public SmartTvViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Fields_show_the_saved_smart_tv_settings()
    {
        _fixture.SmartTv.IsEnabled.ShouldBeTrue();
        _fixture.SmartTv.Ip.ShouldBe("192.168.1.42");
        _fixture.SmartTv.Mac.ShouldBe("A4:7E:39:1B:C2:08");
        _fixture.SmartTv.HdmiInputId.ShouldBe("2");
        _fixture.SmartTv.BootWaitSeconds.ShouldBe(5.0);
    }

    [Fact]
    public async Task Refreshing_marks_the_hdmi_input_the_tv_is_currently_on()
    {
        _fixture.Coordinator.Switch.Tv.InputReader.ActiveHdmi = 3;

        await _fixture.SmartTv.RefreshActiveInputCommand.ExecuteAsync(null);

        _fixture.SmartTv.HdmiOptions.Single(option => option.Status == DeviceStatus.Online).Id.ShouldBe("3");
    }

    [Fact]
    public async Task Hdmi_inputs_are_not_marked_when_the_tv_reports_no_active_input()
    {
        _fixture.Coordinator.Switch.Tv.InputReader.ActiveHdmi = null;

        await _fixture.SmartTv.RefreshActiveInputCommand.ExecuteAsync(null);

        _fixture.SmartTv.HdmiOptions.ShouldAllBe(option => option.Status == DeviceStatus.None);
    }

    [Fact]
    public async Task Hdmi_options_are_the_inputs_the_tv_reports_plus_the_saved_one()
    {
        _fixture.Coordinator.Switch.Tv.InputReader.AvailableHdmi = [1, 3];

        await _fixture.SmartTv.RefreshActiveInputCommand.ExecuteAsync(null);

        _fixture.SmartTv.HdmiOptions.Select(option => option.Id).ShouldBe(["1", "2", "3"]);
    }

    [Fact]
    public void Hdmi_options_default_to_four_inputs_before_the_tv_is_asked()
    {
        _fixture.SmartTv.HdmiOptions.Select(option => option.Id).ShouldBe(["1", "2", "3", "4"]);
    }

    [Fact]
    public void Editing_the_fields_changes_only_the_draft()
    {
        var saved = _fixture.Coordinator.Store.Current;

        _fixture.SmartTv.WakeOnLan = false;
        _fixture.SmartTv.BootWaitSeconds = 7.5;
        _fixture.SmartTv.HdmiInputId = "4";
        _fixture.SmartTv.TurnOffOnPc = true;

        _fixture.Session.Current.SmartTv.BootWait.ShouldBe(TimeSpan.FromSeconds(7.5));
        _fixture.Session.Current.SmartTv.HdmiInput.ShouldBe(4);
        _fixture.Session.Current.SmartTv.WakeOnLan.ShouldBeFalse();
        _fixture.Session.Current.SmartTv.TurnOffOnPc.ShouldBeTrue();
        _fixture.Coordinator.Store.Current.ShouldBe(saved);
    }

    [Fact]
    public void Mac_with_dashes_is_stored_in_canonical_form()
    {
        _fixture.SmartTv.Mac = "a4-7e-39-1b-c2-09";

        _fixture.Session.Current.SmartTv.Mac.ShouldBe(SettingsFactory.Mac("A4:7E:39:1B:C2:09"));
    }

    [Fact]
    public void Changing_the_ip_by_hand_drops_the_selected_tv_and_names_it_by_address()
    {
        _fixture.SmartTv.Ip = "192.168.1.50";

        _fixture.Session.Current.SmartTv.Name.ShouldBeNull();
        _fixture.Session.Current.SmartTv.Uuid.ShouldBeNull();
        TvDisplayName.Of(_fixture.Session.Current.SmartTv).ShouldBe("ТВ 192.168.1.50");
    }

    [Fact]
    public void Retyping_the_same_ip_keeps_the_selected_tv()
    {
        _fixture.SmartTv.Ip = "192.168.1.42";

        _fixture.Session.Current.SmartTv.Name.ShouldBe("LG OLED C3");
    }

    [Fact]
    public async Task Changing_the_ip_resets_the_pairing_status_and_returning_restores_it()
    {
        await StorePairingAsync(TvPlatform.Webos, "192.168.1.42");
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeTrue();

        _fixture.SmartTv.Ip = "192.168.1.50";
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeFalse();

        _fixture.SmartTv.Ip = "192.168.1.42";
        _fixture.SmartTv.Pairing.IsPaired.ShouldBeTrue();
    }

    [Fact]
    public async Task Pairing_is_kept_per_platform()
    {
        await StorePairingAsync(TvPlatform.Webos, "192.168.1.42");

        _fixture.SmartTv.Platform = TvPlatform.Tizen;

        _fixture.SmartTv.Pairing.IsPaired.ShouldBeFalse();
        _fixture.SmartTv.Pairing.StatusText.ShouldBe(Strings.PairingTizenUnpaired);
    }

    [Fact]
    public void Android_platform_shows_the_adb_fields_and_texts()
    {
        _fixture.SmartTv.Pairing.IsAndroid.ShouldBeFalse();

        _fixture.SmartTv.Platform = TvPlatform.Android;

        _fixture.SmartTv.Pairing.IsAndroid.ShouldBeTrue();
        _fixture.SmartTv.Pairing.Texts.Action.ShouldBe(Strings.PairingAndroidAction);
        _fixture.SmartTv.Pairing.AdbConnectPort.ShouldBe("5555");
    }

    [Fact]
    public async Task Invalid_address_blocks_saving_and_marks_the_fields()
    {
        _fixture.SmartTv.Ip = "192.168.1";
        _fixture.SmartTv.Mac = "not-a-mac";

        var result = await _fixture.Saver.SaveAsync(_fixture.Session, CancellationToken.None);

        result.Outcome.ShouldBe(SaveOutcome.Invalid);
        _fixture.SmartTv.IpError.ShouldBe(Strings.ErrorTvIp);
        _fixture.SmartTv.MacError.ShouldBe(Strings.ErrorTvMac);
    }

    [Fact]
    public async Task Disabled_smart_tv_does_not_validate_the_address()
    {
        _fixture.SmartTv.IsEnabled = false;
        _fixture.SmartTv.Ip = "garbage";

        var result = await _fixture.Saver.SaveAsync(_fixture.Session, CancellationToken.None);

        result.Outcome.ShouldNotBe(SaveOutcome.Invalid);
    }

    [Fact]
    public void Editing_a_field_clears_its_error()
    {
        _fixture.SmartTv.Ip = "bad";
        _fixture.Session.SetIssues([new(SettingsField.TvIp, SettingsIssueKind.Invalid)]);
        _fixture.SmartTv.IpError.ShouldNotBeNull();

        _fixture.SmartTv.Ip = "192.168.1.60";

        _fixture.SmartTv.IpError.ShouldBeNull();
    }

    [Fact]
    public void Adb_fields_accept_only_digits_up_to_their_length()
    {
        _fixture.SmartTv.Pairing.AdbPairPort = "37a1b9999";
        _fixture.SmartTv.Pairing.AdbPairingCode = "12 34-5678";

        _fixture.SmartTv.Pairing.AdbPairPort.ShouldBe("37199");
        _fixture.SmartTv.Pairing.AdbPairingCode.ShouldBe("123456");
    }

    [Fact]
    public void Adb_connect_port_edit_updates_the_draft_when_it_is_valid()
    {
        _fixture.SmartTv.Pairing.AdbConnectPort = "40000";

        _fixture.Session.Current.SmartTv.Adb.ConnectPort.Value.ShouldBe(40000);
    }

    private async Task StorePairingAsync(TvPlatform platform, string ip) =>
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with
            {
                Pairings = settings.Pairings.SetItem(new PairingKey(platform, SettingsFactory.Ip(ip)), new Secret("key")),
            },
            CancellationToken.None);
}
