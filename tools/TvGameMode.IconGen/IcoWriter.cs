using System.IO;
using System.Text;

namespace TvGameMode.IconGen;

internal static class IcoWriter
{
    private const short IconType = 1;
    private const short Planes = 1;
    private const short BitsPerPixel = 32;
    private const int HeaderSize = 6;
    private const int EntrySize = 16;
    private const int MaxByteSize = 256;

    public static void Write(string path, IReadOnlyList<(int Size, byte[] Png)> frames)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        using var stream = File.Create(path);
        using var writer = new BinaryWriter(stream, Encoding.UTF8);
        WriteHeader(writer, frames.Count);
        var offset = HeaderSize + (EntrySize * frames.Count);
        foreach (var (size, png) in frames)
        {
            WriteEntry(writer, size, png.Length, offset);
            offset += png.Length;
        }

        foreach (var (_, png) in frames)
            writer.Write(png);
    }

    private static void WriteHeader(BinaryWriter writer, int count)
    {
        writer.Write((short)0);
        writer.Write(IconType);
        writer.Write((short)count);
    }

    private static void WriteEntry(BinaryWriter writer, int size, int length, int offset)
    {
        var sizeByte = size >= MaxByteSize ? (byte)0 : (byte)size;
        writer.Write(sizeByte);
        writer.Write(sizeByte);
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write(Planes);
        writer.Write(BitsPerPixel);
        writer.Write(length);
        writer.Write(offset);
    }
}
