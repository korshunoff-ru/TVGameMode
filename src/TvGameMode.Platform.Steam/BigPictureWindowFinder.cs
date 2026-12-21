using Windows.Win32;
using Windows.Win32.Foundation;

namespace TvGameMode.Platform.Steam;

internal static class BigPictureWindowFinder
{
    private const string TitleMarker = "Big Picture";
    private const int TitleBufferLength = 128;

    public static bool IsOpen(IReadOnlySet<uint> steamProcessIds)
    {
        var isFound = false;
        PInvoke.EnumWindows((window, _) =>
        {
            isFound = isFound || IsBigPictureWindow(window, steamProcessIds);
            return !isFound;
        }, 0);
        return isFound;
    }

    private static bool IsBigPictureWindow(HWND window, IReadOnlySet<uint> steamProcessIds) =>
        PInvoke.IsWindowVisible(window) && BelongsToSteam(window, steamProcessIds) && ReadTitle(window).Contains(TitleMarker, StringComparison.Ordinal);

    private static unsafe bool BelongsToSteam(HWND window, IReadOnlySet<uint> steamProcessIds)
    {
        uint processId;
        var threadId = PInvoke.GetWindowThreadProcessId(window, &processId);
        return threadId != 0 && steamProcessIds.Contains(processId);
    }

    private static string ReadTitle(HWND window)
    {
        Span<char> buffer = stackalloc char[TitleBufferLength];
        var length = PInvoke.GetWindowText(window, buffer);
        return new string(buffer[..length]);
    }
}
