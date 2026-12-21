using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record SmartTvSettings
{
    public bool IsEnabled { get; init; } = Defaults.SmartTvEnabled;

    public TvPlatform Platform { get; init; } = Defaults.Platform;

    public string? Name { get; init; }

    public IpAddressV4? Ip { get; init; }

    public MacAddress? Mac { get; init; }

    public string? Uuid { get; init; }

    public bool WakeOnLan { get; init; } = Defaults.WakeOnLan;

    public TimeSpan BootWait { get; init; } = Defaults.BootWait;

    public int HdmiInput { get; init; } = Defaults.HdmiInput;

    public bool TurnOffOnPc { get; init; } = Defaults.TurnOffOnPc;

    public AdbSettings Adb { get; init; } = new();

    public bool IsControllable => IsEnabled && Ip is not null;
}
