using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Settings;

public sealed class DevicesViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public DevicesViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void The_monitor_chosen_for_one_role_is_disabled_for_the_other()
    {
        var pcOptions = _fixture.Devices.PcMonitorOptions;

        pcOptions.Single(option => option.Id == "tv-monitor").DisabledReason.ShouldBe(Strings.MonitorTakenAsTv);
        pcOptions.Single(option => option.Id == "pc-monitor").IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public void Selecting_a_monitor_that_is_taken_by_the_other_role_is_ignored()
    {
        _fixture.Devices.PcMonitorId = "tv-monitor";

        _fixture.Session.Current.Displays.Pc!.Id.Value.ShouldBe("pc-monitor");
    }

    [Fact]
    public void Changing_a_monitor_is_stored_and_frees_the_previous_one_for_the_other_role()
    {
        AddMonitor("spare-monitor", supportsHdr: false, mode: "1920x1080");

        _fixture.Devices.PcMonitorId = "spare-monitor";

        _fixture.Session.Current.Displays.Pc!.Id.Value.ShouldBe("spare-monitor");
        _fixture.Devices.TvMonitorOptions.Single(option => option.Id == "pc-monitor").IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public void Saved_monitor_that_is_not_connected_stays_selectable_as_offline()
    {
        _fixture.Coordinator.Switch.Display.Monitors = [];
        _fixture.RefreshDevices();

        var option = _fixture.Devices.PcMonitorOptions.Single(candidate => candidate.Id == "pc-monitor");

        option.Status.ShouldBe(TvGameMode.App.ViewModels.Common.DeviceStatus.Offline);
        _fixture.Devices.PcMonitorId.ShouldBe("pc-monitor");
    }

    [Fact]
    public void Resolution_options_come_from_the_display_of_the_profile()
    {
        AddMonitor("spare-monitor", supportsHdr: false, mode: "1920x1080");
        _fixture.Devices.PcMonitorId = "spare-monitor";

        var ids = _fixture.Devices.PcProfile.ResolutionOptions.Select(option => option.Id);

        ids.ShouldBe([VideoModeIds.Unchanged, "1920x1080@60"]);
    }

    [Fact]
    public void Resolution_that_the_new_display_does_not_support_is_reset()
    {
        _fixture.Devices.TvProfile.ResolutionId = "3840x2160@60";
        _fixture.Devices.TvProfile.ResolutionId.ShouldBe("3840x2160@60");
        AddMonitor("spare-monitor", supportsHdr: false, mode: "1920x1080");

        _fixture.Devices.TvMonitorId = "spare-monitor";

        _fixture.Devices.TvProfile.ResolutionId.ShouldBe(VideoModeIds.Unchanged);
    }

    [Fact]
    public void Hdr_is_disabled_with_a_reason_and_reset_when_the_display_does_not_support_it()
    {
        _fixture.Devices.TvProfile.Hdr = HdrSetting.On;
        _fixture.Devices.TvProfile.IsHdrEnabled.ShouldBeTrue();
        AddMonitor("spare-monitor", supportsHdr: false, mode: "1920x1080");

        _fixture.Devices.TvMonitorId = "spare-monitor";

        _fixture.Devices.TvProfile.IsHdrEnabled.ShouldBeFalse();
        _fixture.Devices.TvProfile.HdrDisabledReason.ShouldBe(Strings.HdrNotSupported);
        _fixture.Devices.TvProfile.Hdr.ShouldBe(HdrSetting.Keep);
    }

    [Theory]
    [InlineData(Topology.Internal, false)]
    [InlineData(Topology.External, false)]
    [InlineData(Topology.Extend, true)]
    [InlineData(Topology.Clone, true)]
    public void Primary_display_toggle_is_visible_only_for_extend_and_clone_of_the_tv_profile(Topology topology, bool expected)
    {
        _fixture.Devices.TvProfile.Topology = topology;
        _fixture.Devices.PcProfile.Topology = topology;

        _fixture.Devices.TvProfile.IsPrimaryVisible.ShouldBe(expected);
        _fixture.Devices.PcProfile.IsPrimaryVisible.ShouldBeFalse();
    }

    [Fact]
    public void Volume_toggle_switches_between_unchanged_and_the_remembered_level()
    {
        var tv = _fixture.Devices.TvProfile;
        tv.ChangeVolume = false;
        tv.ChangeVolume.ShouldBeFalse();

        tv.ChangeVolume = true;
        tv.VolumePercent = 63.4;

        _fixture.Session.Current.TvProfile.Volume.ShouldBeOfType<VolumeSetting.Level>().Percent.ShouldBe(63);

        tv.ChangeVolume = false;
        _fixture.Session.Current.TvProfile.Volume.ShouldBeOfType<VolumeSetting.Unchanged>();

        tv.ChangeVolume = true;
        tv.VolumePercent.ShouldBe(63);
    }

    [Fact]
    public void Display_delay_is_stored_in_seconds()
    {
        _fixture.Devices.TvProfile.DisplayDelaySeconds = 3.5;

        _fixture.Session.Current.TvProfile.DisplayDelay.ShouldBe(TimeSpan.FromSeconds(3.5));
    }

    [Fact]
    public void Audio_choice_is_stored_with_endpoint_id_and_name()
    {
        _fixture.Devices.PcProfile.AudioId = "tv-audio";

        var audio = _fixture.Session.Current.PcProfile.Audio!;

        audio.Id.Value.ShouldBe("tv-audio");
        audio.Name.ShouldBe("tv-audio");
    }

    [Fact]
    public void Disconnected_audio_devices_are_listed_and_selectable()
    {
        _fixture.Coordinator.Switch.Audio.Endpoints = [Endpoint("pc-audio", isActive: false), Endpoint("tv-audio", isActive: true)];
        _fixture.RefreshDevices();

        var offline = _fixture.Devices.PcProfile.AudioOptions.Single(option => option.Id == "pc-audio");
        _fixture.Devices.PcProfile.AudioId = "pc-audio";

        offline.Status.ShouldBe(TvGameMode.App.ViewModels.Common.DeviceStatus.Offline);
        _fixture.Devices.PcProfile.AudioId.ShouldBe("pc-audio");
    }

    [Fact]
    public async Task Refresh_button_queries_devices_again_silently()
    {
        _fixture.Coordinator.Switch.Audio.Endpoints = [.. _fixture.Coordinator.Switch.Audio.Endpoints, Endpoint("new-audio", isActive: true)];

        await _fixture.Devices.RefreshCommand.ExecuteAsync(null);

        _fixture.Devices.PcProfile.AudioOptions.ShouldContain(option => option.Id == "new-audio");
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Device_change_events_update_the_lists_without_user_action()
    {
        var refreshed = new TaskCompletionSource();
        _fixture.Catalog.Changed += (_, _) => refreshed.TrySetResult();
        _fixture.Coordinator.Switch.Audio.Endpoints = [.. _fixture.Coordinator.Switch.Audio.Endpoints, Endpoint("hot-plugged", isActive: true)];

        _fixture.Coordinator.Switch.Audio.RaiseEndpointsChanged();
        await refreshed.Task.WaitAsync(TimeSpan.FromSeconds(5));

        _fixture.Devices.TvProfile.AudioOptions.ShouldContain(option => option.Id == "hot-plugged");
    }

    private static AudioEndpoint Endpoint(string id, bool isActive) => new(SettingsFactory.Audio(id).Id, id, isActive);

    private void AddMonitor(string id, bool supportsHdr, string mode)
    {
        var videoMode = new VideoMode(SettingsFactory.Resolution(mode), 60);
        var info = new MonitorInfo(SettingsFactory.Monitor(id).Id, id, "DisplayPort", videoMode, supportsHdr, [videoMode]);
        _fixture.Coordinator.Switch.Display.Monitors = [.. _fixture.Coordinator.Switch.Display.Monitors, info];
        _fixture.RefreshDevices();
    }
}
