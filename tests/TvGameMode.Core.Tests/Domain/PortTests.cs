using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class PortTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(5555)]
    [InlineData(65535)]
    public void Port_in_range_is_accepted(int candidate)
    {
        var isCreated = Port.TryCreate(candidate, out var port);

        isCreated.ShouldBeTrue();
        port.Value.ShouldBe(candidate);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("5555", 5555)]
    [InlineData("65535", 65535)]
    public void Port_text_in_range_is_parsed(string candidate, int expected)
    {
        var isParsed = Port.TryParse(candidate, out var port);

        isParsed.ShouldBeTrue();
        port.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("-5")]
    [InlineData("55a5")]
    [InlineData(" 55")]
    public void Malformed_port_text_is_rejected(string? candidate) =>
        Port.TryParse(candidate, out _).ShouldBeFalse();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(65536)]
    public void Port_out_of_range_is_rejected(int candidate) =>
        Port.TryCreate(candidate, out _).ShouldBeFalse();
}
