using TvGameMode.Core.Domain;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal sealed record MonitorFacts(MonitorId Id, DISPLAYCONFIG_TARGET_DEVICE_NAME Name, DeviceKey Key);
