using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class SetVolumeStep(IAudioService audio) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.SetVolume;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Profile.Volume is VolumeSetting.Level;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (context.Profile.Volume is not VolumeSetting.Level level || context.State.AudioEndpoint is not { } endpoint)
            return StepResult.Success;

        return await audio.SetVolumeAsync(endpoint, level, cancellationToken).ConfigureAwait(false);
    }
}
