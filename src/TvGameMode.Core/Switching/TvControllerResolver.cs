using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Switching;

public sealed class TvControllerResolver(ITvControllerFactory factory)
{
    public ITvController Resolve(AppSettings settings)
    {
        var tv = settings.SmartTv;
        var ip = tv.Ip ?? throw new InvalidOperationException("Smart TV address is not set");
        settings.Pairings.TryGetValue(new PairingKey(tv.Platform, ip), out var credential);
        return factory.Create(new TvConnection(tv, credential));
    }

    public TvEndpoint EndpointFor(AppSettings settings)
    {
        var controller = Resolve(settings);
        var ip = settings.SmartTv.Ip ?? throw new InvalidOperationException("Smart TV address is not set");
        return new TvEndpoint(ip, controller.ControlPort);
    }
}
