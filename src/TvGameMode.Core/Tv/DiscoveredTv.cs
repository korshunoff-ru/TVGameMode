using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tv;

public sealed record DiscoveredTv(string? Name, IpAddressV4 Ip, string? Uuid, bool IsOnline);
