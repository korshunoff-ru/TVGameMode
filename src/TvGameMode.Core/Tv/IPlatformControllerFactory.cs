using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tv;

public interface IPlatformControllerFactory
{
    TvPlatform Platform { get; }

    ITvController Create(TvConnection connection);
}
