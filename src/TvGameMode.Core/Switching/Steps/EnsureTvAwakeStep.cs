using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Switching.Steps;

public sealed class EnsureTvAwakeStep(ITvReachability reachability, IWakeOnLan wakeOnLan, TvControllerResolver resolver) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.EnsureTvAwake;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsControllable;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var tv = context.Settings.SmartTv;
        var endpoint = resolver.EndpointFor(context.Settings);
        var isAwake = await IsAwakeAsync(tv, endpoint, cancellationToken).ConfigureAwait(false);
        context.State.IsTvReachable = isAwake;
        return isAwake ? StepResult.Success : StepResult.Warning(new StepFailure(FailureKind.TvUnreachable, tv.Name));
    }

    private async Task<bool> IsAwakeAsync(SmartTvSettings tv, TvEndpoint endpoint, CancellationToken cancellationToken)
    {
        if (await reachability.IsReachableAsync(endpoint, cancellationToken).ConfigureAwait(false))
            return true;

        if (!tv.WakeOnLan || tv.Mac is not { } mac)
            return false;

        await wakeOnLan.SendAsync(mac, endpoint.Ip, cancellationToken).ConfigureAwait(false);
        return await reachability.WaitUntilReachableAsync(endpoint, tv.BootWait, cancellationToken).ConfigureAwait(false);
    }
}
