using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Common;

public static class TopologyLabels
{
    public static string Of(Topology topology) =>
        topology switch
        {
            Topology.Internal => Strings.TopologyInternal,
            Topology.External => Strings.TopologyExternal,
            Topology.Extend => Strings.TopologyExtend,
            _ => Strings.TopologyClone,
        };
}
