using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Dashboard;

public sealed class ProfileCardFormatterTests
{
    [Fact]
    public void Video_row_shows_resolution_refresh_and_hdr()
    {
        var settings = WithTv(SettingsFactory.Configured(), profile => profile with
        {
            Resolution = SettingsFactory.Resolution("3840x2160"),
            RefreshHz = 120,
            Hdr = HdrSetting.On,
        });

        var content = ProfileCardFormatter.Format(settings, Mode.Tv);

        content.Video.ShouldBe(new FieldText("3840×2160 @ 120 Hz • HDR"));
    }

    [Fact]
    public void Video_row_without_changes_is_muted()
    {
        var content = ProfileCardFormatter.Format(SettingsFactory.Configured(), Mode.Pc);

        content.Video.ShouldBe(new FieldText(Strings.ValueUnchanged, ValueTone.Muted));
    }

    [Fact]
    public void Volume_row_shows_the_level_and_fills_the_bar()
    {
        var settings = WithTv(SettingsFactory.Configured(), profile => profile with { Volume = SettingsFactory.VolumeLevel(55) });

        var content = ProfileCardFormatter.Format(settings, Mode.Tv);

        content.Volume.Text.ShouldBe("55%");
        content.VolumeFraction.ShouldBe(0.55, 0.0001);
    }

    [Fact]
    public void Volume_row_without_changes_says_so_and_leaves_the_bar_empty()
    {
        var content = ProfileCardFormatter.Format(SettingsFactory.Configured(), Mode.Pc);

        content.Volume.ShouldBe(new FieldText(Strings.ValueUnchanged, ValueTone.Muted));
        content.VolumeFraction.ShouldBe(0);
    }

    [Fact]
    public void Tv_power_row_describes_wake_on_lan_input_and_power_off()
    {
        var settings = SettingsFactory.Configured() with
        {
            SmartTv = new SmartTvSettings { IsEnabled = true, Name = "LG OLED C3", HdmiInput = 2, TurnOffOnPc = true },
        };

        var content = ProfileCardFormatter.Format(settings, Mode.Tv);

        content.Power.ShouldBe(new FieldText("WoL вкл • HDMI 2 • выкл. на ПК", ValueTone.Positive));
        content.Subtitle.ShouldBe("LG OLED C3 • HDMI 2");
    }

    [Fact]
    public void Tv_power_row_is_muted_without_network_control()
    {
        var content = ProfileCardFormatter.Format(SettingsFactory.Configured(), Mode.Tv);

        content.Power.ShouldBe(new FieldText(Strings.PowerDisabled, ValueTone.Muted));
    }

    [Fact]
    public void Pc_card_has_no_power_row()
    {
        ProfileCardFormatter.Format(SettingsFactory.Configured(), Mode.Pc).Power.ShouldBeNull();
    }

    [Theory]
    [InlineData(true, true, "Big Picture")]
    [InlineData(false, true, "Запуск без BP")]
    [InlineData(false, false, "Не трогать")]
    public void Tv_steam_row_follows_the_steam_options(bool bigPicture, bool startIfClosed, string expected)
    {
        var settings = SettingsFactory.Configured() with
        {
            Steam = new SteamSettings { BigPicture = bigPicture, StartIfClosed = startIfClosed },
        };

        ProfileCardFormatter.Format(settings, Mode.Tv).Steam.Text.ShouldBe(expected);
    }

    [Theory]
    [InlineData(true, "Закрыть Big Picture")]
    [InlineData(false, "Не трогать")]
    public void Pc_steam_row_follows_the_close_big_picture_option(bool closeBigPicture, string expected)
    {
        var settings = SettingsFactory.Configured() with
        {
            Steam = new SteamSettings { CloseBigPictureOnPc = closeBigPicture },
        };

        ProfileCardFormatter.Format(settings, Mode.Pc).Steam.Text.ShouldBe(expected);
    }

    [Theory]
    [InlineData(Topology.Internal, "Только ПК")]
    [InlineData(Topology.External, "Только ТВ")]
    [InlineData(Topology.Extend, "Расширить")]
    [InlineData(Topology.Clone, "Дублировать")]
    public void Screen_row_names_the_topology(Topology topology, string expected)
    {
        var settings = WithTv(SettingsFactory.Configured(), profile => profile with { Topology = topology });

        ProfileCardFormatter.Format(settings, Mode.Tv).Screen.Text.ShouldBe(expected);
    }

    private static AppSettings WithTv(AppSettings settings, Func<ProfileSettings, ProfileSettings> change) =>
        settings with { TvProfile = change(settings.TvProfile) };
}
