using System.Runtime.InteropServices;
using TvGameMode.Core.Display;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Native;

internal static class SnapshotCodec
{
    private const int CountSize = sizeof(int);
    private const int HeaderSize = CountSize * 2;

    public static DisplaySnapshot Encode(CcdConfiguration configuration)
    {
        var pathBytes = MemoryMarshal.AsBytes(configuration.Paths.AsSpan());
        var modeBytes = MemoryMarshal.AsBytes(configuration.Modes.AsSpan());
        var buffer = new byte[HeaderSize + pathBytes.Length + modeBytes.Length];
        BitConverter.TryWriteBytes(buffer.AsSpan(0, CountSize), configuration.Paths.Length);
        BitConverter.TryWriteBytes(buffer.AsSpan(CountSize, CountSize), configuration.Modes.Length);
        pathBytes.CopyTo(buffer.AsSpan(HeaderSize));
        modeBytes.CopyTo(buffer.AsSpan(HeaderSize + pathBytes.Length));
        return new DisplaySnapshot(buffer);
    }

    public static bool TryDecode(DisplaySnapshot snapshot, out CcdConfiguration configuration)
    {
        configuration = null!;
        var data = snapshot.Data.Span;
        if (data.Length < HeaderSize)
            return false;

        var paths = new DISPLAYCONFIG_PATH_INFO[BitConverter.ToInt32(data[..CountSize])];
        var modes = new DISPLAYCONFIG_MODE_INFO[BitConverter.ToInt32(data.Slice(CountSize, CountSize))];
        var pathBytes = MemoryMarshal.AsBytes(paths.AsSpan());
        var modeBytes = MemoryMarshal.AsBytes(modes.AsSpan());
        if (data.Length != HeaderSize + pathBytes.Length + modeBytes.Length)
            return false;

        data.Slice(HeaderSize, pathBytes.Length).CopyTo(pathBytes);
        data[(HeaderSize + pathBytes.Length)..].CopyTo(modeBytes);
        configuration = new CcdConfiguration(paths, modes);
        return true;
    }
}
