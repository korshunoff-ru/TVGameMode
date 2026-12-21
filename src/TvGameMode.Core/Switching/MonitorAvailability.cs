using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public static class MonitorAvailability
{
    public static MonitorSelection? FindMissing(DisplayAssignment assignment, Topology topology, IReadOnlyList<MonitorInfo> connected)
    {
        var required = topology switch
        {
            Topology.Internal => new[] { assignment.Pc },
            Topology.External => [assignment.Tv],
            _ => [assignment.Pc, assignment.Tv],
        };

        return required.OfType<MonitorSelection>().FirstOrDefault(selection => connected.All(monitor => monitor.Id != selection.Id));
    }
}
