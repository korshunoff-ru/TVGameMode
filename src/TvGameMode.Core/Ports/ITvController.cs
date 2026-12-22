using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Ports;

public interface ITvController
{
    Port ControlPort { get; }

    ITvInputSwitcher Input { get; }

    ITvInputReader ActiveInput { get; }

    ITvPower Power { get; }

    ITvWakeUp WakeUp { get; }

    ITvPairing Pairing { get; }
}
