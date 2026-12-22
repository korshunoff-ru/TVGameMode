using System.Runtime.InteropServices;
using TvGameMode.Core.Gamepad;
using Windows.Win32;
using Windows.Win32.Devices.DeviceAndDriverInstallation;
using Windows.Win32.Devices.Properties;

namespace TvGameMode.Platform.Gamepad.Native;

internal static class UsbProductName
{
    private const int MaxNameLength = 256;
    private const uint PresentUsbDevices = PInvoke.CM_GETIDLIST_FILTER_ENUMERATOR | PInvoke.CM_GETIDLIST_FILTER_PRESENT;

    public static string? Find(GamepadDevice device) =>
        ListInstances($@"USB\VID_{device.VendorId:X4}&PID_{device.ProductId:X4}")
            .Select(ReadReportedName)
            .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name));

    private static unsafe string[] ListInstances(string enumerator)
    {
        if (PInvoke.CM_Get_Device_ID_List_Size(out var length, enumerator, PresentUsbDevices) != CONFIGRET.CR_SUCCESS || length == 0)
            return [];

        var buffer = new char[length];
        fixed (char* filter = enumerator)
        fixed (char* list = buffer)
        {
            return PInvoke.CM_Get_Device_ID_List(filter, list, length, PresentUsbDevices) == CONFIGRET.CR_SUCCESS
                ? new string(buffer).Split('\0', StringSplitOptions.RemoveEmptyEntries)
                : [];
        }
    }

    private static unsafe string? ReadReportedName(string instanceId)
    {
        uint node;
        fixed (char* id = instanceId)
        {
            if (PInvoke.CM_Locate_DevNode(out node, id, CM_LOCATE_DEVNODE_FLAGS.CM_LOCATE_DEVNODE_NORMAL) != CONFIGRET.CR_SUCCESS)
                return null;
        }

        var buffer = new char[MaxNameLength];
        var size = (uint)(buffer.Length * sizeof(char));
        var result = PInvoke.CM_Get_DevNode_Property(node, PInvoke.DEVPKEY_Device_BusReportedDeviceDesc, out var type, MemoryMarshal.AsBytes(buffer.AsSpan()), ref size, 0);
        return result == CONFIGRET.CR_SUCCESS && type == DEVPROPTYPE.DEVPROP_TYPE_STRING
            ? new string(buffer, 0, (int)size / sizeof(char)).TrimEnd('\0')
            : null;
    }
}
