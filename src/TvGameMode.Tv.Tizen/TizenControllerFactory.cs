using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenControllerFactory(ITvWebSocketConnector connector, ITizenInputCapability capability, TimeProvider time)
    : IPlatformControllerFactory
{
    public TvPlatform Platform => TvPlatform.Tizen;

    public ITvController Create(TvConnection connection)
    {
        var ip = connection.Settings.Ip ?? throw new InvalidOperationException("Smart TV address is not set");
        var target = new TizenTarget(ip, connection.Credential);
        var keys = new TizenKeySender(new TizenChannelOpener(connector));
        return new TvController(
            TizenProtocol.ControlPort,
            new TizenInputSwitcher(keys, capability, target),
            new NoInputReader(),
            new NoSourceControl(),
            new TizenPower(keys, target),
            new NoWakeUp(),
            new TizenPairing(connector, time));
    }
}
