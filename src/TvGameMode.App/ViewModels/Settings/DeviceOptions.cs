using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Settings;

public static class DeviceOptions
{
    private const string HdmiConnector = "HDMI";

    public static IReadOnlyList<DeviceOption> Monitors(
        IReadOnlyList<MonitorInfo> connected,
        MonitorSelection? selected,
        MonitorSelection? takenByOtherRole,
        string takenReason)
    {
        List<DeviceOption> options = [.. connected.Select(monitor => MonitorOption(monitor, takenByOtherRole, takenReason))];
        if (selected is not null && connected.All(monitor => monitor.Id != selected.Id))
            options.Add(new DeviceOption(selected.Id.Value, selected.Name, Strings.DeviceNotConnected, DeviceIcon.Monitor, DeviceStatus.Offline));

        return options;
    }

    public static IReadOnlyList<DeviceOption> Audio(IReadOnlyList<AudioEndpoint> endpoints, AudioSelection? selected)
    {
        List<DeviceOption> options = [.. WithoutDuplicates(endpoints, selected).Select(AudioOption)];
        if (selected is not null && endpoints.All(endpoint => endpoint.Id != selected.Id))
            options.Add(new DeviceOption(selected.Id.Value, selected.Name, Strings.DeviceNotConnected, GuessAudioIcon(selected.Name), DeviceStatus.Offline));

        return options;
    }

    public static IReadOnlyList<DeviceOption> Resolutions(MonitorInfo? monitor, DisplayResolution? resolution, int? refreshHz)
    {
        List<DeviceOption> options = [new(VideoModeIds.Unchanged, Strings.ResolutionKeep, Strings.ResolutionKeepDescription, DeviceIcon.Resolution)];
        options.AddRange(monitor?.Modes.DistinctBy(VideoModeIds.Of).Select(mode => ResolutionOption(mode, monitor.NativeMode)) ?? []);
        var savedId = VideoModeIds.Of(resolution, refreshHz);
        if (savedId != VideoModeIds.Unchanged && options.All(option => option.Id != savedId))
            options.Add(new DeviceOption(savedId, FormatMode(resolution!.Value, refreshHz!.Value), null, DeviceIcon.Resolution));

        return options;
    }

    private static DeviceOption MonitorOption(MonitorInfo monitor, MonitorSelection? takenByOtherRole, string takenReason) =>
        new(
            monitor.Id.Value,
            monitor.Name,
            string.Format(CultureInfo.CurrentCulture, Strings.MonitorDescription, monitor.Connector, FormatMode(monitor.NativeMode.Resolution, monitor.NativeMode.RefreshHz)),
            monitor.Connector == HdmiConnector ? DeviceIcon.Tv : DeviceIcon.Monitor,
            DeviceStatus.Online,
            takenByOtherRole?.Id == monitor.Id ? takenReason : null);

    private static IEnumerable<AudioEndpoint> WithoutDuplicates(IReadOnlyList<AudioEndpoint> endpoints, AudioSelection? selected)
    {
        var present = endpoints.Where(endpoint => endpoint.IsPresent).ToList();
        var absent = endpoints
            .Where(endpoint => !endpoint.IsPresent && present.All(other => other.Name != endpoint.Name))
            .OrderByDescending(endpoint => endpoint.Id == selected?.Id)
            .DistinctBy(endpoint => endpoint.Name);
        return present.Concat(absent);
    }

    private static string? AudioDescription(AudioEndpoint endpoint) =>
        endpoint switch
        {
            { IsActive: true } => null,
            { IsPresent: false } => Strings.AudioAppearsWithScreen,
            _ => Strings.DeviceNotConnected,
        };

    private static DeviceOption AudioOption(AudioEndpoint endpoint) =>
        new(
            endpoint.Id.Value,
            endpoint.Name,
            AudioDescription(endpoint),
            GuessAudioIcon(endpoint.Name),
            endpoint.IsActive ? DeviceStatus.Online : DeviceStatus.Offline);

    private static DeviceOption ResolutionOption(VideoMode mode, VideoMode native) =>
        new(VideoModeIds.Of(mode), FormatMode(mode.Resolution, mode.RefreshHz), mode == native ? Strings.ResolutionNative : null, DeviceIcon.Resolution);

    private static string FormatMode(DisplayResolution resolution, int refreshHz) =>
        string.Format(CultureInfo.CurrentCulture, Strings.VideoModeFormat, resolution.Width, resolution.Height, refreshHz);

    private static DeviceIcon GuessAudioIcon(string name) =>
        name switch
        {
            _ when name.Contains("HDMI", StringComparison.OrdinalIgnoreCase) || name.Contains("TV", StringComparison.OrdinalIgnoreCase) => DeviceIcon.Tv,
            _ when name.Contains("Cloud", StringComparison.OrdinalIgnoreCase) || name.Contains("Head", StringComparison.OrdinalIgnoreCase) => DeviceIcon.Headset,
            _ => DeviceIcon.Speaker,
        };
}
