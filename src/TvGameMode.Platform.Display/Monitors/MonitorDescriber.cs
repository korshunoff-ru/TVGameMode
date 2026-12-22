using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Platform.Display.Edid;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class MonitorDescriber
{
    private const string UnknownName = "Unknown display";

    public static MonitorTarget? Describe(DISPLAYCONFIG_PATH_INFO path)
    {
        var key = PathKeys.Target(path);
        var name = DeviceInfo.Get<DISPLAYCONFIG_TARGET_DEVICE_NAME>(DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME, key);
        if (!name.IsSuccess || !MonitorId.TryCreate(name.Value.monitorDevicePath.ToString(), out var id))
            return null;

        var facts = new MonitorFacts(id, name.Value, key);
        return new MonitorTarget(CreateInfo(facts, ReadModes(path, facts)), key);
    }

    private static MonitorInfo CreateInfo(MonitorFacts facts, MonitorModes modes) =>
        new(
            facts.Id,
            FriendlyName(facts.Name),
            ConnectorNames.For(facts.Name.outputTechnology),
            modes.Native,
            HdrController.IsSupported(facts.Key),
            modes.Supported,
            EdidCodes.Create(facts.Name.edidManufactureId, facts.Name.edidProductCodeId))
        {
            DiagonalCentimeters = EdidSize.DiagonalCentimeters(EdidRegistry.Read(facts.Id.Value)),
        };

    private static string FriendlyName(DISPLAYCONFIG_TARGET_DEVICE_NAME name) =>
        name.monitorFriendlyDeviceName.ToString() is { Length: > 0 } text ? text : UnknownName;

    private static MonitorModes ReadModes(DISPLAYCONFIG_PATH_INFO path, MonitorFacts facts)
    {
        var enumerated = ReadActiveModes(path);
        var native = NativeMode(facts.Key, enumerated);
        return new MonitorModes(native, enumerated.Count > 0 ? enumerated : InactiveModes.Read(facts.Id.Value, native));
    }

    private static IReadOnlyList<VideoMode> ReadActiveModes(DISPLAYCONFIG_PATH_INFO path) =>
        PathKeys.IsActive(path) && GdiSourceNames.Find(PathKeys.Source(path)) is { } gdiName ? SupportedModes.Read(gdiName) : [];

    private static VideoMode NativeMode(DeviceKey key, IReadOnlyList<VideoMode> modes)
    {
        var preferred = DeviceInfo.Get<DISPLAYCONFIG_TARGET_PREFERRED_MODE>(DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_PREFERRED_MODE, key);
        if (preferred.IsSuccess && TryConvert(preferred.Value, out var mode))
            return mode;

        return modes.Count > 0 ? modes[0] : default;
    }

    private static bool TryConvert(DISPLAYCONFIG_TARGET_PREFERRED_MODE preferred, out VideoMode mode)
    {
        mode = default;
        if (!DisplayResolution.TryCreate((int)preferred.width, (int)preferred.height, out var resolution))
            return false;

        mode = new VideoMode(resolution, RefreshRates.Round(preferred.targetMode.targetVideoSignalInfo.vSyncFreq));
        return true;
    }
}
