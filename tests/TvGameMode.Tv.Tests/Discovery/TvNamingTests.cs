using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Network.Discovery.Ssdp;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Discovery;

public sealed class TvNamingTests
{
    [Theory]
    [InlineData("Living Room TV", "Xiaomi", "MiTV-MZTU1", "Living Room TV")]
    [InlineData("TV", "Xiaomi", "MiTV-MZTU1", "Xiaomi MiTV-MZTU1")]
    [InlineData("Android TV", "Sony", "Sony XR-55", "Sony XR-55")]
    [InlineData(null, null, "MiTV-MZTU1", "MiTV-MZTU1")]
    [InlineData("TV", "Xiaomi", null, "TV")]
    public void Model_replaces_a_name_that_says_nothing(string? name, string? manufacturer, string? model, string expected) =>
        TvNaming.Choose(name, manufacturer, model).ShouldBe(expected);

    [Fact]
    public void Description_with_a_generic_name_gives_the_model() =>
        UpnpDescriptionParser
            .TvName("<root><device><friendlyName>TV</friendlyName><manufacturer>Xiaomi</manufacturer><modelName>MiTV-MZTU1</modelName></device></root>")
            .ShouldBe("Xiaomi MiTV-MZTU1");

    [Fact]
    public void Answers_from_one_address_keep_the_most_telling_name()
    {
        DiscoveredTv[] found = [new(null, Ips.Tv, null, true), new("TV", Ips.Tv, null, true), new("Xiaomi MiTV-MZTU1", Ips.Tv, null, true)];

        DiscoveredTvMerger.Merge(found).ShouldHaveSingleItem().Name.ShouldBe("Xiaomi MiTV-MZTU1");
    }
}
