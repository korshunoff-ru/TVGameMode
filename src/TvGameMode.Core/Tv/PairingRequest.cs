using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tv;

public sealed record PairingRequest(IpAddressV4 Ip, Port? PairPort, PairingCode? Code);
