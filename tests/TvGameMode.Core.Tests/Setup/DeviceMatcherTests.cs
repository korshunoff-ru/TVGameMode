using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Setup;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Setup;

public sealed class DeviceMatcherTests
{
    [Fact]
    public void Largest_hdmi_display_is_the_tv_and_the_other_one_is_the_monitor()
    {
        var matched = Match([Monitor("Dell", "HDMI", 61), Monitor("Mi TV", "HDMI", 138)], []);

        matched.Displays.Tv!.Name.ShouldBe("Mi TV");
        matched.Displays.Pc!.Name.ShouldBe("Dell");
    }

    [Fact]
    public void Larger_display_without_hdmi_is_not_taken_for_the_tv()
    {
        var matched = Match([Monitor("Odyssey", "DP", 124), Monitor("Mi TV", "HDMI", 81)], []);

        matched.Displays.Tv!.Name.ShouldBe("Mi TV");
    }

    [Fact]
    public void Dark_tv_reported_as_dvi_is_still_the_tv()
    {
        var matched = Match([Monitor("Dell", "HDMI", 61), Monitor("Mi TV", "DVI", 138)], []);

        matched.Displays.Tv!.Name.ShouldBe("Mi TV");
    }

    [Fact]
    public void Single_display_is_not_assigned_to_any_role()
    {
        var matched = Match([Monitor("Dell", "HDMI", 61)], []);

        matched.Displays.ShouldBe(new DisplayAssignment());
    }

    [Fact]
    public void Displays_without_hdmi_are_left_to_the_user()
    {
        var matched = Match([Monitor("Dell", "DP", 61), Monitor("LG", "DP", 81)], []);

        matched.Displays.ShouldBe(new DisplayAssignment());
    }

    [Fact]
    public void Tv_sound_is_found_by_the_name_and_pc_sound_is_the_default_device()
    {
        var matched = Match(
            [Monitor("Dell", "DP", 61), Monitor("Mi TV", "HDMI", 138)],
            [Endpoint("Speakers", isDefault: true), Endpoint("Mi TV (NVIDIA High Definition Audio)")]);

        matched.TvProfile.Audio!.Name.ShouldBe("Mi TV (NVIDIA High Definition Audio)");
        matched.PcProfile.Audio!.Name.ShouldBe("Speakers");
    }

    [Fact]
    public void Absent_sound_is_kept_only_for_a_connected_screen()
    {
        var tvSound = Endpoint("Mi TV (NVIDIA)") with { IsActive = false, IsPresent = false };
        var forgotten = Endpoint("Old headset") with { IsActive = false, IsPresent = false };

        ScreenSound.WithoutForgotten([tvSound, forgotten, Endpoint("Speakers")], [Monitor("Mi TV", "HDMI", 138)])
            .ShouldBe([tvSound, Endpoint("Speakers")]);
    }

    [Fact]
    public void Absent_copy_is_dropped_when_the_screen_already_has_a_sound()
    {
        var current = Endpoint("Dell (NVIDIA)");
        var forgotten = Endpoint("4 - Dell (AMD)") with { IsActive = false, IsPresent = false };

        ScreenSound.WithoutForgotten([current, forgotten], [Monitor("Dell", "DP", 61)]).ShouldBe([current]);
    }

    [Fact]
    public void Default_device_that_belongs_to_the_tv_is_not_taken_for_the_pc()
    {
        var matched = Match(
            [Monitor("Dell", "DP", 61), Monitor("Mi TV", "HDMI", 138)],
            [Endpoint("Speakers"), Endpoint("Mi TV (HDMI)", isDefault: true)]);

        matched.PcProfile.Audio.ShouldBeNull();
    }

    [Fact]
    public void Choices_made_by_the_user_are_kept()
    {
        var chosen = SettingsFactory.Configured();
        var devices = new ConnectedDevices([Monitor("Dell", "DP", 61), Monitor("Mi TV", "HDMI", 138)], [Endpoint("Speakers", isDefault: true)]);

        DeviceMatcher.FillMissing(chosen, devices).ShouldBe(chosen);
    }

    private static AppSettings Match(IReadOnlyList<MonitorInfo> monitors, IReadOnlyList<AudioEndpoint> endpoints) =>
        DeviceMatcher.FillMissing(new AppSettings(), new ConnectedDevices(monitors, endpoints));

    private static MonitorInfo Monitor(string name, string connector, int diagonal)
    {
        var mode = new VideoMode(SettingsFactory.Resolution("1920x1080"), 60);
        return new MonitorInfo(SettingsFactory.Monitor(name).Id, name, connector, mode, false, [mode]) { DiagonalCentimeters = diagonal };
    }

    private static AudioEndpoint Endpoint(string name, bool isDefault = false) =>
        new(SettingsFactory.Audio(name).Id, name, IsActive: true) { IsDefault = isDefault };
}
