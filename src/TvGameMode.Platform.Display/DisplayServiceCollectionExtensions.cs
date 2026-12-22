using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;

namespace TvGameMode.Platform.Display;

public static class DisplayServiceCollectionExtensions
{
    public static IServiceCollection AddDisplayPlatform(this IServiceCollection services) =>
        services
            .AddSingleton<DisplayApplier>()
            .AddSingleton<IDisplayService, CcdDisplayService>()
            .AddSingleton<IMonitorPower, WindowsMonitorPower>();
}
