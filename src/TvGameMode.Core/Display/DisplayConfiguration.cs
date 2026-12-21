using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Display;

public sealed record DisplayConfiguration
{
    public required Topology Topology { get; init; }

    public required MonitorId PcMonitor { get; init; }

    public required MonitorId TvMonitor { get; init; }

    public required MonitorId PrimaryMonitor { get; init; }

    public required MonitorId TargetMonitor { get; init; }

    public VideoMode? Mode { get; init; }

    public HdrSetting Hdr { get; init; } = HdrSetting.Keep;
}
