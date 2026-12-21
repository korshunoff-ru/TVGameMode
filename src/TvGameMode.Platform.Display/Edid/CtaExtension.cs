using TvGameMode.Core.Display;

namespace TvGameMode.Platform.Display.Edid;

internal static class CtaExtension
{
    private const byte Tag = 0x02;
    private const int DescriptorsOffsetIndex = 2;
    private const int FirstDataBlockOffset = 4;
    private const int TagShift = 5;
    private const int LengthMask = 0x1F;
    private const int VideoDataBlock = 2;
    private const int ExtendedDataBlock = 7;
    private const byte YCbCr420VideoExtendedTag = 0x0E;

    public static IEnumerable<VideoMode> Read(byte[] block)
    {
        if (block[0] != Tag || !EdidBlocks.HasValidChecksum(block))
            return [];

        var descriptorsOffset = block[DescriptorsOffsetIndex];
        if (descriptorsOffset < FirstDataBlockOffset)
            return [];

        return [.. ReadVideoCodes(block, descriptorsOffset), .. ReadDescriptors(block, descriptorsOffset)];
    }

    private static List<VideoMode> ReadVideoCodes(byte[] block, int end)
    {
        var modes = new List<VideoMode>();
        var offset = FirstDataBlockOffset;
        while (offset < end)
        {
            var length = block[offset] & LengthMask;
            if (offset + 1 + length > end)
                break;

            modes.AddRange(CodesIn(block[offset], block.AsSpan(offset + 1, length)));
            offset += 1 + length;
        }

        return modes;
    }

    private static IEnumerable<VideoMode> CodesIn(byte header, ReadOnlySpan<byte> payload)
    {
        var tag = header >> TagShift;
        var codes = tag switch
        {
            VideoDataBlock => payload.ToArray(),
            ExtendedDataBlock when payload.Length > 0 && payload[0] == YCbCr420VideoExtendedTag => payload[1..].ToArray(),
            _ => [],
        };

        return codes.Select(code => VideoCodes.TryGet(code, out var mode) ? (VideoMode?)mode : null).OfType<VideoMode>();
    }

    private static List<VideoMode> ReadDescriptors(byte[] block, int start)
    {
        var modes = new List<VideoMode>();
        for (var offset = start; offset + EdidBlocks.DescriptorSize <= EdidBlocks.ChecksumIndex; offset += EdidBlocks.DescriptorSize)
        {
            if (DetailedTiming.TryRead(block.AsSpan(offset, EdidBlocks.DescriptorSize), out var mode))
                modes.Add(mode);
        }

        return modes;
    }
}
