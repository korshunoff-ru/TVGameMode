using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record DisplayAssignment
{
    public MonitorSelection? Pc { get; init; }

    public MonitorSelection? Tv { get; init; }
}
