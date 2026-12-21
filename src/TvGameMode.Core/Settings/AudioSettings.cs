namespace TvGameMode.Core.Settings;

public sealed record AudioSettings
{
    public bool AlsoSetCommunications { get; init; } = Defaults.AlsoSetCommunications;
}
