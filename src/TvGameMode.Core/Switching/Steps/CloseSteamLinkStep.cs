using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class CloseSteamLinkStep(TvControllerResolver resolver, TvCommandRunner runner) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.CloseSteamLink;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv is { IsStreaming: true, IsControllable: true };

    public Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var steamLink = resolver.Resolve(context.Settings).SteamLink;
        return runner.RunAsync(steamLink.CloseAsync, TimeoutPolicy.SteamLinkAttempts, cancellationToken);
    }
}
