using TvGameMode.Core.Results;
using Windows.Win32;
using Windows.Win32.Devices.Display;
using Windows.Win32.Foundation;

namespace TvGameMode.Platform.Display.Native;

internal static class CcdQuery
{
    private const int MaxAttempts = 3;

    public static Result<CcdConfiguration> Read(QUERY_DISPLAY_CONFIG_FLAGS flags)
    {
        var error = WIN32_ERROR.ERROR_INSUFFICIENT_BUFFER;
        for (var attempt = 0; attempt < MaxAttempts && error == WIN32_ERROR.ERROR_INSUFFICIENT_BUFFER; attempt++)
        {
            var configuration = TryRead(flags, out error);
            if (configuration is not null)
                return Result.Ok(configuration);
        }

        return Result.Fail<CcdConfiguration>(new StepFailure(FailureKind.Unexpected, $"QueryDisplayConfig {error}"));
    }

    private static CcdConfiguration? TryRead(QUERY_DISPLAY_CONFIG_FLAGS flags, out WIN32_ERROR error)
    {
        error = PInvoke.GetDisplayConfigBufferSizes(flags, out var pathCount, out var modeCount);
        if (error != WIN32_ERROR.ERROR_SUCCESS)
            return null;

        var paths = new DISPLAYCONFIG_PATH_INFO[pathCount];
        var modes = new DISPLAYCONFIG_MODE_INFO[modeCount];
        error = PInvoke.QueryDisplayConfig(flags, ref pathCount, paths, ref modeCount, modes);
        return error == WIN32_ERROR.ERROR_SUCCESS
            ? new CcdConfiguration(paths[..(int)pathCount], modes[..(int)modeCount])
            : null;
    }
}
