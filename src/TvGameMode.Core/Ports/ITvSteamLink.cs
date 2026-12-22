using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface ITvSteamLink
{
    Task<StepResult> OpenAsync(CancellationToken cancellationToken);

    Task<StepResult> ConnectAsync(CancellationToken cancellationToken);

    Task<StepResult> CloseAsync(CancellationToken cancellationToken);
}
