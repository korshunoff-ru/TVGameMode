using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Audio.Endpoints;
using TvGameMode.Platform.Audio.Policy;

namespace TvGameMode.Platform.Audio;

internal sealed class WasapiAudioService : IAudioService, IDisposable
{
    private const DeviceState ListedStates = DeviceState.Active | DeviceState.Disabled | DeviceState.Unplugged | DeviceState.NotPresent;

    private readonly MMDeviceEnumerator _enumerator = new();
    private readonly EndpointNotificationClient _notifications;

    public WasapiAudioService()
    {
        _notifications = new EndpointNotificationClient(RaiseEndpointsChanged);
        _enumerator.RegisterEndpointNotificationCallback(_notifications);
    }

    public event EventHandler? EndpointsChanged;

    public IReadOnlyList<AudioEndpoint> ListEndpoints()
    {
        var defaultId = FindDefaultId();
        return
        [
            .. _enumerator.EnumerateAudioEndPoints(DataFlow.Render, ListedStates)
                .Select(DescribeReadable)
                .OfType<AudioEndpoint>()
                .Select(endpoint => endpoint with { IsDefault = endpoint.Id.Value == defaultId }),
        ];
    }

    public AudioEndpoint? FindActive(AudioEndpointId id)
    {
        try
        {
            using var device = _enumerator.GetDevice(id.Value);
            return device.State == DeviceState.Active ? Describe(device) : null;
        }
        catch (COMException)
        {
            return null;
        }
    }

    public Task<StepResult> SetDefaultAsync(AudioEndpoint endpoint, AudioRoles roles, CancellationToken cancellationToken) =>
        Task.FromResult(DefaultEndpointSetter.Set(endpoint.Id, roles));

    public Task<StepResult> SetVolumeAsync(AudioEndpoint endpoint, VolumeSetting.Level level, CancellationToken cancellationToken) =>
        Task.FromResult(EndpointVolumeSetter.Apply(_enumerator, endpoint.Id, level));

    public void Dispose()
    {
        _enumerator.UnregisterEndpointNotificationCallback(_notifications);
        _enumerator.Dispose();
    }

    private string? FindDefaultId()
    {
        if (!_enumerator.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
            return null;

        using var device = _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        return device.ID;
    }

    private static AudioEndpoint? DescribeReadable(MMDevice device)
    {
        try
        {
            return Describe(device);
        }
        catch (COMException)
        {
            return null;
        }
    }

    private static AudioEndpoint? Describe(MMDevice device) =>
        AudioEndpointId.TryCreate(device.ID, out var id)
            ? new AudioEndpoint(id, device.FriendlyName, device.State == DeviceState.Active) { IsPresent = device.State != DeviceState.NotPresent }
            : null;

    private void RaiseEndpointsChanged() => EndpointsChanged?.Invoke(this, EventArgs.Empty);
}
