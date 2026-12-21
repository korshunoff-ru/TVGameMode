using TvGameMode.Core.Display;
using TvGameMode.Platform.Display.Edid;

namespace TvGameMode.Platform.Display.Monitors;

internal static class InactiveModes
{
    public static IReadOnlyList<VideoMode> Read(string monitorDevicePath, VideoMode native)
    {
        var fromEdid = EdidRegistry.Read(monitorDevicePath) is { } edid ? EdidParser.Parse(edid) : [];
        var known = ModeList.Sorted(native.Resolution.Width > 0 ? [.. fromEdid, native] : fromEdid);
        return known.Count > 0 ? known : [native];
    }
}
