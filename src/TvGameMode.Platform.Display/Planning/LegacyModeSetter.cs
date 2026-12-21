using TvGameMode.Core.Display;
using TvGameMode.Core.Results;
using Windows.Win32;
using Windows.Win32.Graphics.Gdi;

namespace TvGameMode.Platform.Display.Planning;

internal static unsafe class LegacyModeSetter
{
    public static StepResult Apply(string gdiDeviceName, VideoMode videoMode)
    {
        var devMode = new DEVMODEW
        {
            dmSize = (ushort)sizeof(DEVMODEW),
            dmFields = DEVMODE_FIELD_FLAGS.DM_PELSWIDTH | DEVMODE_FIELD_FLAGS.DM_PELSHEIGHT | DEVMODE_FIELD_FLAGS.DM_DISPLAYFREQUENCY,
            dmPelsWidth = (uint)videoMode.Resolution.Width,
            dmPelsHeight = (uint)videoMode.Resolution.Height,
            dmDisplayFrequency = (uint)videoMode.RefreshHz,
        };

        return Report(Change(gdiDeviceName, devMode));
    }

    private static DISP_CHANGE Change(string gdiDeviceName, DEVMODEW devMode)
    {
        fixed (char* deviceName = gdiDeviceName)
            return PInvoke.ChangeDisplaySettingsEx(deviceName, &devMode, default, CDS_TYPE.CDS_UPDATEREGISTRY, null);
    }

    private static StepResult Report(DISP_CHANGE outcome) =>
        outcome == DISP_CHANGE.DISP_CHANGE_SUCCESSFUL
            ? StepResult.Success
            : StepResult.Warning(new StepFailure(FailureKind.DisplayApplyFailed, $"ChangeDisplaySettingsEx {outcome}"));
}
