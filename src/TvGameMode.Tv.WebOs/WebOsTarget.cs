using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;

namespace TvGameMode.Tv.WebOs;

public sealed record WebOsTarget(IpAddressV4 Ip, Secret? ClientKey);
