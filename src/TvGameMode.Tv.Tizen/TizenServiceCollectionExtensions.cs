using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Tizen;

public static class TizenServiceCollectionExtensions
{
    public static IServiceCollection AddTizenTv(this IServiceCollection services) =>
        services
            .AddSingleton(TizenModelRules.Default)
            .AddSingleton<ITizenInputCapability, DeviceInfoInputCapability>()
            .AddSingleton<IPlatformControllerFactory, TizenControllerFactory>();
}
