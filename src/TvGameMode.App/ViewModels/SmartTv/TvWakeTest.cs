using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvWakeTest(TvControllerResolver resolver, IWakeOnLan wakeOnLan, ITvReachability reachability)
{
    public async Task<StepResult> RunAsync(AppSettings settings, MacAddress mac, CancellationToken cancellationToken)
    {
        var endpoint = resolver.EndpointFor(settings);
        var sent = await wakeOnLan.SendAsync(mac, endpoint.Ip, cancellationToken).ConfigureAwait(false);
        if (sent.IsFailed)
            return sent;

        var isReachable = await reachability.WaitUntilReachableAsync(endpoint, settings.SmartTv.BootWait, cancellationToken).ConfigureAwait(false);
        return isReachable ? StepResult.Success : StepResult.Failed(new StepFailure(FailureKind.TvUnreachable, endpoint.Ip.Value));
    }
}
