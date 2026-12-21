using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

internal static class PathKeys
{
    public static DeviceKey Target(in DISPLAYCONFIG_PATH_INFO path) =>
        DeviceKey.Of(path.targetInfo.adapterId, path.targetInfo.id);

    public static DeviceKey Source(in DISPLAYCONFIG_PATH_INFO path) =>
        DeviceKey.Of(path.sourceInfo.adapterId, path.sourceInfo.id);

    public static bool IsActive(in DISPLAYCONFIG_PATH_INFO path) => (path.flags & CcdConstants.PathActive) != 0;
}
