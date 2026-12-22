using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record SmartTvSettings
{
    public bool IsEnabled { get; init; } = Defaults.SmartTvEnabled;

    public string? Name { get; init; }

    public IpAddressV4? Ip { get; init; }

    public MacAddress? Mac { get; init; }

    public string? Uuid { get; init; }

    public bool WakeOnLan { get; init; } = Defaults.WakeOnLan;

    public TimeSpan BootWait { get; init; } = Defaults.BootWait;

    public int HdmiInput { get; init; } = Defaults.HdmiInput;

    public bool TurnOffOnPc { get; init; } = Defaults.TurnOffOnPc;

    public bool UseSteamLink { get; init; } = Defaults.UseSteamLink;

    public bool TurnOffPcMonitor { get; init; } = Defaults.TurnOffPcMonitor;

    public AdbSettings Adb { get; init; } = new();

    public bool IsControllable => IsEnabled && Ip is not null;

    public bool IsStreaming => IsControllable && UseSteamLink;
}
