namespace TvGameMode.Core.Domain;

public readonly record struct DisplayResolution
{
    private const char DimensionSeparator = 'x';

    private DisplayResolution(int width, int height) => (Width, Height) = (width, height);

    public int Width { get; }

    public int Height { get; }

    public static bool TryCreate(int width, int height, out DisplayResolution resolution)
    {
        resolution = default;
        if (width <= 0 || height <= 0)
            return false;

        resolution = new DisplayResolution(width, height);
        return true;
    }

    public static bool TryParse(string? candidate, out DisplayResolution resolution)
    {
        resolution = default;
        var parts = candidate?.Split(DimensionSeparator);
        return parts is [var width, var height]
            && int.TryParse(width, out var parsedWidth)
            && int.TryParse(height, out var parsedHeight)
            && TryCreate(parsedWidth, parsedHeight, out resolution);
    }

    public override string ToString() => $"{Width}{DimensionSeparator}{Height}";
}
