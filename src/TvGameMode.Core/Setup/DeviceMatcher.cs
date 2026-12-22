using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Setup;

public static class DeviceMatcher
{
    private const int MinimumDisplays = 2;

    public static AppSettings FillMissing(AppSettings settings, ConnectedDevices devices)
    {
        var displays = MatchDisplays(settings.Displays, devices.Monitors);
        var tvAudio = settings.TvProfile.Audio ?? MatchTvAudio(displays.Tv, devices.Endpoints);
        var pcAudio = settings.PcProfile.Audio ?? MatchPcAudio(tvAudio, devices.Endpoints);
        return settings with
        {
            Displays = displays,
            PcProfile = settings.PcProfile with { Audio = pcAudio },
            TvProfile = settings.TvProfile with { Audio = tvAudio },
        };
    }

    private static DisplayAssignment MatchDisplays(DisplayAssignment current, IReadOnlyList<MonitorInfo> monitors)
    {
        if (monitors.Count < MinimumDisplays)
            return current;

        var tv = current.Tv ?? SelectionOf(LargestTvCandidate(monitors, current.Pc?.Id));
        var pc = current.Pc ?? (tv is null ? null : SelectionOf(monitors.FirstOrDefault(monitor => monitor.Id != tv.Id)));
        return new DisplayAssignment { Pc = pc, Tv = tv };
    }

    private static MonitorInfo? LargestTvCandidate(IReadOnlyList<MonitorInfo> monitors, MonitorId? taken) =>
        monitors
            .Where(monitor => monitor.Connector is MonitorInfo.HdmiConnector or MonitorInfo.DviConnector && monitor.Id != taken)
            .MaxBy(monitor => monitor.DiagonalCentimeters);

    private static AudioSelection? MatchTvAudio(MonitorSelection? tv, IReadOnlyList<AudioEndpoint> endpoints) =>
        tv is null
            ? null
            : SelectionOf(endpoints
                .Where(endpoint => ScreenSound.BelongsTo(endpoint, tv.Name))
                .MaxBy(endpoint => endpoint.IsActive));

    private static AudioSelection? MatchPcAudio(AudioSelection? tvAudio, IReadOnlyList<AudioEndpoint> endpoints) =>
        SelectionOf(endpoints.FirstOrDefault(endpoint => endpoint.IsDefault && endpoint.Id != tvAudio?.Id));

    private static MonitorSelection? SelectionOf(MonitorInfo? monitor) =>
        monitor is null ? null : new MonitorSelection(monitor.Id, monitor.Name);

    private static AudioSelection? SelectionOf(AudioEndpoint? endpoint) =>
        endpoint is null ? null : new AudioSelection(endpoint.Id, endpoint.Name);
}
