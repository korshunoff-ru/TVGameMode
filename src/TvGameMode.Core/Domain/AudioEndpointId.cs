namespace TvGameMode.Core.Domain;

public readonly record struct AudioEndpointId
{
    private AudioEndpointId(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? candidate, out AudioEndpointId id)
    {
        id = default;
        if (string.IsNullOrWhiteSpace(candidate))
            return false;

        id = new AudioEndpointId(candidate);
        return true;
    }
}
