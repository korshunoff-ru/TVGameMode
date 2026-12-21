namespace TvGameMode.Core.Config.Documents;

public sealed record DisplaysDocument
{
    public MonitorDocument? Pc { get; init; }

    public MonitorDocument? Tv { get; init; }
}
