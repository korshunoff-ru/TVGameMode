using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;

namespace TvGameMode.Platform.Display.Edid;

internal static class VideoCodes
{
    private const int FirstNativeFlagged = 129;
    private const int LastNativeFlagged = 192;
    private const int NativeFlag = 0x80;

    private static readonly Dictionary<int, (int Width, int Height, int Hertz)> Progressive = new()
    {
        [1] = (640, 480, 60),
        [2] = (720, 480, 60),
        [3] = (720, 480, 60),
        [4] = (1280, 720, 60),
        [16] = (1920, 1080, 60),
        [17] = (720, 576, 50),
        [18] = (720, 576, 50),
        [19] = (1280, 720, 50),
        [31] = (1920, 1080, 50),
        [32] = (1920, 1080, 24),
        [33] = (1920, 1080, 25),
        [34] = (1920, 1080, 30),
        [41] = (1280, 720, 100),
        [47] = (1280, 720, 120),
        [60] = (1280, 720, 24),
        [61] = (1280, 720, 25),
        [62] = (1280, 720, 30),
        [63] = (1920, 1080, 120),
        [64] = (1920, 1080, 100),
        [93] = (3840, 2160, 24),
        [94] = (3840, 2160, 25),
        [95] = (3840, 2160, 30),
        [96] = (3840, 2160, 50),
        [97] = (3840, 2160, 60),
        [98] = (4096, 2160, 24),
        [99] = (4096, 2160, 25),
        [100] = (4096, 2160, 30),
        [101] = (4096, 2160, 50),
        [102] = (4096, 2160, 60),
        [114] = (3840, 2160, 48),
        [115] = (4096, 2160, 48),
        [117] = (3840, 2160, 100),
        [118] = (3840, 2160, 120),
    };

    public static bool TryGet(byte code, out VideoMode mode)
    {
        mode = default;
        var vic = code is >= FirstNativeFlagged and <= LastNativeFlagged ? code & ~NativeFlag : code;
        if (!Progressive.TryGetValue(vic, out var entry) || !DisplayResolution.TryCreate(entry.Width, entry.Height, out var resolution))
            return false;

        mode = new VideoMode(resolution, entry.Hertz);
        return true;
    }
}
