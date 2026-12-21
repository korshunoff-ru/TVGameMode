using Microsoft.Extensions.Hosting;
using TvGameMode.App.Services;

namespace TvGameMode.App.Hosting;

public sealed class DeviceCatalogLoadingService(DeviceCatalog catalog) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => catalog.RefreshQuietlyAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
