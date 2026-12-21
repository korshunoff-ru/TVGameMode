using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Display;

public sealed record DisplayState(IReadOnlyList<MonitorId> ActiveMonitors, MonitorId? PrimaryMonitor, bool IsCloned);
