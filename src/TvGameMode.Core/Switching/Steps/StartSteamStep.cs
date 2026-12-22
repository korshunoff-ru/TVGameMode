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
        if (IsTvDisplayMissing(context))
            return StepResult.Success;

        var settings = context.Settings.Steam;
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        var result = state switch
        {
            SteamState.NotRunning when settings.StartIfClosed =>
                await steam.LaunchAsync(new SteamLaunchRequest(settings.Path, IsBigPictureWanted(context)), cancellationToken).ConfigureAwait(false),
            SteamState.Running when IsBigPictureWanted(context) =>
                await steam.OpenBigPictureAsync(cancellationToken).ConfigureAwait(false),
            _ => StepResult.Success,
        };

        return result.IsSuccess && IsBigPictureExpected(context, state)
            ? await WaitForBigPictureAsync(cancellationToken).ConfigureAwait(false)
            : result;
    }

    private bool IsTvDisplayMissing(SwitchContext context) =>
        !context.Settings.SmartTv.IsStreaming
        && MonitorAvailability.FindMissing(context.Settings.Displays, context.Profile.Topology, displays.ListMonitors()) is not null;

    private static bool IsBigPictureWanted(SwitchContext context) =>
        context.Settings.Steam.BigPicture && !context.Settings.SmartTv.IsStreaming;

    private static bool IsBigPictureExpected(SwitchContext context, SteamState initial) =>
        IsBigPictureWanted(context)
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
