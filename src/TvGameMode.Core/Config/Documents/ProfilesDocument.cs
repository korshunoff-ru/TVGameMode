namespace TvGameMode.Core.Config.Documents;

public sealed record ProfilesDocument
{
    public ProfileDocument? Pc { get; init; }

    public ProfileDocument? Tv { get; init; }
}
