using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderTvControllerFactory : ITvControllerFactory
{
    public ITvController Create(TvConnection connection) => new PlaceholderTvController();
}
