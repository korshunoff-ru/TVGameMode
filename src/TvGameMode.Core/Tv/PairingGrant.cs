using TvGameMode.Core.Security;

namespace TvGameMode.Core.Tv;

public sealed record PairingGrant(Secret? Credential);
