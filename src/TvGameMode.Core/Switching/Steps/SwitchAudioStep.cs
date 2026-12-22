using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class SwitchAudioStep(IAudioService audio, TimeProvider time) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.SwitchAudio;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => true;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var target = context.Profile.Audio;
        if (target is null)
            return StepResult.Warning(new StepFailure(FailureKind.AudioEndpointMissing));

        var endpoint = await WaitForEndpointAsync(target, cancellationToken).ConfigureAwait(false);
        if (endpoint is null)
            return StepResult.Warning(new StepFailure(FailureKind.AudioEndpointMissing, target.Name));

        context.State.AudioEndpoint = endpoint;
        return await audio.SetDefaultAsync(endpoint, context.AudioRoles, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AudioEndpoint?> WaitForEndpointAsync(AudioSelection target, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= TimeoutPolicy.AudioLookupAttempts; attempt++)
        {
            if (FindActive(target) is { } endpoint)
                return endpoint;

            if (attempt < TimeoutPolicy.AudioLookupAttempts)
                await Task.Delay(TimeoutPolicy.AudioRetryInterval, time, cancellationToken).ConfigureAwait(false);
        }

        return null;
    }

    private AudioEndpoint? FindActive(AudioSelection target) =>
        audio.FindActive(target.Id)
        ?? audio.ListEndpoints().FirstOrDefault(endpoint => endpoint.IsActive && endpoint.Name == target.Name);
}
