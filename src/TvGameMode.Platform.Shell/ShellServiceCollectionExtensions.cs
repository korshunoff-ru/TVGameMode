using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TvGameMode.Core.Ports;
using TvGameMode.Platform.Shell.Autostart;
using TvGameMode.Platform.Shell.Instance;
using TvGameMode.Platform.Shell.Notifications;
using TvGameMode.Platform.Shell.Secrets;
using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.Platform.Shell;

public static class ShellServiceCollectionExtensions
{
    public static IServiceCollection AddShellPlatform(this IServiceCollection services)
    {
        services.TryAddSingleton<HttpClient>();
        return services
            .AddSingleton<UpdateHttpClient>()
            .AddSingleton<IReleaseFeed, GitHubReleaseFeed>()
            .AddSingleton<IUpdatePackages, UpdatePackages>()
            .AddSingleton<UpdateStager>()
            .AddSingleton<UpdateInstaller>()
            .AddSingleton<ISingleInstance, NamedPipeSingleInstance>()
            .AddSingleton<IAutostartService, RegistryAutostartService>()
            .AddSingleton<ISecretProtector, DpapiSecretProtector>()
            .AddSingleton<INotificationService, ToastNotificationService>();
    }
}
