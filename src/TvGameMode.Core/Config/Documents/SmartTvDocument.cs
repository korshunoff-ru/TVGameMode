using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record SmartTvDocument
{
    public bool Enabled { get; init; } = Defaults.SmartTvEnabled;

    public string? Name { get; init; }

    public string? Ip { get; init; }

    public string? Mac { get; init; }

    public string? Uuid { get; init; }

    public bool Wol { get; init; } = Defaults.WakeOnLan;

    public double BootWaitSec { get; init; } = Defaults.BootWait.TotalSeconds;

    public int HdmiInput { get; init; } = Defaults.HdmiInput;

    public bool TurnOffOnPc { get; init; } = Defaults.TurnOffOnPc;

    public bool SteamLink { get; init; } = Defaults.UseSteamLink;

    public bool TurnOffPcMonitor { get; init; } = Defaults.TurnOffPcMonitor;

    public AdbDocument? Adb { get; init; }
}
