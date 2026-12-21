using System.Windows;
using Microsoft.Extensions.Hosting;

namespace TvGameMode.App.Infrastructure;

public sealed class ApplicationLifecycle(IHost host) : IAppLifecycle
{
    public async Task ExitAsync(CancellationToken cancellationToken)
    {
        await host.StopAsync(cancellationToken);
        Application.Current.Shutdown();
    }
}
