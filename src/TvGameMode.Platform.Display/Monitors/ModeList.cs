using TvGameMode.Core.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class ModeList
{
    public static IReadOnlyList<VideoMode> Sorted(IEnumerable<VideoMode> modes) =>
        [
            .. modes
                .Distinct()
                .OrderByDescending(mode => mode.Resolution.Width)
                .ThenByDescending(mode => mode.Resolution.Height)
                .ThenByDescending(mode => mode.RefreshHz),
        ];
}
