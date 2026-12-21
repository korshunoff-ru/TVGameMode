using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvWakeUp(CallLog? log = null) : ITvWakeUp
{
    public StepResult Result { get; set; } = StepResult.Success;

    public int WakeUpCount { get; private set; }

    public Task<StepResult> WakeUpAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.wakeup");
        WakeUpCount++;
        return Task.FromResult(Result);
    }
}
