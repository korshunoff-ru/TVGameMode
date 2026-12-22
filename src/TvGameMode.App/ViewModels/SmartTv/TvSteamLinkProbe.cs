using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvSteamLinkProbe(TvControllerResolver resolver, TvCommandRunner runner)
{
    public async Task<bool?> IsInstalledAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        if (settings.SmartTv is not { IsStreaming: true, IsControllable: true })
            return null;

        var steamLink = resolver.Resolve(settings).SteamLink;
        bool? isInstalled = null;
        await runner
            .RunAsync(async token => await ReadOnceAsync(steamLink, value => isInstalled = value, token).ConfigureAwait(false), TimeoutPolicy.TvInputAttempts, cancellationToken)
            .ConfigureAwait(false);
        return isInstalled;
    }

    private static async Task<StepResult> ReadOnceAsync(ITvSteamLink steamLink, Action<bool> accept, CancellationToken cancellationToken)
    {
        var result = await steamLink.IsInstalledAsync(cancellationToken).ConfigureAwait(false);
        if (!result.IsSuccess)
            return StepResult.Failed(result.Failure);

        accept(result.Value);
        return StepResult.Success;
    }
}
