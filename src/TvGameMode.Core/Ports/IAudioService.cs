using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IAudioService
{
    event EventHandler? EndpointsChanged;

    IReadOnlyList<AudioEndpoint> ListEndpoints();

    AudioEndpoint? FindActive(AudioEndpointId id);

    Task<StepResult> SetDefaultAsync(AudioEndpoint endpoint, AudioRoles roles, CancellationToken cancellationToken);

    Task<StepResult> SetVolumeAsync(AudioEndpoint endpoint, VolumeSetting.Level level, CancellationToken cancellationToken);
}
