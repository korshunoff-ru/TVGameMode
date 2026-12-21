namespace TvGameMode.Core.Config;

public enum ConfigLoadOutcome
{
    Loaded,
    FirstRun,
    RestoredFromBackup,
    ResetAfterCorruption,
}
