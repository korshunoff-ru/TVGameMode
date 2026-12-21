using TvGameMode.Core.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal sealed record MonitorModes(VideoMode Native, IReadOnlyList<VideoMode> Supported);
