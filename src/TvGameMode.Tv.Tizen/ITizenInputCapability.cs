using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Tizen;

public interface ITizenInputCapability
{
    Task<bool> SupportsDirectSelectionAsync(IpAddressV4 ip, CancellationToken cancellationToken);
}
