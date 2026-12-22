using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvSourceControl(CallLog? log = null) : ITvSourceControl
{
    public TvSource? Current { get; set; } = TvSource.App("netflix");

    public StepResult RestoreResult { get; set; } = StepResult.Success;

    public List<TvSource> Restored { get; } = [];

    public Task<Result<TvSource?>> CaptureAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.source.capture");
        return Task.FromResult(Result.Ok(Current));
    }

    public Task<StepResult> RestoreAsync(TvSource source, CancellationToken cancellationToken)
    {
        log?.Record("tv.source.restore");
        Restored.Add(source);
        return Task.FromResult(RestoreResult);
    }
}
