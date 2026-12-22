using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvInputProbe(TvControllerResolver resolver, TvCommandRunner runner)
{
    public async Task<TvInputSnapshot> ReadAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        if (!settings.SmartTv.IsControllable)
            return TvInputSnapshot.Unknown;

        var reader = resolver.Resolve(settings).ActiveInput;
        var snapshot = TvInputSnapshot.Unknown;
        await runner
            .RunAsync(async token => await ReadOnceAsync(reader, value => snapshot = value, token).ConfigureAwait(false), TimeoutPolicy.TvInputAttempts, cancellationToken)
            .ConfigureAwait(false);
        return snapshot;
    }

    private static async Task<StepResult> ReadOnceAsync(ITvInputReader reader, Action<TvInputSnapshot> accept, CancellationToken cancellationToken)
    {
        var result = await reader.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (!result.IsSuccess)
            return StepResult.Failed(result.Failure);

        accept(result.Value ?? TvInputSnapshot.Unknown);
        return StepResult.Success;
    }
}
