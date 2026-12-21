using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvControllerFactory
{
    ITvController Create(TvConnection connection);
}
