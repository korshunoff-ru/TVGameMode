using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvSourceControl
{
    Task<Result<TvSource?>> CaptureAsync(CancellationToken cancellationToken);

    Task<StepResult> RestoreAsync(TvSource source, CancellationToken cancellationToken);
}
