namespace TvGameMode.Core.Updates;

public sealed record Release(ReleaseVersion Version, Uri Package, Uri Checksum);
