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
        var result = await connection
            .ShellAsync(device, ["monkey", "-p", package, "-c", LauncherCategory, "1"], cancellationToken)
            .ConfigureAwait(false);
        if (result.Value is not { } output)
            return StepResult.Failed(result.Failure ?? new StepFailure(FailureKind.TvSourceRestoreFailed, device.Ip.Value));

        return output.IsSuccess && !output.Text.Contains(LaunchAbortedMarker, StringComparison.OrdinalIgnoreCase)
            ? StepResult.Success
            : await connection.SendKeyAsync(device, AdbKeyPress.Home, cancellationToken).ConfigureAwait(false);
    }
}
