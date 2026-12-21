using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeWakeOnLan(CallLog? log = null) : IWakeOnLan
{
    public StepResult Result { get; set; } = StepResult.Success;

    public List<MacAddress> Sent { get; } = [];

    public Task<StepResult> SendAsync(MacAddress mac, IpAddressV4 tvIp, CancellationToken cancellationToken)
    {
        log?.Record("tv.wol");
        Sent.Add(mac);
        return Task.FromResult(Result);
    }
}
