using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public sealed record SsdpTvSignature(string Header, string Marker, TvPlatform Platform)
{
    public bool Matches(SsdpResponse response) =>
        response.Header(Header)?.Contains(Marker, StringComparison.OrdinalIgnoreCase) == true;
}
