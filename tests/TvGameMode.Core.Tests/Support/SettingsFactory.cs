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

    public static Port ControlPort(int number) =>
        Port.TryCreate(number, out var port) ? port : throw new ArgumentOutOfRangeException(nameof(number));

    public static VolumeSetting.Level VolumeLevel(int percent) =>
        VolumeSetting.Level.TryCreate(percent, out var level)
            ? level
            : throw new ArgumentOutOfRangeException(nameof(percent));

    public static DisplayResolution Resolution(string text) =>
        DisplayResolution.TryParse(text, out var resolution)
            ? resolution
            : throw new ArgumentException(text, nameof(text));

    public static IpAddressV4 Ip(string text) =>
        IpAddressV4.TryCreate(text, out var ip) ? ip : throw new ArgumentException(text, nameof(text));

    public static MacAddress Mac(string text) =>
        MacAddress.TryCreate(text, out var mac) ? mac : throw new ArgumentException(text, nameof(text));

    public static AudioSelection Audio(string id) =>
        AudioEndpointId.TryCreate(id, out var endpointId)
            ? new AudioSelection(endpointId, id)
            : throw new ArgumentException(id, nameof(id));
}
