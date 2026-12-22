using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IMonitorPower
{
    Task<StepResult> TurnOffAsync(CancellationToken cancellationToken);

    Task<StepResult> TurnOnAsync(CancellationToken cancellationToken);
}
