using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvInputReader : ITvInputReader
{
    public IReadOnlyList<int>? AvailableHdmi { get; set; }

    public int? ActiveHdmi { get; set; }

    public Task<Result<TvInputSnapshot>> ReadAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Result.Ok(new TvInputSnapshot(AvailableHdmi, ActiveHdmi)));
}
