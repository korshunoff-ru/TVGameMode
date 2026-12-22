using TvGameMode.Platform.Display.Edid;

namespace TvGameMode.Platform.Display.Tests.Edid;

public sealed class EdidSizeTests
{
    [Fact]
    public void Diagonal_is_computed_from_the_image_size_in_centimeters()
    {
        var edid = new EdidBuilder().WithImageSize(121, 68).Build();

        EdidSize.DiagonalCentimeters(edid).ShouldBe(139);
    }

    [Fact]
    public void Missing_or_damaged_edid_has_no_size()
    {
        EdidSize.DiagonalCentimeters(null).ShouldBe(0);
        EdidSize.DiagonalCentimeters(new byte[128]).ShouldBe(0);
    }
}
