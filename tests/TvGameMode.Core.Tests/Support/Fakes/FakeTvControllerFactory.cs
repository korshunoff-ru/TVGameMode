using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvControllerFactory(FakeTvController controller) : ITvControllerFactory
{
    public List<TvConnection> Connections { get; } = [];

    public ITvController Create(TvConnection connection)
    {
        Connections.Add(connection);
        return controller;
    }
}
