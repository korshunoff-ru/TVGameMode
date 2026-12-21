using Microsoft.Extensions.Hosting;
using TvGameMode.Core.Coordination;

namespace TvGameMode.App.Hosting;

public sealed class ComboTriggerService(ComboSwitchTrigger trigger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public Task StopAsync(CancellationToken cancellationToken)
    {
        trigger.Dispose();
        return Task.CompletedTask;
    }
}
