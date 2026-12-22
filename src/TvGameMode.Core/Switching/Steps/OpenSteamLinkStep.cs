using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class OpenSteamLinkStep(TvControllerResolver resolver, TvCommandRunner runner, SteamLinkConnector connector, TimeProvider time) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.OpenSteamLink;

    public bool IsCritical => true;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsStreaming;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (!context.State.IsTvReachable)
            return StepResult.Failed(new StepFailure(FailureKind.TvUnreachable, context.Settings.SmartTv.Name));

        var steamLink = resolver.Resolve(context.Settings).SteamLink;
        var baseline = await connector.ReadBaselineAsync(cancellationToken).ConfigureAwait(false);
        var opened = await runner.RunAsync(steamLink.OpenAsync, TimeoutPolicy.SteamLinkAttempts, cancellationToken).ConfigureAwait(false);
        if (opened.IsFailed)
            return opened;

        await Task.Delay(TimeoutPolicy.SteamLinkStartDelay, time, cancellationToken).ConfigureAwait(false);
        var connected = await connector.ConnectAsync(steamLink, baseline, cancellationToken).ConfigureAwait(false);
        context.State.IsStreamMissing = connected.Failure is not null;
        return connected.Failure is { } failure ? StepResult.Warning(failure) : StepResult.Success;
    }
}
