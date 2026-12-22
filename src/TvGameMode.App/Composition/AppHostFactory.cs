using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Hosting;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Logging;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Composition;

public static class AppHostFactory
{
    public static IHost Create(string[] arguments)
    {
        var builder = Host.CreateApplicationBuilder(arguments);
        var directories = AppDirectories.From(builder.Configuration);
        builder.Services.AddSingleton(directories);
        builder.AddAppLogging(directories, new LogBuffer());
        builder.Services
            .AddCoreServices(directories)
            .AddPlatformAdapters(directories)
            .AddSingleton<IFileProbe, PhysicalFileProbe>()
            .AddSingleton<WindowVisibilityState>()
            .AddSingleton<IWindowVisibility>(provider => provider.GetRequiredService<WindowVisibilityState>())
            .AddSingleton<GlobalExceptionHandler>()
            .AddUi()
            .AddUpdates(directories)
            .AddHostedService<ConfigLoadingService>()
            .AddHostedService<DeviceCatalogLoadingService>()
            .AddHostedService<ModeSynchronizationService>()
            .AddHostedService<ComboTriggerService>()
            .AddHostedService<NotificationToastBridge>();
        return builder.Build();
    }
}
