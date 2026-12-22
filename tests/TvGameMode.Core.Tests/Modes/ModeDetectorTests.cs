using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Modes;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Modes;

public sealed class ModeDetectorTests
{
    private static readonly MonitorId Pc = SettingsFactory.Monitor("pc-monitor").Id;
    private static readonly MonitorId Tv = SettingsFactory.Monitor("tv-monitor").Id;

    [Fact]
    public void Only_tv_display_active_means_tv_mode() =>
        ModeDetector.Detect(SettingsFactory.Configured(), State([Tv], Tv)).ShouldBe(Mode.Tv);

    [Fact]
    public void Only_pc_monitor_active_means_pc_mode() =>
        ModeDetector.Detect(SettingsFactory.Configured(), State([Pc], Pc)).ShouldBe(Mode.Pc);

    [Fact]
    public void Extended_desktop_with_tv_as_primary_means_tv_mode()
    {
        var settings = Configured(tvTopology: Topology.Extend);

        ModeDetector.Detect(settings, State([Pc, Tv], Tv)).ShouldBe(Mode.Tv);
    }

    [Fact]
    public void Cloned_displays_matching_both_profiles_fall_back_to_last_mode()
    {
        var settings = Configured(Topology.Clone, Topology.Clone) with { LastMode = Mode.Pc };

        ModeDetector.Detect(settings, State([Pc, Tv], Pc, isCloned: true)).ShouldBe(Mode.Pc);
    }

    [Fact]
    public void Unrecognized_layout_falls_back_to_last_mode()
    {
        var settings = SettingsFactory.Configured() with { LastMode = Mode.Tv };

        ModeDetector.Detect(settings, State([Pc, Tv], Pc)).ShouldBe(Mode.Tv);
    }

    [Fact]
    public void Nothing_matches_and_no_last_mode_means_pc() =>
        ModeDetector.Detect(SettingsFactory.Configured(), State([Pc, Tv], Pc)).ShouldBe(Mode.Pc);

    [Fact]
    public void Main_screen_on_the_tv_without_a_last_mode_means_tv() =>
        ModeDetector.Detect(SettingsFactory.Configured(), State([Pc, Tv], Tv)).ShouldBe(Mode.Tv);

    [Fact]
    public void Clean_install_starts_in_pc_mode() =>
        ModeDetector.Detect(new AppSettings(), State([Pc], Pc)).ShouldBe(Mode.Pc);

    [Fact]
    public void Unconfigured_displays_fall_back_to_last_mode()
    {
        var settings = new AppSettings { LastMode = Mode.Tv };

        ModeDetector.Detect(settings, State([Pc], Pc)).ShouldBe(Mode.Tv);
    }

    private static AppSettings Configured(Topology pcTopology = Topology.Internal, Topology tvTopology = Topology.External)
    {
        var settings = SettingsFactory.Configured();
        return settings with
        {
            PcProfile = settings.PcProfile with { Topology = pcTopology },
            TvProfile = settings.TvProfile with { Topology = tvTopology },
        };
    }

    private static DisplayState State(MonitorId[] active, MonitorId? primary, bool isCloned = false) =>
        new(active, primary, isCloned);
}
