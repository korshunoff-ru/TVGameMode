using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class GdiSourceNames
{
    public static string? Find(DeviceKey source)
    {
        var name = DeviceInfo.Get<DISPLAYCONFIG_SOURCE_DEVICE_NAME>(DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME, source);
        return name.IsSuccess ? name.Value.viewGdiDeviceName.ToString() : null;
    }
}
