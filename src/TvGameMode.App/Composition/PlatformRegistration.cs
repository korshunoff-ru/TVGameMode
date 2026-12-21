using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Infrastructure;
using TvGameMode.Platform.Audio;
using TvGameMode.Platform.Display;
using TvGameMode.Platform.Gamepad;
using TvGameMode.Platform.Shell;
using TvGameMode.Platform.Steam;
using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.Network;
using TvGameMode.Tv.Tizen;
using TvGameMode.Tv.WebOs;

namespace TvGameMode.App.Composition;

public static class PlatformRegistration
{
    public static IServiceCollection AddPlatformAdapters(this IServiceCollection services, AppDirectories directories) =>
        services
            .AddWindowsAdapters()
            .AddTvAdapters(directories);

    private static IServiceCollection AddWindowsAdapters(this IServiceCollection services) =>
        services
            .AddDisplayPlatform()
            .AddAudioPlatform()
            .AddGamepadPlatform()
            .AddSteamPlatform()
            .AddShellPlatform();

    private static IServiceCollection AddTvAdapters(this IServiceCollection services, AppDirectories directories) =>
        services
            .AddNetworkTv()
            .AddWebOsTv()
            .AddTizenTv()
            .AddAndroidTv(directories.Data);
}
