using TvGameMode.Core.Results;
using Windows.Win32;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

internal static class CcdWriter
{
    private const int Success = 0;

    public static StepResult Apply(CcdConfiguration configuration, SET_DISPLAY_CONFIG_FLAGS flags)
    {
        var error = PInvoke.SetDisplayConfig(configuration.Paths, configuration.Modes, flags);
        return error == Success
            ? StepResult.Success
            : StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed, $"SetDisplayConfig {error}"));
    }

    public static StepResult ApplyExactThenFlexible(CcdConfiguration configuration)
    {
        var exact = Apply(configuration, CcdConstants.ExactFlags);
        return exact.IsSuccess ? exact : Apply(configuration, CcdConstants.FlexibleFlags);
    }
}
