using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.WebOs;

public static class WebOsServiceCollectionExtensions
{
    public static IServiceCollection AddWebOsTv(this IServiceCollection services) =>
        services.AddSingleton<IPlatformControllerFactory, WebOsControllerFactory>();
}
