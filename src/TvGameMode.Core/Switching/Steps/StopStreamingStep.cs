using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Switching.Steps;

public sealed class StopStreamingStep(ISteamService steam) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.StopStreaming;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsStreaming;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        if (state == SteamState.NotRunning)
            return StepResult.Success;

        return await steam.StopStreamingAsync(cancellationToken).ConfigureAwait(false);
    }
}
