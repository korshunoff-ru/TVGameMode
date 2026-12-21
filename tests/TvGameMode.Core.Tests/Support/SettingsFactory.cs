using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Tests.Support;

public static class SettingsFactory
{
    public static AppSettings Configured() =>
        new()
        {
            Displays = new DisplayAssignment { Pc = Monitor("pc-monitor"), Tv = Monitor("tv-monitor") },
            PcProfile = new ProfileSettings { Audio = Audio("pc-audio") },
            TvProfile = new ProfileSettings { Topology = Topology.External, Audio = Audio("tv-audio") },
            Combo = new Combo(GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start),
        };

    public static MonitorSelection Monitor(string id) =>
        MonitorId.TryCreate(id, out var monitorId)
            ? new MonitorSelection(monitorId, id)
            : throw new ArgumentException(id, nameof(id));

    public static AudioSelection Audio(string id) =>
        AudioEndpointId.TryCreate(id, out var endpointId)
            ? new AudioSelection(endpointId, id)
            : throw new ArgumentException(id, nameof(id));
}
