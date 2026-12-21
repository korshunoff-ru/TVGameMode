using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tv;

public sealed record TvIdentity(string? Uuid, MacAddress? Mac);
