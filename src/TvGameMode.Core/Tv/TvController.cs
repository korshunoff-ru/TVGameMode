using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tv;

public sealed record TvController(Port ControlPort, ITvInputSwitcher Input, ITvPower Power, ITvPairing Pairing) : ITvController;
