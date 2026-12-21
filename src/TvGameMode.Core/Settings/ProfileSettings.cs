using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record ProfileSettings
{
    public Topology Topology { get; init; } = Defaults.PcTopology;

    public DisplayResolution? Resolution { get; init; }

    public int? RefreshHz { get; init; }

    public HdrSetting Hdr { get; init; } = Defaults.Hdr;

    public bool TvIsPrimary { get; init; } = Defaults.TvIsPrimary;

    public AudioSelection? Audio { get; init; }

    public VolumeSetting Volume { get; init; } = new VolumeSetting.Unchanged();

    public TimeSpan DisplayDelay { get; init; } = Defaults.DisplayDelay;
}
