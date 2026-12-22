using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Tests.Settings;

public sealed class DefaultsTests
{
    private readonly AppSettings _settings = new();

    [Fact]
    public void Fresh_settings_are_not_configured_and_have_no_last_mode()
    {
        _settings.LastMode.ShouldBeNull();
        _settings.Displays.Pc.ShouldBeNull();
        _settings.Displays.Tv.ShouldBeNull();
        _settings.Combo.IsAssigned.ShouldBeFalse();
        _settings.SchemaVersion.ShouldBe(2);
    }

    [Fact]
    public void Pc_profile_uses_internal_topology_and_tv_profile_uses_external()
    {
        _settings.PcProfile.Topology.ShouldBe(Topology.Internal);
        _settings.TvProfile.Topology.ShouldBe(Topology.External);
        _settings.TvProfile.TvIsPrimary.ShouldBeTrue();
        _settings.TvProfile.Hdr.ShouldBe(HdrSetting.Keep);
    }

    [Fact]
    public void Timings_match_the_specification()
    {
        _settings.TvProfile.DisplayDelay.ShouldBe(TimeSpan.FromSeconds(2.0));
        _settings.SmartTv.BootWait.ShouldBe(TimeSpan.FromSeconds(5.0));
        _settings.App.HoldTime.ShouldBe(TimeSpan.FromSeconds(0.5));
    }

    [Fact]
    public void Smart_tv_is_disabled_with_wake_on_lan_and_adb_port_5555()
    {
        _settings.SmartTv.IsEnabled.ShouldBeFalse();
        _settings.SmartTv.WakeOnLan.ShouldBeTrue();
        _settings.SmartTv.TurnOffOnPc.ShouldBeFalse();
        _settings.SmartTv.Adb.ConnectPort.Value.ShouldBe(5555);
    }

    [Fact]
    public void Steam_defaults_match_the_specification()
    {
        _settings.Steam.Path.ShouldBeNull();
        _settings.Steam.StartIfClosed.ShouldBeTrue();
        _settings.Steam.BigPicture.ShouldBeTrue();
        _settings.Steam.CloseBigPictureOnPc.ShouldBeFalse();
    }

    [Fact]
    public void App_defaults_match_the_specification()
    {
        _settings.App.Autostart.ShouldBeTrue();
        _settings.App.StartMinimized.ShouldBeTrue();
        _settings.App.TrayIcon.ShouldBeTrue();
        _settings.App.CloseToTray.ShouldBeTrue();
        _settings.App.Notifications.ShouldBeTrue();
        _settings.App.Gamepad.IsAny.ShouldBeTrue();
        _settings.Audio.AlsoSetCommunications.ShouldBeFalse();
    }

    [Fact]
    public void Language_follows_the_system_by_default()
    {
        _settings.App.Language.ShouldBe("system");
    }

    [Fact]
    public void Volume_is_unchanged_by_default()
    {
        _settings.PcProfile.Volume.ShouldBeOfType<VolumeSetting.Unchanged>();
        _settings.TvProfile.Volume.ShouldBeOfType<VolumeSetting.Unchanged>();
    }
}
