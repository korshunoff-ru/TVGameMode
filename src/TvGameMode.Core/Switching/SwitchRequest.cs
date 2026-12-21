using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public sealed record SwitchRequest(AppSettings Settings, Mode Target);
