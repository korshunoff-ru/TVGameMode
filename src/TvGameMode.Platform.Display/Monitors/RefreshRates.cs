using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class RefreshRates
{
    public static int Round(DISPLAYCONFIG_RATIONAL rate) =>
        rate.Denominator == 0 ? 0 : (int)Math.Round((double)rate.Numerator / rate.Denominator);

    public static DISPLAYCONFIG_RATIONAL FromHertz(int hertz, uint scale) =>
        new() { Numerator = (uint)hertz * scale, Denominator = scale };
}
