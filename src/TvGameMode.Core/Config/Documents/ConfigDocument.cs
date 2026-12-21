using System.Text.Json.Serialization;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record ConfigDocument
{
    public int SchemaVersion { get; init; } = Defaults.SchemaVersion;

    [JsonConverter(typeof(CamelCaseEnumConverter<Mode>))]
    public Mode? LastMode { get; init; }

    public DisplaysDocument? Displays { get; init; }

    public ProfilesDocument? Profiles { get; init; }

    public AudioDocument? Audio { get; init; }

    public SmartTvDocument? SmartTv { get; init; }

    public SteamDocument? Steam { get; init; }

    public AppDocument? App { get; init; }

    public string[]? Combo { get; init; }

    public string? Secrets { get; init; }
}
