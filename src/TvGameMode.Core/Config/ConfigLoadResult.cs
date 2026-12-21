using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed record ConfigLoadResult(AppSettings Settings, ConfigLoadOutcome Outcome, bool WereSecretsReset);
