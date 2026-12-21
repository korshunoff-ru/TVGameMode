using System.Drawing;

namespace TvGameMode.App.Views;

public static class IconFile
{
    private const short IconType = 1;
    private const short ImageCount = 1;
    private const short Planes = 1;
    private const short BitsPerPixel = 32;
    private const int HeaderSize = 6;
    private const int EntrySize = 16;

    public static Icon FromPng(byte[] png, int pixelSize)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            WriteHeader(writer);
            WriteEntry(writer, png.Length, pixelSize);
            writer.Write(png);
        }

        stream.Position = 0;
        return new Icon(stream);
    }

    private static void WriteHeader(BinaryWriter writer)
    {
        writer.Write((short)0);
        writer.Write(IconType);
        writer.Write(ImageCount);
    }

    private static void WriteEntry(BinaryWriter writer, int imageLength, int pixelSize)
    {
        writer.Write((byte)pixelSize);
        writer.Write((byte)pixelSize);
        writer.Write((byte)0);
        writer.Write((byte)0);
        writer.Write(Planes);
        writer.Write(BitsPerPixel);
        writer.Write(imageLength);
        writer.Write(HeaderSize + EntrySize);
    }
}
