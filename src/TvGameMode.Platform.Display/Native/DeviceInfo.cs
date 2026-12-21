using System.Runtime.CompilerServices;
using TvGameMode.Core.Results;
using Windows.Win32;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

internal static unsafe class DeviceInfo
{
    private const int Success = 0;

    public static Result<T> Get<T>(DISPLAYCONFIG_DEVICE_INFO_TYPE type, DeviceKey key)
        where T : unmanaged
    {
        var packet = default(T);
        ref var header = ref Unsafe.As<T, DISPLAYCONFIG_DEVICE_INFO_HEADER>(ref packet);
        header = CreateHeader<T>(type, key);
        var error = PInvoke.DisplayConfigGetDeviceInfo(ref header);
        return error == Success ? Result.Ok(packet) : Result.Fail<T>(Failure(nameof(PInvoke.DisplayConfigGetDeviceInfo), error));
    }

    public static StepResult Set<T>(T packet, DISPLAYCONFIG_DEVICE_INFO_TYPE type, DeviceKey key)
        where T : unmanaged
    {
        ref var header = ref Unsafe.As<T, DISPLAYCONFIG_DEVICE_INFO_HEADER>(ref packet);
        header = CreateHeader<T>(type, key);
        var error = PInvoke.DisplayConfigSetDeviceInfo(in header);
        return error == Success ? StepResult.Success : StepResult.Failed(Failure(nameof(PInvoke.DisplayConfigSetDeviceInfo), error));
    }

    private static DISPLAYCONFIG_DEVICE_INFO_HEADER CreateHeader<T>(DISPLAYCONFIG_DEVICE_INFO_TYPE type, DeviceKey key)
        where T : unmanaged =>
        new()
        {
            type = type,
            size = (uint)sizeof(T),
            adapterId = key.Adapter,
            id = key.Id,
        };

    private static StepFailure Failure(string function, int error) =>
        new(FailureKind.DisplayApplyFailed, $"{function} {error}");
}
