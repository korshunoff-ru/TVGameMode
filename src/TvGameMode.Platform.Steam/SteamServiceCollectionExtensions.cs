using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;

namespace TvGameMode.Platform.Steam;

public static class SteamServiceCollectionExtensions
{
    public static IServiceCollection AddSteamPlatform(this IServiceCollection services) =>
        services.AddSingleton<ISteamService, SteamClientService>()
            .AddSingleton<ISteamStreamProbe, SteamStreamProbe>();
}
