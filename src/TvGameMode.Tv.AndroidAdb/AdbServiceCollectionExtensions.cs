using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.AndroidAdb.PlatformTools;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public static class AdbServiceCollectionExtensions
{
    public static IServiceCollection AddAndroidTv(this IServiceCollection services, string dataDirectory)
    {
        services.TryAddSingleton<HttpClient>();
        return services
            .AddSingleton(new AdbPaths(dataDirectory))
            .AddSingleton<IProcessRunner, SystemProcessRunner>()
            .AddSingleton<AdbCommandFactory>()
            .AddSingleton<AdbCommandRunner>()
            .AddSingleton<AdbConnection>()
            .AddSingleton<IPackageDownloader, HttpPackageDownloader>()
            .AddSingleton<PlatformToolsInstaller>()
            .AddSingleton<IAdbToolchain, AdbToolchain>()
            .AddSingleton<IPlatformControllerFactory, AdbControllerFactory>();
    }
}
