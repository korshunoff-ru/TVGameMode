using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

internal sealed record CcdConfiguration(DISPLAYCONFIG_PATH_INFO[] Paths, DISPLAYCONFIG_MODE_INFO[] Modes)
{
    public int FindPathIndex(DeviceKey target) =>
        Array.FindIndex(Paths, path => PathKeys.Target(path) == target);
}
