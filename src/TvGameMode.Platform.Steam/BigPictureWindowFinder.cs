using Windows.Win32;
using Windows.Win32.Foundation;

namespace TvGameMode.Platform.Steam;

internal static class BigPictureWindowFinder
{
    private const string WindowClassName = "SDL_app";
    private const int BufferLength = 256;

    public static bool IsOpen(IReadOnlySet<uint> webHelperProcessIds, string? localizedTitle)
    {
        var isFound = false;
        PInvoke.EnumWindows((window, _) =>
        {
            isFound = isFound || IsBigPictureWindow(window, webHelperProcessIds, localizedTitle);
            return !isFound;
        }, 0);
        return isFound;
    }

    private static bool IsBigPictureWindow(HWND window, IReadOnlySet<uint> webHelperProcessIds, string? localizedTitle) =>
        PInvoke.IsWindowVisible(window)
        && BelongsTo(window, webHelperProcessIds)
        && ReadClassName(window) == WindowClassName
        && BigPictureTitleMatcher.Matches(ReadTitle(window), localizedTitle);

    private static unsafe bool BelongsTo(HWND window, IReadOnlySet<uint> processIds)
    {
        uint processId;
        var threadId = PInvoke.GetWindowThreadProcessId(window, &processId);
        return threadId != 0 && processIds.Contains(processId);
    }

    private static string ReadClassName(HWND window)
    {
        Span<char> buffer = stackalloc char[BufferLength];
        var length = PInvoke.GetClassName(window, buffer);
        return new string(buffer[..length]);
    }

    private static string ReadTitle(HWND window)
    {
        Span<char> buffer = stackalloc char[BufferLength];
        var length = PInvoke.GetWindowText(window, buffer);
        return new string(buffer[..length]);
    }
}
