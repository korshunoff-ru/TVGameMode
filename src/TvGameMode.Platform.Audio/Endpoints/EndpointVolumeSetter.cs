using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Audio.Endpoints;

internal static class EndpointVolumeSetter
{
    private const float PercentScale = 100f;

    public static StepResult Apply(MMDeviceEnumerator enumerator, AudioEndpointId id, VolumeSetting.Level level)
    {
        try
        {
            using var device = enumerator.GetDevice(id.Value);
            device.AudioEndpointVolume.Mute = false;
            device.AudioEndpointVolume.MasterVolumeLevelScalar = level.Percent / PercentScale;
            return StepResult.Success;
        }
        catch (COMException exception)
        {
            return StepResult.Failed(new StepFailure(FailureKind.VolumeChangeFailed, $"0x{exception.HResult:X8}"));
        }
    }
}
