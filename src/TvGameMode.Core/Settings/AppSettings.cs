using System.Collections.Immutable;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Settings;

public sealed record AppSettings
{
    public int SchemaVersion { get; init; } = Defaults.SchemaVersion;

    public Mode? LastMode { get; init; }

    public TvSource? PreviousTvSource { get; init; }

    public DisplayAssignment Displays { get; init; } = new();

    public ProfileSettings PcProfile { get; init; } = new();

    public ProfileSettings TvProfile { get; init; } = new() { Topology = Defaults.TvTopology };

    public AudioSettings Audio { get; init; } = new();

    public SmartTvSettings SmartTv { get; init; } = new();

    public SteamSettings Steam { get; init; } = new();

    public ShellSettings App { get; init; } = new();

    public Combo Combo { get; init; }

    public ImmutableDictionary<PairingKey, Secret> Pairings { get; init; } = ImmutableDictionary<PairingKey, Secret>.Empty;

    public bool IsTvConnected => SmartTv is { IsControllable: true, Ip: { } ip } && Pairings.ContainsKey(new PairingKey(ip));
}
