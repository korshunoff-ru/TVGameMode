using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IWakeOnLan
{
    Task<StepResult> SendAsync(MacAddress mac, IpAddressV4 tvIp, CancellationToken cancellationToken);
}
