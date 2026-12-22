using System.Text.Json.Nodes;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsSourceControl(WebOsCommandExecutor executor, WebOsTarget target) : ITvSourceControl
{
    private const string AppIdKey = "id";

    public async Task<Result<TvSource?>> CaptureAsync(CancellationToken cancellationToken)
    {
        var command = new WebOsCommand(WebOsProtocol.ForegroundAppUri, null, FailureKind.TvSourceUnreadable);
        var response = await executor.QueryAsync(target, command, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccess)
            return Result.Fail<TvSource?>(response.Failure);

        var appId = response.Value?.AppId;
        return Result.Ok(string.IsNullOrEmpty(appId) ? null : TvSource.App(appId));
    }

    public Task<StepResult> RestoreAsync(TvSource source, CancellationToken cancellationToken)
    {
        if (source.AppId is not { } appId)
            return Task.FromResult(StepResult.Success);

        var payload = new JsonObject { [AppIdKey] = appId };
        var command = new WebOsCommand(WebOsProtocol.LaunchUri, payload, FailureKind.TvSourceRestoreFailed);
        return executor.ExecuteAsync(target, command, cancellationToken);
    }
}
