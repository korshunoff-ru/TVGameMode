namespace TvGameMode.Platform.Display.Monitors;

internal static class EdidCodes
{
    private const int LetterMask = 0x1F;
    private const int LetterOffset = 'A' - 1;
    private const int FirstLetterShift = 10;
    private const int SecondLetterShift = 5;
    private const int ByteBits = 8;

    public static string? Create(ushort manufacturerId, ushort productCode)
    {
        if (manufacturerId == 0)
            return null;

        var swapped = (ushort)((manufacturerId >> ByteBits) | (manufacturerId << ByteBits));
        char[] letters = [Letter(swapped >> FirstLetterShift), Letter(swapped >> SecondLetterShift), Letter(swapped)];
        return $"{new string(letters)}{productCode:X4}";
    }

    private static char Letter(int bits) => (char)((bits & LetterMask) + LetterOffset);
}
