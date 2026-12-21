using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvPairing : ITvPairing
{
    public Result<PairingGrant> Outcome { get; set; } = Result.Ok(new PairingGrant(null));

    public List<PairingRequest> Requests { get; } = [];

    public Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.FromResult(Outcome);
    }
}
