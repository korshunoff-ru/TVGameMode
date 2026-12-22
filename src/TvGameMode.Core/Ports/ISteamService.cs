using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Ports;

public interface ISteamService
{
    string? FindExecutable();

    Task<SteamState> GetStateAsync(CancellationToken cancellationToken);

    Task<StepResult> LaunchAsync(SteamLaunchRequest request, CancellationToken cancellationToken);

    Task<StepResult> OpenBigPictureAsync(CancellationToken cancellationToken);

    Task<StepResult> CloseBigPictureAsync(CancellationToken cancellationToken);

    Task<StepResult> StopStreamingAsync(CancellationToken cancellationToken);
}
