using TvGameMode.Core.Display;
using TvGameMode.Platform.Display.Native;

namespace TvGameMode.Platform.Display.Monitors;

internal sealed record MonitorTarget(MonitorInfo Info, DeviceKey Target);
