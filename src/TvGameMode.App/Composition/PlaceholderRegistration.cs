using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Placeholders;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Composition;

public static class PlaceholderRegistration
{
    public static IServiceCollection AddPlaceholderAdapters(this IServiceCollection services) =>
        services
            .AddSingleton<IDisplayService, PlaceholderDisplayService>()
            .AddSingleton<IAudioService, PlaceholderAudioService>()
            .AddSingleton<IGamepadService, PlaceholderGamepadService>()
            .AddSingleton<ISteamService, PlaceholderSteamService>()
            .AddSingleton<ITvReachability, PlaceholderTvReachability>()
            .AddSingleton<ITvDiscovery, PlaceholderTvDiscovery>()
            .AddSingleton<IWakeOnLan, PlaceholderWakeOnLan>()
            .AddSingleton<ITvControllerFactory, PlaceholderTvControllerFactory>()
            .AddSingleton<INotificationService, PlaceholderNotificationService>()
            .AddSingleton<IAutostartService, PlaceholderAutostartService>()
            .AddSingleton<ISecretProtector, PlaceholderSecretProtector>();
}
