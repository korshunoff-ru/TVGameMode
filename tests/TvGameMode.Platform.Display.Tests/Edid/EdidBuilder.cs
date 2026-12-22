namespace TvGameMode.Platform.Display.Tests.Edid;

internal sealed class EdidBuilder
{
    private const int BlockSize = 128;
    private const int ChecksumIndex = 127;
    private const int ExtensionCountIndex = 126;
    private const int WidthIndex = 21;
    private const int HeightIndex = 22;
    private const int FirstDescriptorOffset = 54;
    private const int DescriptorSize = 18;
    private const int CtaDataBlocksStart = 4;
    private const byte CtaTag = 0x02;
    private const byte CtaRevision = 0x03;
    private const int VideoDataBlockTag = 2;
    private const int ExtendedDataBlockTag = 7;
    private const int TagShift = 5;

    private static readonly byte[] Header = [0x00, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0x00];

    private readonly byte[][] _baseDescriptors = new byte[4][];
    private readonly List<byte> _ctaDataBlocks = [];
    private readonly List<byte[]> _ctaDescriptors = [];
    private bool _hasCta;
    private byte _width;
    private byte _height;

    public EdidBuilder WithBaseTiming(int slot, TimingSpec timing)
    {
        _baseDescriptors[slot] = Descriptor(timing);
        return this;
    }

    public EdidBuilder WithImageSize(byte width, byte height)
    {
        (_width, _height) = (width, height);
        return this;
    }

    public EdidBuilder WithBaseText(int slot)
    {
        _baseDescriptors[slot] = new byte[DescriptorSize];
        return this;
    }

    public EdidBuilder WithVideoBlock(params byte[] codes)
    {
        _hasCta = true;
        _ctaDataBlocks.Add(BlockHeader(VideoDataBlockTag, codes.Length));
        _ctaDataBlocks.AddRange(codes);
        return this;
    }

    public EdidBuilder WithYCbCr420Block(params byte[] codes)
    {
        _hasCta = true;
        const byte ExtendedTag = 0x0E;
        _ctaDataBlocks.Add(BlockHeader(ExtendedDataBlockTag, codes.Length + 1));
        _ctaDataBlocks.Add(ExtendedTag);
        _ctaDataBlocks.AddRange(codes);
        return this;
    }

    public EdidBuilder WithCtaTiming(TimingSpec timing)
    {
        _hasCta = true;
        _ctaDescriptors.Add(Descriptor(timing));
        return this;
    }

    public byte[] Build(bool corruptBaseChecksum = false, bool corruptCtaChecksum = false)
    {
        var baseBlock = BuildBase(corruptBaseChecksum);
        return _hasCta ? [.. baseBlock, .. BuildCta(corruptCtaChecksum)] : baseBlock;
    }

    private static byte BlockHeader(int tag, int length) => (byte)((tag << TagShift) | length);

    private static byte[] Descriptor(TimingSpec timing)
    {
        var data = new byte[DescriptorSize];
        var clock = timing.PixelClockTenKilohertz;
        data[0] = (byte)(clock & 0xFF);
        data[1] = (byte)(clock >> 8);
        data[2] = (byte)(timing.HorizontalActive & 0xFF);
        data[3] = (byte)(timing.HorizontalBlanking & 0xFF);
        data[4] = (byte)(((timing.HorizontalActive >> 8) << 4) | (timing.HorizontalBlanking >> 8));
        data[5] = (byte)(timing.VerticalActive & 0xFF);
        data[6] = (byte)(timing.VerticalBlanking & 0xFF);
        data[7] = (byte)(((timing.VerticalActive >> 8) << 4) | (timing.VerticalBlanking >> 8));
        data[17] = timing.IsInterlaced ? (byte)0x80 : (byte)0x00;
        return data;
    }

    private byte[] BuildBase(bool corruptChecksum)
    {
        var block = new byte[BlockSize];
        Header.CopyTo(block, 0);
        for (var slot = 0; slot < _baseDescriptors.Length; slot++)
            (_baseDescriptors[slot] ?? new byte[DescriptorSize]).CopyTo(block, FirstDescriptorOffset + (slot * DescriptorSize));

        block[WidthIndex] = _width;
        block[HeightIndex] = _height;
        block[ExtensionCountIndex] = _hasCta ? (byte)1 : (byte)0;
        Seal(block, corruptChecksum);
        return block;
    }

    private byte[] BuildCta(bool corruptChecksum)
    {
        var block = new byte[BlockSize];
        block[0] = CtaTag;
        block[1] = CtaRevision;
        var dataEnd = CtaDataBlocksStart + _ctaDataBlocks.Count;
        block[2] = (byte)dataEnd;
        _ctaDataBlocks.CopyTo(block, CtaDataBlocksStart);
        for (var index = 0; index < _ctaDescriptors.Count; index++)
            _ctaDescriptors[index].CopyTo(block, dataEnd + (index * DescriptorSize));

        Seal(block, corruptChecksum);
        return block;
    }

    private static void Seal(byte[] block, bool corrupt)
    {
        block[ChecksumIndex] = 0;
        var sum = block.Sum(value => value) & 0xFF;
        block[ChecksumIndex] = (byte)((256 - sum) & 0xFF);
        if (corrupt)
            block[ChecksumIndex] ^= 0x5A;
    }
}
