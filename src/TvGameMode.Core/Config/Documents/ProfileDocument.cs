using System.Text.Json.Serialization;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record ProfileDocument
{
    [JsonConverter(typeof(CamelCaseEnumConverter<Topology>))]
    public Topology? Topology { get; init; }

    public string? Resolution { get; init; }

    public int? RefreshHz { get; init; }

    [JsonConverter(typeof(CamelCaseEnumConverter<HdrSetting>))]
    public HdrSetting Hdr { get; init; } = Defaults.Hdr;

    public bool TvIsPrimary { get; init; } = Defaults.TvIsPrimary;

    public AudioSelectionDocument? Audio { get; init; }

    public bool ChangeVolume { get; init; }

    public int? Volume { get; init; }

    public double DisplayDelaySec { get; init; } = Defaults.DisplayDelay.TotalSeconds;
}
