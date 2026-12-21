using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Switching.Steps;

public sealed class StartSteamStep(ISteamService steam) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.StartSteam;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => true;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var settings = context.Settings.Steam;
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        return state switch
        {
            SteamState.NotRunning when settings.StartIfClosed =>
                await steam.LaunchAsync(new SteamLaunchRequest(settings.Path, settings.BigPicture), cancellationToken).ConfigureAwait(false),
            SteamState.Running when settings.BigPicture =>
                await steam.OpenBigPictureAsync(cancellationToken).ConfigureAwait(false),
            _ => StepResult.Success,
        };
    }
}
