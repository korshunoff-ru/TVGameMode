namespace TvGameMode.App.ViewModels.Settings;

public sealed record SaveResult(SaveOutcome Outcome, bool IsAutostartFailed = false);
