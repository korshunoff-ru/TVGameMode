namespace TvGameMode.Platform.Steam;

internal static class BigPictureTitleMatcher
{
    private const string FallbackMarker = "Big Picture";

    public static bool Matches(string windowTitle, string? localizedTitle) =>
        localizedTitle is null
            ? windowTitle.Contains(FallbackMarker, StringComparison.OrdinalIgnoreCase)
            : string.Equals(windowTitle, localizedTitle, StringComparison.Ordinal);
}
