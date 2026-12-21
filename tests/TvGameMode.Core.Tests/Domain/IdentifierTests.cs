using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class IdentifierTests
{
    private const string EndpointText = "{0.0.0.00000000}.{abc}";
    private const string MonitorPathText = @"\\?\DISPLAY#DEL4120";

    [Fact]
    public void Audio_endpoint_id_keeps_its_value()
    {
        var isCreated = AudioEndpointId.TryCreate(EndpointText, out var id);

        isCreated.ShouldBeTrue();
        id.Value.ShouldBe(EndpointText);
    }

    [Fact]
    public void Monitor_id_keeps_its_value()
    {
        var isCreated = MonitorId.TryCreate(MonitorPathText, out var id);

        isCreated.ShouldBeTrue();
        id.Value.ShouldBe(MonitorPathText);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_identifiers_are_rejected(string? candidate)
    {
        AudioEndpointId.TryCreate(candidate, out _).ShouldBeFalse();
        MonitorId.TryCreate(candidate, out _).ShouldBeFalse();
    }
}
