using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery;

public readonly record struct Datagram(IpAddressV4 Source, byte[] Payload);
