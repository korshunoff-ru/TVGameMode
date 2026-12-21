using Microsoft.Win32;

namespace TvGameMode.Platform.Display.Monitors;

internal static class EdidRegistry
{
    private const char DevicePathSeparator = '#';
    private const int HardwareIdIndex = 1;
    private const int InstanceIndex = 2;
    private const int MinimumPathParts = 3;
    private const string EnumKeyPrefix = @"SYSTEM\CurrentControlSet\Enum\DISPLAY";
    private const string DeviceParameters = "Device Parameters";
    private const string EdidValueName = "EDID";

    public static byte[]? Read(string monitorDevicePath)
    {
        var parts = monitorDevicePath.Split(DevicePathSeparator);
        if (parts.Length < MinimumPathParts)
            return null;

        var keyPath = $@"{EnumKeyPrefix}\{parts[HardwareIdIndex]}\{parts[InstanceIndex]}\{DeviceParameters}";
        using var key = Registry.LocalMachine.OpenSubKey(keyPath);
        return key?.GetValue(EdidValueName) as byte[];
    }
}
