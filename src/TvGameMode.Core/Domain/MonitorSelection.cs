namespace TvGameMode.Core.Domain;

public sealed record MonitorSelection(MonitorId Id, string Name, string? EdidCode = null);
