using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Settings;

public static class VideoModeIds
{
    public const string Unchanged = "keep";

    private const char RefreshSeparator = '@';

    public static string Of(VideoMode mode) => $"{mode.Resolution}{RefreshSeparator}{mode.RefreshHz}";

    public static string Of(DisplayResolution? resolution, int? refreshHz) =>
        resolution is { } value && refreshHz is { } hz ? Of(new VideoMode(value, hz)) : Unchanged;

    public static bool TryParse(string? id, out DisplayResolution resolution, out int refreshHz)
    {
        resolution = default;
        refreshHz = 0;
        var parts = id?.Split(RefreshSeparator);
        return parts is [var size, var hertz]
            && DisplayResolution.TryParse(size, out resolution)
            && int.TryParse(hertz, out refreshHz);
    }
}
