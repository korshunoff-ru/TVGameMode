using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Ports;

public interface ITvController
{
    Port ControlPort { get; }

    ITvInputSwitcher Input { get; }

    ITvInputReader ActiveInput { get; }

    ITvSourceControl Source { get; }

    ITvSteamLink SteamLink { get; }

    ITvPower Power { get; }

    ITvWakeUp WakeUp { get; }

    ITvPairing Pairing { get; }
}
