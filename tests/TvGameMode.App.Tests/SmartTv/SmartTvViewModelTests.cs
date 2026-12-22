using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class SmartTvViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public SmartTvViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Fields_show_the_saved_smart_tv_settings()
    {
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

        _fixture.Session.Current.SmartTv.Name.ShouldBe("Mi TV 4S");
    }

    [Fact]
    public void Adb_fields_accept_only_digits_up_to_their_length()
    {
        _fixture.TvConnection.Pairing.AdbPairPort = "37a1b9999";
        _fixture.TvConnection.Pairing.AdbPairingCode = "12 34-5678";

        _fixture.TvConnection.Pairing.AdbPairPort.ShouldBe("37199");
        _fixture.TvConnection.Pairing.AdbPairingCode.ShouldBe("123456");
    }

    [Fact]
    public void Adb_connect_port_edit_updates_the_draft_when_it_is_valid()
    {
        _fixture.TvConnection.Pairing.AdbConnectPort = "40000";

        _fixture.Session.Current.SmartTv.Adb.ConnectPort.Value.ShouldBe(40000);
    }

    [Fact]
    public void Editing_the_fields_stores_them_at_once()
    {
        _fixture.SmartTv.WakeOnLan = false;
        _fixture.SmartTv.BootWaitSeconds = 7.5;
        _fixture.SmartTv.HdmiInputId = "4";

        var stored = _fixture.Coordinator.Store.Current.SmartTv;
        stored.BootWait.ShouldBe(TimeSpan.FromSeconds(7.5));
        stored.HdmiInput.ShouldBe(4);
        stored.WakeOnLan.ShouldBeFalse();
    }

    [Fact]
    public void Invalid_address_is_marked_and_the_stored_one_is_kept()
    {
        _fixture.SmartTv.Ip = "192.168.1";
        _fixture.SmartTv.Mac = "not-a-mac";

        _fixture.SmartTv.IpError.ShouldBe(Strings.ErrorTvIp);
        _fixture.SmartTv.MacError.ShouldBe(Strings.ErrorTvMac);
        _fixture.SmartTv.Ip.ShouldBe("192.168.1");
        _fixture.Coordinator.Store.Current.SmartTv.Ip.ShouldBe(SettingsFactory.Ip("192.168.1.42"));
    }

    [Fact]
    public void Correcting_a_field_clears_its_error()
    {
        _fixture.SmartTv.Ip = "bad";

        _fixture.SmartTv.Ip = "192.168.1.60";

        _fixture.SmartTv.IpError.ShouldBeNull();
        _fixture.Coordinator.Store.Current.SmartTv.Ip.ShouldBe(SettingsFactory.Ip("192.168.1.60"));
    }

    [Fact]
    public void Turning_on_without_a_mac_explains_what_is_missing()
    {
        _fixture.SmartTv.Mac = string.Empty;

        _fixture.SmartTv.WakeHint.ShouldBe(Strings.TvMacMissing);
    }
}
