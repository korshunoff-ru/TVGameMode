using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeAudioService(CallLog? log = null) : IAudioService
{
    private int _lookups;

    public event EventHandler? EndpointsChanged;

    public IReadOnlyList<AudioEndpoint> Endpoints { get; set; } = [];

    public int LookupsBeforeEndpointsAppear { get; set; }

    public StepResult SetDefaultResult { get; set; } = StepResult.Success;

    public StepResult SetVolumeResult { get; set; } = StepResult.Success;

    public int LookupCount => _lookups;

    public List<(AudioEndpoint Endpoint, AudioRoles Roles)> DefaultsSet { get; } = [];

    public List<(AudioEndpoint Endpoint, int Percent)> VolumesSet { get; } = [];

    public IReadOnlyList<AudioEndpoint> ListEndpoints() =>
        LookupsBeforeEndpointsAppear > 0 && _lookups <= LookupsBeforeEndpointsAppear
            ? [.. Endpoints.Select(endpoint => endpoint with { IsActive = false })]
            : Endpoints;

    public AudioEndpoint? FindActive(AudioEndpointId id)
    {
        _lookups++;
        if (_lookups <= LookupsBeforeEndpointsAppear)
            return null;

        return Endpoints.FirstOrDefault(endpoint => endpoint.Id == id && endpoint.IsActive);
    }

    public Task<StepResult> SetDefaultAsync(AudioEndpoint endpoint, AudioRoles roles, CancellationToken cancellationToken)
    {
        log?.Record("audio.default");
        DefaultsSet.Add((endpoint, roles));
        return Task.FromResult(SetDefaultResult);
    }

    public Task<StepResult> SetVolumeAsync(AudioEndpoint endpoint, VolumeSetting.Level level, CancellationToken cancellationToken)
    {
        log?.Record("audio.volume");
        VolumesSet.Add((endpoint, level.Percent));
        return Task.FromResult(SetVolumeResult);
    }

    public void RaiseEndpointsChanged() => EndpointsChanged?.Invoke(this, EventArgs.Empty);
}
