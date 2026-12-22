using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public static class Defaults
{
    public const int SchemaVersion = 2;

    public const Topology PcTopology = Topology.Internal;
    public const Topology TvTopology = Topology.External;
    public const HdrSetting Hdr = HdrSetting.Keep;
    public const bool TvIsPrimary = true;
    public const bool AlsoSetCommunications = false;
    public const int VolumePercent = 50;

    public const bool SmartTvEnabled = false;
    public const bool WakeOnLan = true;
    public const int HdmiInput = 1;
    public const bool TurnOffOnPc = false;
    public const bool UseSteamLink = false;
    public const bool TurnOffPcMonitor = false;
    public const string? AdbPath = null;

    public const bool SteamStartIfClosed = true;
    public const bool SteamBigPicture = true;
    public const bool SteamCloseBigPictureOnPc = false;

    public const bool Autostart = true;
    public const bool StartMinimized = true;
    public const bool CloseToTray = true;
    public const bool TrayIcon = true;
    public const bool Notifications = true;
    public const bool AutoUpdate = true;
    public const string Language = "system";

    private const int DefaultAdbConnectPort = 5555;
    private const double DisplayDelaySeconds = 2.0;
    private const double BootWaitSeconds = 5.0;
    private const double HoldTimeSeconds = 0.5;

    public static Port AdbConnectPort { get; } = CreateAdbConnectPort();

    public static TimeSpan DisplayDelay { get; } = TimeSpan.FromSeconds(DisplayDelaySeconds);

    public static TimeSpan BootWait { get; } = TimeSpan.FromSeconds(BootWaitSeconds);

    public static TimeSpan HoldTime { get; } = TimeSpan.FromSeconds(HoldTimeSeconds);

    private static Port CreateAdbConnectPort() =>
        Port.TryCreate(DefaultAdbConnectPort, out var port)
            ? port
            : throw new InvalidOperationException("Default ADB connect port is invalid");
}
