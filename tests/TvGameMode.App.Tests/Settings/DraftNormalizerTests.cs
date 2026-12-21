using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Settings;

public sealed class DraftNormalizerTests
{
    [Fact]
    public void Profile_of_a_disconnected_monitor_is_left_untouched()
    {
        var settings = SettingsFactory.Configured() with
        {
            TvProfile = SettingsFactory.Configured().TvProfile with { Resolution = SettingsFactory.Resolution("3840x2160"), RefreshHz = 120, Hdr = HdrSetting.On },
        };

        DraftNormalizer.Normalize(settings, []).ShouldBe(settings);
    }

    [Fact]
    public void Supported_resolution_and_hdr_are_kept()
    {
        var mode = new VideoMode(SettingsFactory.Resolution("3840x2160"), 120);
        var monitor = new MonitorInfo(SettingsFactory.Monitor("tv-monitor").Id, "tv", "HDMI", mode, true, [mode]);
        var settings = SettingsFactory.Configured() with
        {
            TvProfile = SettingsFactory.Configured().TvProfile with { Resolution = mode.Resolution, RefreshHz = 120, Hdr = HdrSetting.On },
        };

        DraftNormalizer.Normalize(settings, [monitor]).ShouldBe(settings);
    }

    [Fact]
    public void Unsupported_resolution_and_hdr_are_reset_for_a_connected_monitor()
    {
        var mode = new VideoMode(SettingsFactory.Resolution("1920x1080"), 60);
        var monitor = new MonitorInfo(SettingsFactory.Monitor("tv-monitor").Id, "tv", "HDMI", mode, false, [mode]);
        var settings = SettingsFactory.Configured() with
        {
            TvProfile = SettingsFactory.Configured().TvProfile with { Resolution = SettingsFactory.Resolution("3840x2160"), RefreshHz = 120, Hdr = HdrSetting.On },
        };

        var normalized = DraftNormalizer.Normalize(settings, [monitor]).TvProfile;

        normalized.Resolution.ShouldBeNull();
        normalized.RefreshHz.ShouldBeNull();
        normalized.Hdr.ShouldBe(HdrSetting.Keep);
    }
}
