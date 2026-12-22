using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvSteamLink(CallLog? log = null) : ITvSteamLink
{
    public StepResult OpenResult { get; set; } = StepResult.Success;

    public bool IsInstalled { get; set; } = true;

    public Action? Connected { get; set; }

    public Task<Result<bool>> IsInstalledAsync(CancellationToken cancellationToken) => Task.FromResult(Result.Ok(IsInstalled));

    public Task<StepResult> OpenAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.steamlink.open");
        return Task.FromResult(OpenResult);
    }

    public Task<StepResult> ConnectAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.steamlink.connect");
        Connected?.Invoke();
        return Task.FromResult(StepResult.Success);
    }

    public Task<StepResult> CloseAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.steamlink.close");
        return Task.FromResult(StepResult.Success);
    }
}
