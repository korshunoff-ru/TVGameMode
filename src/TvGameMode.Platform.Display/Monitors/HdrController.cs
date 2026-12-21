using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class HdrController
{
    private const int HdrStateMinimumBuild = 26100;
    private const uint HdrEnabledValue = 1;

    public static bool IsSupported(DeviceKey target)
    {
        var info = DeviceInfo.Get<DISPLAYCONFIG_GET_ADVANCED_COLOR_INFO>(DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_ADVANCED_COLOR_INFO, target);
        return info.IsSuccess && info.Value.advancedColorSupported;
    }

    public static StepResult Apply(HdrSetting setting, DeviceKey target)
    {
        if (setting == HdrSetting.Keep)
            return StepResult.Success;

        if (!IsSupported(target))
            return StepResult.Warning(new StepFailure(FailureKind.DisplayApplyFailed, "HDR is not supported by the display"));

        var result = Toggle(setting == HdrSetting.On, target);
        return result.IsSuccess ? result : StepResult.Warning(result.Failure!);
    }

    private static StepResult Toggle(bool isEnabled, DeviceKey target)
    {
        if (Environment.OSVersion.Version.Build < HdrStateMinimumBuild)
            return SetAdvancedColor(isEnabled, target);

        var hdrState = SetHdrState(isEnabled, target);
        return hdrState.IsSuccess ? hdrState : SetAdvancedColor(isEnabled, target);
    }

    private static StepResult SetHdrState(bool isEnabled, DeviceKey target)
    {
        var packet = new SetHdrStatePacket { Value = isEnabled ? HdrEnabledValue : 0 };
        return DeviceInfo.Set(packet, DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_SET_HDR_STATE, target);
    }

    private static StepResult SetAdvancedColor(bool isEnabled, DeviceKey target)
    {
        var packet = new DISPLAYCONFIG_SET_ADVANCED_COLOR_STATE { enableAdvancedColor = isEnabled };
        return DeviceInfo.Set(packet, DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_SET_ADVANCED_COLOR_STATE, target);
    }
}
