using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface ITvWakeUp
{
    Task<StepResult> WakeUpAsync(CancellationToken cancellationToken);
}
