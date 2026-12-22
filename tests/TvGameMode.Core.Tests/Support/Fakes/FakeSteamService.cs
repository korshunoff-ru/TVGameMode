using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeSteamService(CallLog? log = null) : ISteamService
{
    public SteamState State { get; set; } = SteamState.NotRunning;

    public string? ExecutablePath { get; set; }

    public string? FindExecutable() => ExecutablePath;

    public StepResult LaunchResult { get; set; } = StepResult.Success;

    public StepResult OpenBigPictureResult { get; set; } = StepResult.Success;

    public StepResult CloseBigPictureResult { get; set; } = StepResult.Success;

    public bool IsBigPictureOpening { get; set; } = true;

    public Exception? ExceptionOnGetState { get; set; }

    public TaskCompletionSource? GetStateGate { get; set; }

    public List<SteamLaunchRequest> Launches { get; } = [];

    public int OpenBigPictureCount { get; private set; }

    public int CloseBigPictureCount { get; private set; }

    public async Task<SteamState> GetStateAsync(CancellationToken cancellationToken)
    {
        if (ExceptionOnGetState is not null)
            throw ExceptionOnGetState;

        if (GetStateGate is not null)
            await GetStateGate.Task.WaitAsync(cancellationToken);

        return State;
    }

    public Task<StepResult> LaunchAsync(SteamLaunchRequest request, CancellationToken cancellationToken)
    {
        log?.Record("steam.launch");
        Launches.Add(request);
        OpenBigPictureWhen(LaunchResult.IsSuccess && request.InBigPicture);
        return Task.FromResult(LaunchResult);
    }

    public Task<StepResult> OpenBigPictureAsync(CancellationToken cancellationToken)
    {
        log?.Record("steam.open-bp");
        OpenBigPictureCount++;
        OpenBigPictureWhen(OpenBigPictureResult.IsSuccess);
        return Task.FromResult(OpenBigPictureResult);
    }

    public Task<StepResult> CloseBigPictureAsync(CancellationToken cancellationToken)
    {
        log?.Record("steam.close-bp");
        CloseBigPictureCount++;
        return Task.FromResult(CloseBigPictureResult);
    }

    public Task<StepResult> StopStreamingAsync(CancellationToken cancellationToken)
    {
        log?.Record("steam.stop-streaming");
        return Task.FromResult(StepResult.Success);
    }

    private void OpenBigPictureWhen(bool isAccepted)
    {
        if (isAccepted && IsBigPictureOpening)
            State = SteamState.BigPicture;
    }
}
