using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Services;

public sealed class UpdateRestart(IUpdateHandover handover, IAppLifecycle lifecycle)
{
    public async Task<bool> TryRestartAsync(CancellationToken cancellationToken)
    {
        if (!await handover.TryHandOverAsync([]))
            return false;

        await lifecycle.ExitAsync(cancellationToken);
        return true;
    }
}
