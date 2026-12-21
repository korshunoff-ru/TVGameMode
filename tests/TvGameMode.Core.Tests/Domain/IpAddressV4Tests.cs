using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class IpAddressV4Tests
{
    [Theory]
    [InlineData("192.168.1.42", "192.168.1.42")]
    [InlineData("  10.0.0.1 ", "10.0.0.1")]
    [InlineData("0.0.0.0", "0.0.0.0")]
    public void Valid_address_is_accepted(string candidate, string expected)
    {
        var isCreated = IpAddressV4.TryCreate(candidate, out var address);

        isCreated.ShouldBeTrue();
        address.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("256.1.1.1")]
    [InlineData("192.168.1")]
    [InlineData("1")]
    [InlineData("192.168.1.1.1")]
    [InlineData("::1")]
    [InlineData("tv.local")]
    public void Invalid_address_is_rejected(string? candidate) =>
        IpAddressV4.TryCreate(candidate, out _).ShouldBeFalse();
}
