using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tv;

public sealed class NoWakeUp : ITvWakeUp
{
    public Task<StepResult> WakeUpAsync(CancellationToken cancellationToken) => Task.FromResult(StepResult.Success);
}
