namespace TvGameMode.Core.Config.Mappers;

internal static class DurationMapper
{
    private const double MaxSeconds = 3600;

    public static TimeSpan Read(double seconds, TimeSpan fallback) =>
        double.IsFinite(seconds) && seconds is >= 0 and <= MaxSeconds
            ? TimeSpan.FromSeconds(seconds)
            : fallback;

    public static double Write(TimeSpan duration) => duration.TotalSeconds;
}
