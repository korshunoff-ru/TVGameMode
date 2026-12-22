using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Audio;

public sealed record AudioEndpoint(AudioEndpointId Id, string Name, bool IsActive)
{
    public bool IsDefault { get; init; }

    public bool IsPresent { get; init; } = true;
}
