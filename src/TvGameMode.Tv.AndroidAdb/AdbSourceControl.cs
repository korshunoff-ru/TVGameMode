using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbSourceControl(AdbTvInputQuery query, AdbInputSwitcher switcher, AdbAppLauncher apps) : ITvSourceControl
{
    public async Task<Result<TvSource?>> CaptureAsync(CancellationToken cancellationToken)
    {
        var inputs = await query.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (inputs.Value is not { } known)
            return Result.Fail<TvSource?>(inputs.Failure ?? new StepFailure(FailureKind.TvSourceUnreadable));

        return known.ActiveHdmi() is { } hdmiInput
            ? Result.Ok<TvSource?>(TvSource.Hdmi(hdmiInput))
            : await apps.ReadForegroundAsync(cancellationToken).ConfigureAwait(false);
    }

    public Task<StepResult> RestoreAsync(TvSource source, CancellationToken cancellationToken) =>
        source switch
        {
            { HdmiInput: { } hdmiInput } => switcher.SwitchToHdmiAsync(hdmiInput, cancellationToken),
            { AppId: { } appId } => apps.OpenAsync(appId, cancellationToken),
            _ => Task.FromResult(StepResult.Success),
        };
}
