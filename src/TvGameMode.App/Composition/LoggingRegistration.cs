using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Logging;

namespace TvGameMode.App.Composition;

public static class LoggingRegistration
{
    public const string LogFileName = "tv_game_mode.log";

    private const long BytesPerMegabyte = 1024 * 1024;
    private const long MaxFileSizeMegabytes = 5;
    private const long MaxFileSizeBytes = MaxFileSizeMegabytes * BytesPerMegabyte;
    private const int RetainedFileCount = 7;

    public static IHostApplicationBuilder AddAppLogging(this IHostApplicationBuilder builder, AppDirectories directories, LogBuffer buffer)
    {
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton(buffer);
        builder.Services.AddSerilog(configuration => configuration
            .MinimumLevel.Information()
            .Destructure.With<SecretDestructuringPolicy>()
            .WriteTo.Sink(buffer)
            .WriteTo.File(
                new LogLineFormatter(),
                Path.Combine(directories.Logs, LogFileName),
                fileSizeLimitBytes: MaxFileSizeBytes,
                rollOnFileSizeLimit: true,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: RetainedFileCount,
                shared: true));
        return builder;
    }
}
