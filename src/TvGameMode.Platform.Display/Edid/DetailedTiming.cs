using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;

namespace TvGameMode.Platform.Display.Edid;

internal static class DetailedTiming
{
    private const int HighNibbleShift = 4;
    private const int HighBitsShift = 8;
    private const int LowNibbleMask = 0x0F;
    private const int HighNibbleMask = 0xF0;
    private const int InterlacedFlag = 0x80;
    private const int FlagsIndex = 17;
    private const double TenKilohertz = 10_000;

    public static bool TryRead(ReadOnlySpan<byte> descriptor, out VideoMode mode)
    {
        mode = default;
        var pixelClock = descriptor[0] | (descriptor[1] << HighBitsShift);
        if (pixelClock == 0 || (descriptor[FlagsIndex] & InterlacedFlag) != 0)
            return false;

        var horizontalActive = descriptor[2] | ((descriptor[4] & HighNibbleMask) << HighNibbleShift);
        var horizontalBlanking = descriptor[3] | ((descriptor[4] & LowNibbleMask) << HighBitsShift);
        var verticalActive = descriptor[5] | ((descriptor[7] & HighNibbleMask) << HighNibbleShift);
        var verticalBlanking = descriptor[6] | ((descriptor[7] & LowNibbleMask) << HighBitsShift);
        var total = (double)(horizontalActive + horizontalBlanking) * (verticalActive + verticalBlanking);
        if (total <= 0 || !DisplayResolution.TryCreate(horizontalActive, verticalActive, out var resolution))
            return false;

        mode = new VideoMode(resolution, (int)Math.Round(pixelClock * TenKilohertz / total));
        return true;
    }
}
