namespace TvGameMode.Platform.Display.Tests.Edid;

internal sealed record TimingSpec(
    int HorizontalActive,
    int HorizontalBlanking,
    int VerticalActive,
    int VerticalBlanking,
    int Hertz,
    bool IsInterlaced = false)
{
    private const int TenKilohertz = 10_000;

    public int PixelClockTenKilohertz =>
        (int)Math.Round((double)(HorizontalActive + HorizontalBlanking) * (VerticalActive + VerticalBlanking) * Hertz / TenKilohertz);

    public static TimingSpec FullHd60 { get; } = new(1920, 280, 1080, 45, 60);

    public static TimingSpec QuadHd144 { get; } = new(2560, 160, 1440, 41, 144);

    public static TimingSpec Uhd60 { get; } = new(3840, 560, 2160, 90, 60);
}
