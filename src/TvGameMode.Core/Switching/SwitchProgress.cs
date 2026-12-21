namespace TvGameMode.Core.Switching;

public sealed record SwitchProgress(SwitchStepId Step, int Number, int Total);
