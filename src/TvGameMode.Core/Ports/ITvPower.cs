using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface ITvPower
{
    Task<StepResult> TurnOffAsync(CancellationToken cancellationToken);
}
