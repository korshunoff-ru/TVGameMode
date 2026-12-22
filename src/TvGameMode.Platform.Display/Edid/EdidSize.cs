namespace TvGameMode.Platform.Display.Edid;

internal static class EdidSize
{
    private const int WidthIndex = 21;
    private const int HeightIndex = 22;

    public static int DiagonalCentimeters(byte[]? edid)
    {
        if (edid is null || edid.Length < EdidBlocks.Size || !EdidBlocks.IsValidBase(edid.AsSpan(0, EdidBlocks.Size)))
            return 0;

        return (int)Math.Round(double.Hypot(edid[WidthIndex], edid[HeightIndex]));
    }
}
