using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.App.Placeholders;

internal static class DemoDevices
{
    private const ushort XboxVendorId = 0x045E;
    private const ushort XboxProductId = 0x0B13;

    private static readonly Guid XboxGuid = new("0300a1b2-045e-0000-130b-000000007200");

    public static IReadOnlyList<MonitorInfo> Monitors { get; } =
    [
        CreateMonitor("demo-monitor-pc", "Dell S2721DGF", "DisplayPort", false, [(2560, 1440, 165), (2560, 1440, 144), (1920, 1080, 144)]),
        CreateMonitor("demo-monitor-tv", "LG TV SSCR2", "HDMI", true, [(3840, 2160, 120), (3840, 2160, 60), (2560, 1440, 120), (1920, 1080, 120)]),
    ];

    public static IReadOnlyList<AudioEndpoint> Endpoints { get; } =
    [
        CreateEndpoint("demo-audio-lg", "LG TV (NVIDIA HDMI)", true),
        CreateEndpoint("demo-audio-hyperx", "HyperX Cloud II", true),
        CreateEndpoint("demo-audio-samsung", "Samsung QN90C", false),
        CreateEndpoint("demo-audio-creative", "Creative Pebble", true),
        CreateEndpoint("demo-audio-soundbar", "Soundbar Optical", true),
    ];

    public static GamepadDevice Gamepad { get; } = new(XboxGuid, "Xbox Wireless Controller", XboxVendorId, XboxProductId);

    private static MonitorInfo CreateMonitor(string id, string name, string connector, bool supportsHdr, (int Width, int Height, int Hz)[] modes)
    {
        var videoModes = modes.Select(CreateMode).ToList();
        return new MonitorInfo(CreateMonitorId(id), name, connector, videoModes[0], supportsHdr, videoModes);
    }

    private static VideoMode CreateMode((int Width, int Height, int Hz) mode) =>
        DisplayResolution.TryCreate(mode.Width, mode.Height, out var resolution)
            ? new VideoMode(resolution, mode.Hz)
            : throw new ArgumentOutOfRangeException(nameof(mode));

    private static MonitorId CreateMonitorId(string id) =>
        MonitorId.TryCreate(id, out var monitorId) ? monitorId : throw new ArgumentException(id, nameof(id));

    private static AudioEndpoint CreateEndpoint(string id, string name, bool isActive) =>
        AudioEndpointId.TryCreate(id, out var endpointId)
            ? new AudioEndpoint(endpointId, name, isActive)
            : throw new ArgumentException(id, nameof(id));
}
