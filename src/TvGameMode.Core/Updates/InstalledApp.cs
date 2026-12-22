namespace TvGameMode.Core.Updates;

public sealed record InstalledApp(ReleaseVersion Version, string Executable, bool CanUpdate);
