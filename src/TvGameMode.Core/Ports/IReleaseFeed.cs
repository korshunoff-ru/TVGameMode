using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Ports;

public interface IReleaseFeed
{
    Task<Result<IReadOnlyList<Release>>> ListAsync(CancellationToken cancellationToken);
}
