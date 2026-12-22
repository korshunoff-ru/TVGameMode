using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;

namespace TvGameMode.Core.Setup;

public sealed record ConnectedDevices(IReadOnlyList<MonitorInfo> Monitors, IReadOnlyList<AudioEndpoint> Endpoints);
