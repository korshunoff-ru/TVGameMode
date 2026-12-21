using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public static class AdbServiceCollectionExtensions
{
    public static IServiceCollection AddAndroidTv(this IServiceCollection services, string dataDirectory) =>
        services
            .AddSingleton(new AdbPaths(dataDirectory))
            .AddSingleton<IProcessRunner, SystemProcessRunner>()
            .AddSingleton<AdbCommandFactory>()
            .AddSingleton<AdbCommandRunner>()
            .AddSingleton<AdbConnection>()
            .AddSingleton<IPlatformControllerFactory, AdbControllerFactory>();
}
