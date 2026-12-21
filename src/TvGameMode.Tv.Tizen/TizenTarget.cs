using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;

namespace TvGameMode.Tv.Tizen;

public sealed record TizenTarget(IpAddressV4 Ip, Secret? Token);
