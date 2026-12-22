using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbAppLauncher(AdbConnection connection, AdbDevice device)
{
    private const string LauncherCategory = "android.intent.category.LEANBACK_LAUNCHER";
    private const string LaunchAbortedMarker = "monkey aborted";

    public async Task<Result<TvSource?>> ReadForegroundAsync(CancellationToken cancellationToken)
    {
        var result = await connection.ShellAsync(device, ["dumpsys", "activity", "activities"], cancellationToken).ConfigureAwait(false);
        if (result.Value is not { IsSuccess: true } output)
            return Result.Fail<TvSource?>(result.Failure ?? new StepFailure(FailureKind.TvSourceUnreadable, device.Ip.Value));

        var package = AdbForegroundAppParser.Parse(output.Text);
        return Result.Ok(package is null ? null : TvSource.App(package));
    }

    public async Task<StepResult> OpenAsync(string package, CancellationToken cancellationToken)
    {
        var launched = await LaunchAsync(package, FailureKind.TvSourceRestoreFailed, cancellationToken).ConfigureAwait(false);
        return launched.IsFailed
            ? await connection.SendKeyAsync(device, AdbKeyPress.Home, cancellationToken).ConfigureAwait(false)
            : launched;
    }

    public async Task<StepResult> LaunchAsync(string package, FailureKind failureKind, CancellationToken cancellationToken)
    {
        var result = await connection
            .ShellAsync(device, ["monkey", "-p", package, "-c", LauncherCategory, "1"], cancellationToken)
            .ConfigureAwait(false);
        var isLaunched = result.Value is { IsSuccess: true } output
            && !output.Text.Contains(LaunchAbortedMarker, StringComparison.OrdinalIgnoreCase);
        return isLaunched ? StepResult.Success : StepResult.Failed(result.Failure ?? new StepFailure(failureKind, device.Ip.Value));
    }
}
