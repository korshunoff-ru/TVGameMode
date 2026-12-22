using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvController(CallLog? log = null) : ITvController
{
    public Port ControlPort { get; set; } = SettingsFactory.ControlPort(3001);

    public FakeTvInputSwitcher InputSwitcher { get; } = new(log);

    public FakeTvPower PowerControl { get; } = new(log);

    public FakeTvWakeUp WakeUpControl { get; } = new(log);

    public FakeTvPairing PairingControl { get; } = new();

    public ITvInputSwitcher Input => InputSwitcher;

    public FakeTvInputReader InputReader { get; } = new();

    public ITvInputReader ActiveInput => InputReader;

    public FakeTvSourceControl SourceControl { get; } = new(log);

    public ITvSourceControl Source => SourceControl;

    public FakeTvSteamLink SteamLinkApp { get; } = new(log);

    public ITvSteamLink SteamLink => SteamLinkApp;

    public ITvPower Power => PowerControl;

    public ITvWakeUp WakeUp => WakeUpControl;

    public ITvPairing Pairing => PairingControl;
}
