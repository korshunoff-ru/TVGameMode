using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Hosting;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.Core.Updates;
using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.App.Composition;

public static class UpdateRegistration
{
    public static IServiceCollection AddUpdates(this IServiceCollection services, AppDirectories directories) =>
        services
            .AddSingleton(new UpdatePaths(directories.Updates))
            .AddSingleton(provider => InstalledAppFactory.Create(provider.GetRequiredService<AppInfo>()))
            .AddSingleton<UpdateService>()
            .AddSingleton<UpdateStartup>()
            .AddSingleton<IUpdateHandover>(provider => provider.GetRequiredService<UpdateStartup>())
            .AddSingleton<UpdateRestart>()
            .AddHostedService<AutoUpdateService>();
}
