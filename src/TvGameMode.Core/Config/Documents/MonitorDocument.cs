namespace TvGameMode.Core.Config.Documents;

public sealed record MonitorDocument
{
    public string? Path { get; init; }

    public string? Name { get; init; }

    public string? EdidCode { get; init; }
}
