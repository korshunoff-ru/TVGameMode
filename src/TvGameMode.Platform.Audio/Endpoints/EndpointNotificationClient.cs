using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace TvGameMode.Platform.Audio.Endpoints;

internal sealed class EndpointNotificationClient(Action onEndpointsChanged) : IMMNotificationClient
{
    public void OnDeviceStateChanged(string deviceId, DeviceState newState) => onEndpointsChanged();

    public void OnDeviceAdded(string pwstrDeviceId) => onEndpointsChanged();

    public void OnDeviceRemoved(string deviceId) => onEndpointsChanged();

    public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId)
    {
    }

    public void OnPropertyValueChanged(string pwstrDeviceId, PropertyKey key)
    {
    }
}
