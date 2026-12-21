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
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(65536)]
    public void Port_out_of_range_is_rejected(int candidate) =>
        Port.TryCreate(candidate, out _).ShouldBeFalse();
}
