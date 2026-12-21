using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tv;

public sealed class TvControllerFactory(IEnumerable<IPlatformControllerFactory> platformFactories) : ITvControllerFactory
{
    private readonly Dictionary<TvPlatform, IPlatformControllerFactory> _factories =
        platformFactories.ToDictionary(factory => factory.Platform);

    public ITvController Create(TvConnection connection) =>
        _factories.TryGetValue(connection.Settings.Platform, out var factory)
            ? factory.Create(connection)
            : throw new InvalidOperationException($"No TV controller registered for platform {connection.Settings.Platform}");
}
