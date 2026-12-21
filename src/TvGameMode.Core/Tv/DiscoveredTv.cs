using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tv;

public sealed record DiscoveredTv(string? Name, IpAddressV4 Ip, TvPlatform Platform, string? Uuid, bool IsOnline);
