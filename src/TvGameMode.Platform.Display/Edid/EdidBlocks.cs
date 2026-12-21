namespace TvGameMode.Platform.Display.Edid;

internal static class EdidBlocks
{
    public const int Size = 128;
    public const int ChecksumIndex = Size - 1;
    public const int DescriptorSize = 18;

    private const int ExtensionCountIndex = 126;
    private const int ChecksumModulo = 256;

    private static ReadOnlySpan<byte> Header => [0x00, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0x00];

    public static bool IsValidBase(ReadOnlySpan<byte> block) =>
        block.Length == Size && block[..Header.Length].SequenceEqual(Header) && HasValidChecksum(block);

    public static bool HasValidChecksum(ReadOnlySpan<byte> block)
    {
        var sum = 0;
        foreach (var value in block)
            sum += value;

        return block.Length == Size && sum % ChecksumModulo == 0;
    }

    public static int ExtensionCount(ReadOnlySpan<byte> baseBlock) => baseBlock[ExtensionCountIndex];
}
