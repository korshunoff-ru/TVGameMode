using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderSteamService : ISteamService
{
    private SteamState _state = SteamState.NotRunning;

    public Task<SteamState> GetStateAsync(CancellationToken cancellationToken) => Task.FromResult(_state);

    public Task<StepResult> LaunchAsync(SteamLaunchRequest request, CancellationToken cancellationToken) =>
        MoveTo(request.InBigPicture ? SteamState.BigPicture : SteamState.Running);

    public Task<StepResult> OpenBigPictureAsync(CancellationToken cancellationToken) => MoveTo(SteamState.BigPicture);

    public Task<StepResult> CloseBigPictureAsync(CancellationToken cancellationToken) => MoveTo(SteamState.Running);

    private Task<StepResult> MoveTo(SteamState state)
    {
        _state = state;
        return Task.FromResult(StepResult.Success);
    }
}
