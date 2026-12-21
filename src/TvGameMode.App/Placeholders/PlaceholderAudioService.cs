using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderAudioService : IAudioService
{
    public event EventHandler? EndpointsChanged
    {
        add { }
        remove { }
    }

    public IReadOnlyList<AudioEndpoint> ListEndpoints() => DemoDevices.Endpoints;

    public AudioEndpoint? FindActive(AudioEndpointId id) =>
        DemoDevices.Endpoints.FirstOrDefault(endpoint => endpoint.IsActive && endpoint.Id == id);

    public Task<StepResult> SetDefaultAsync(AudioEndpoint endpoint, AudioRoles roles, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);

    public Task<StepResult> SetVolumeAsync(AudioEndpoint endpoint, VolumeSetting.Level level, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);
}
