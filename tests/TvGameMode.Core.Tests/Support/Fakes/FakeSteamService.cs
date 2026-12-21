using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeSteamService(CallLog? log = null) : ISteamService
{
    public SteamState State { get; set; } = SteamState.NotRunning;

    public StepResult LaunchResult { get; set; } = StepResult.Success;

    public StepResult OpenBigPictureResult { get; set; } = StepResult.Success;

    public StepResult CloseBigPictureResult { get; set; } = StepResult.Success;

    public List<SteamLaunchRequest> Launches { get; } = [];

    public int OpenBigPictureCount { get; private set; }

    public int CloseBigPictureCount { get; private set; }

    public Task<SteamState> GetStateAsync(CancellationToken cancellationToken) => Task.FromResult(State);

    public Task<StepResult> LaunchAsync(SteamLaunchRequest request, CancellationToken cancellationToken)
    {
        log?.Record("steam.launch");
        Launches.Add(request);
        return Task.FromResult(LaunchResult);
    }

    public Task<StepResult> OpenBigPictureAsync(CancellationToken cancellationToken)
    {
        log?.Record("steam.open-bp");
        OpenBigPictureCount++;
        return Task.FromResult(OpenBigPictureResult);
    }

    public Task<StepResult> CloseBigPictureAsync(CancellationToken cancellationToken)
    {
        log?.Record("steam.close-bp");
        CloseBigPictureCount++;
        return Task.FromResult(CloseBigPictureResult);
    }
}
