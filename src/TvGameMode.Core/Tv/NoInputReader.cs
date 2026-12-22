using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tv;

public sealed class NoInputReader : ITvInputReader
{
    public Task<Result<TvInputSnapshot>> ReadAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Result.Ok(TvInputSnapshot.Unknown));
}
