using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tv;

public sealed class NoSourceControl : ITvSourceControl
{
    public Task<Result<TvSource?>> CaptureAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Result.Ok<TvSource?>(null));

    public Task<StepResult> RestoreAsync(TvSource source, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);
}
