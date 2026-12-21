using Windows.Win32.Foundation;

namespace TvGameMode.Platform.Display.Native;

internal readonly record struct DeviceKey(uint AdapterLow, int AdapterHigh, uint Id)
{
    public LUID Adapter => new() { LowPart = AdapterLow, HighPart = AdapterHigh };

    public static DeviceKey Of(LUID adapter, uint id) => new(adapter.LowPart, adapter.HighPart, id);
}
