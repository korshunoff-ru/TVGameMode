using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsControllerFactory(ITvWebSocketConnector connector, TimeProvider time) : IPlatformControllerFactory
{
    public TvPlatform Platform => TvPlatform.Webos;

    public ITvController Create(TvConnection connection)
    {
        var ip = connection.Settings.Ip ?? throw new InvalidOperationException("Smart TV address is not set");
        var target = new WebOsTarget(ip, connection.Credential);
        var executor = new WebOsCommandExecutor(new WebOsSessionOpener(connector));
        return new TvController(
            WebOsProtocol.ControlPort,
            new WebOsInputSwitcher(executor, target),
            new NoInputReader(),
            new WebOsSourceControl(executor, target),
            new WebOsPower(executor, target),
            new NoWakeUp(),
            new WebOsPairing(connector, time));
    }
}
