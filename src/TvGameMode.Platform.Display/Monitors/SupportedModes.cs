using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using Windows.Win32;
using Windows.Win32.Graphics.Gdi;

namespace TvGameMode.Platform.Display.Monitors;

internal static unsafe class SupportedModes
{
    private const uint RequiredBitsPerPixel = 32;

    public static IReadOnlyList<VideoMode> Read(string gdiDeviceName)
    {
        var modes = new HashSet<VideoMode>();
        var devMode = new DEVMODEW { dmSize = (ushort)sizeof(DEVMODEW) };
        for (uint index = 0; PInvoke.EnumDisplaySettingsEx(gdiDeviceName, (ENUM_DISPLAY_SETTINGS_MODE)index, ref devMode, 0); index++)
        {
            if (TryConvert(devMode, out var mode))
                modes.Add(mode);
        }

        return [.. modes.OrderByDescending(mode => mode.Resolution.Width).ThenByDescending(mode => mode.Resolution.Height).ThenByDescending(mode => mode.RefreshHz)];
    }

    private static bool TryConvert(in DEVMODEW devMode, out VideoMode mode)
    {
        mode = default;
        if (devMode.dmBitsPerPel != RequiredBitsPerPixel)
            return false;

        if (!DisplayResolution.TryCreate((int)devMode.dmPelsWidth, (int)devMode.dmPelsHeight, out var resolution))
            return false;

        mode = new VideoMode(resolution, (int)devMode.dmDisplayFrequency);
        return true;
    }
}
