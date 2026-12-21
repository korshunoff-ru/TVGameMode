using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class MacAddressTests
{
    [Theory]
    [InlineData("A4:7E:39:1B:C2:08")]
    [InlineData("A4-7E-39-1B-C2-08")]
    [InlineData("a4:7e:39:1b:c2:08")]
    [InlineData(" a4-7e-39-1b-c2-08 ")]
    public void Mac_is_normalized_to_uppercase_with_colons(string candidate)
    {
        var isCreated = MacAddress.TryCreate(candidate, out var address);

        isCreated.ShouldBeTrue();
        address.Value.ShouldBe("A4:7E:39:1B:C2:08");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A4:7E:39:1B:C2")]
    [InlineData("A4:7E:39:1B:C2:08:FF")]
    [InlineData("A4:7E:39-1B:C2-08")]
    [InlineData("A47E391BC208")]
    [InlineData("G4:7E:39:1B:C2:08")]
    public void Invalid_mac_is_rejected(string? candidate) =>
        MacAddress.TryCreate(candidate, out _).ShouldBeFalse();
}
