namespace TvGameMode.Core.Updates;

public sealed record UpdateState(UpdateStage Stage, ReleaseVersion? Version = null);
