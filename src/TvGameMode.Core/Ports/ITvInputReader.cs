using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvInputReader
{
    Task<Result<TvInputSnapshot>> ReadAsync(CancellationToken cancellationToken);
}
