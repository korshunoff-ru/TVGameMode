using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Switching.Steps;

public sealed class CloseBigPictureStep(ISteamService steam) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.CloseBigPicture;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.Steam.CloseBigPictureOnPc;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        if (state != SteamState.BigPicture)
            return StepResult.Success;

        return await steam.CloseBigPictureAsync(cancellationToken).ConfigureAwait(false);
    }
}
