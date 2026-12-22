using Microsoft.Extensions.Logging;
using TvGameMode.Core.Logging;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Updates;

public sealed class UpdateService(InstalledApp installed, IReleaseFeed feed, IUpdatePackages packages, ILogger<UpdateService> logger) : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    public event EventHandler<UpdateState>? StateChanged;

    public UpdateState State { get; private set; } = new(UpdateStage.Idle);

    public bool IsSupported => installed.CanUpdate;

    public Task FindAsync(CancellationToken cancellationToken) => RunAsync(FindUpdateAsync, cancellationToken);

    public Task CheckAsync(CancellationToken cancellationToken) => RunAsync(PrepareUpdateAsync, cancellationToken);

    public void Dispose() => _gate.Dispose();

    private async Task RunAsync(Func<CancellationToken, Task<UpdateState>> search, CancellationToken cancellationToken)
    {
        if (!IsSupported || !await _gate.WaitAsync(TimeSpan.Zero, cancellationToken).ConfigureAwait(false))
            return;

        try
        {
            Report(new UpdateState(UpdateStage.Checking));
            Report(await search(cancellationToken).ConfigureAwait(false));
        }
        catch (OperationCanceledException)
        {
            Report(new UpdateState(UpdateStage.Idle));
            throw;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<UpdateState> FindUpdateAsync(CancellationToken cancellationToken) =>
        StateOf(await FindNewerAsync(cancellationToken).ConfigureAwait(false));

    private async Task<UpdateState> PrepareUpdateAsync(CancellationToken cancellationToken)
    {
        var search = await FindNewerAsync(cancellationToken).ConfigureAwait(false);
        var state = StateOf(search);
        return state.Stage == UpdateStage.Available && search.Value is { } newer
            ? await DownloadAsync(newer, cancellationToken).ConfigureAwait(false)
            : state;
    }

    private UpdateState StateOf(Result<Release?> search) =>
        search switch
        {
            { IsSuccess: false } => new UpdateState(UpdateStage.Failed),
            { Value: null } => new UpdateState(UpdateStage.UpToDate),
            { Value: { } newer } when newer.Version == packages.FindReady() => new UpdateState(UpdateStage.Ready, newer.Version),
            { Value: { } newer } => new UpdateState(UpdateStage.Available, newer.Version),
        };

    private async Task<Result<Release?>> FindNewerAsync(CancellationToken cancellationToken)
    {
        var releases = await feed.ListAsync(cancellationToken).ConfigureAwait(false);
        if (releases.Value is not { } listed)
        {
            logger.LogWarning("Updates could not be checked: {Failure}", releases.Failure?.Kind);
            return Result.Fail<Release?>(releases.Failure ?? new StepFailure(FailureKind.UpdateFeedUnavailable));
        }

        return Result.Ok(ReleaseSelector.FindNewer(installed.Version, listed));
    }

    private async Task<UpdateState> DownloadAsync(Release release, CancellationToken cancellationToken)
    {
        var result = await packages.DownloadAsync(release, cancellationToken).ConfigureAwait(false);
        if (result.IsSuccess)
        {
            logger.LogSuccess("Version {Version} is downloaded and will be installed on the next start", release.Version);
            return new UpdateState(UpdateStage.Ready, release.Version);
        }

        LogFailure(release.Version, result.Failure);
        return new UpdateState(UpdateStage.Failed);
    }

    private void LogFailure(ReleaseVersion version, StepFailure? failure)
    {
        if (failure?.Kind == FailureKind.UpdateDamaged)
            logger.LogError("Version {Version} does not match its SHA-256 and was deleted", version);
        else
            logger.LogWarning("Version {Version} could not be downloaded: {Failure}", version, failure?.Kind);
    }

    private void Report(UpdateState state)
    {
        State = state;
        StateChanged?.Invoke(this, state);
    }
}
