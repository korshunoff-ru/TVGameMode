using System.Runtime.InteropServices;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct SetHdrStatePacket
{
    public DISPLAYCONFIG_DEVICE_INFO_HEADER Header;
    public uint Value;
}
