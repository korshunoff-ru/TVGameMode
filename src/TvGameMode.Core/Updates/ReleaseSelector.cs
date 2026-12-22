namespace TvGameMode.Core.Updates;

public static class ReleaseSelector
{
    public static Release? FindNewer(ReleaseVersion installed, IEnumerable<Release> releases) =>
        releases
            .Where(release => installed.IsPrerelease || !release.Version.IsPrerelease)
            .Where(release => release.Version > installed)
            .MaxBy(release => release.Version);
}
