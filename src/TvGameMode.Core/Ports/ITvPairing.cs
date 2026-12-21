using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvPairing
{
    Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken);
}
