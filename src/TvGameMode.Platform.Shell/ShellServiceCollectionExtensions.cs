using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;
using TvGameMode.Platform.Shell.Autostart;
using TvGameMode.Platform.Shell.Instance;
using TvGameMode.Platform.Shell.Notifications;
using TvGameMode.Platform.Shell.Secrets;

namespace TvGameMode.Platform.Shell;

public static class ShellServiceCollectionExtensions
{
    public static IServiceCollection AddShellPlatform(this IServiceCollection services) =>
        services
            .AddSingleton<ISingleInstance, NamedPipeSingleInstance>()
            .AddSingleton<IAutostartService, RegistryAutostartService>()
            .AddSingleton<ISecretProtector, DpapiSecretProtector>()
            .AddSingleton<INotificationService, ToastNotificationService>();
}
