using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record AudioDocument
{
    public bool AlsoSetCommunications { get; init; } = Defaults.AlsoSetCommunications;
}
