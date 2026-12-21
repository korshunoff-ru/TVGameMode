using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tv;

public sealed record TvEndpoint(IpAddressV4 Ip, Port ControlPort);
