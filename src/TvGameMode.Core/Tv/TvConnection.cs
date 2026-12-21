using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Tv;

public sealed record TvConnection(SmartTvSettings Settings, Secret? Credential);
