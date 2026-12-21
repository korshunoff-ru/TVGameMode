using System.Text.Json.Serialization;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record SmartTvDocument
{
    public bool Enabled { get; init; } = Defaults.SmartTvEnabled;

    [JsonConverter(typeof(CamelCaseEnumConverter<TvPlatform>))]
    public TvPlatform Platform { get; init; } = Defaults.Platform;

    public string? Name { get; init; }

    public string? Ip { get; init; }

    public string? Mac { get; init; }

    public string? Uuid { get; init; }

    public bool Wol { get; init; } = Defaults.WakeOnLan;

    public double BootWaitSec { get; init; } = Defaults.BootWait.TotalSeconds;

    public int HdmiInput { get; init; } = Defaults.HdmiInput;

    public bool TurnOffOnPc { get; init; } = Defaults.TurnOffOnPc;

    public AdbDocument? Adb { get; init; }
}
