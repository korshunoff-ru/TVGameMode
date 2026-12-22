using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tv;

public sealed record TvController(
    Port ControlPort,
    ITvInputSwitcher Input,
    ITvInputReader ActiveInput,
    ITvSourceControl Source,
    ITvPower Power,
    ITvWakeUp WakeUp,
    ITvPairing Pairing) : ITvController;
