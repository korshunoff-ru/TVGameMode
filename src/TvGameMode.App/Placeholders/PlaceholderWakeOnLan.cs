using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderWakeOnLan : IWakeOnLan
{
    public Task<StepResult> SendAsync(MacAddress mac, IpAddressV4 tvIp, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);
}
