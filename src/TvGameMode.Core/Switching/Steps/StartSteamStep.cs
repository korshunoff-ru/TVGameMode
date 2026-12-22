using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Switching.Steps;

public sealed class StartSteamStep(ISteamService steam, IDisplayService displays, TimeProvider time) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.StartSteam;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => true;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (MonitorAvailability.FindMissing(context.Settings.Displays, context.Profile.Topology, displays.ListMonitors()) is not null)
            return StepResult.Success;

        var settings = context.Settings.Steam;
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        var result = state switch
        {
            SteamState.NotRunning when settings.StartIfClosed =>
                await steam.LaunchAsync(new SteamLaunchRequest(settings.Path, settings.BigPicture), cancellationToken).ConfigureAwait(false),
            SteamState.Running when settings.BigPicture =>
                await steam.OpenBigPictureAsync(cancellationToken).ConfigureAwait(false),
            _ => StepResult.Success,
        };

        return result.IsSuccess && IsBigPictureExpected(context, state)
            ? await WaitForBigPictureAsync(cancellationToken).ConfigureAwait(false)
            : result;
    }

    private static bool IsBigPictureExpected(SwitchContext context, SteamState initial) =>
        context.Settings.Steam.BigPicture
        && (initial == SteamState.Running || (initial == SteamState.NotRunning && context.Settings.Steam.StartIfClosed));

    private async Task<StepResult> WaitForBigPictureAsync(CancellationToken cancellationToken)
    {
        var started = time.GetTimestamp();
        while (await steam.GetStateAsync(cancellationToken).ConfigureAwait(false) != SteamState.BigPicture)
        {
            if (time.GetElapsedTime(started) >= TimeoutPolicy.BigPictureWait)
                return StepResult.Warning(new StepFailure(FailureKind.SteamBigPictureTimeout));

            await Task.Delay(TimeoutPolicy.BigPicturePollInterval, time, cancellationToken).ConfigureAwait(false);
        }

        return StepResult.Success;
    }
}
