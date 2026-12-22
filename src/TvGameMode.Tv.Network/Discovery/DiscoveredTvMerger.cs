using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Discovery;

public static class DiscoveredTvMerger
{
    public static IReadOnlyList<DiscoveredTv> Merge(IEnumerable<DiscoveredTv> found) =>
        [.. found.GroupBy(tv => tv.Ip.Value).Select(MergeSameAddress)];

    private static DiscoveredTv MergeSameAddress(IGrouping<string, DiscoveredTv> sameAddress) =>
        sameAddress.First() with
        {
            Name = sameAddress.Select(tv => tv.Name).OrderBy(TvNaming.IsGeneric).ThenBy(name => name is null).First(),
            Uuid = sameAddress.Select(tv => tv.Uuid).FirstOrDefault(uuid => uuid is not null),
        };
}
