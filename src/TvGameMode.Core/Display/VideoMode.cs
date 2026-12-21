using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Display;

public readonly record struct VideoMode(DisplayResolution Resolution, int RefreshHz);
