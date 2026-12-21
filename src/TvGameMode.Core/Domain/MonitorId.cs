namespace TvGameMode.Core.Domain;

public readonly record struct MonitorId
{
    private MonitorId(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? candidate, out MonitorId id)
    {
        id = default;
        if (string.IsNullOrWhiteSpace(candidate))
            return false;

        id = new MonitorId(candidate);
        return true;
    }
}
