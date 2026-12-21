using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;
using TvGameMode.Platform.Gamepad.Native;

namespace TvGameMode.Platform.Gamepad;

public static class GamepadServiceCollectionExtensions
{
    public static IServiceCollection AddGamepadPlatform(this IServiceCollection services) =>
        services
            .AddSingleton<SdlDeviceRegistry>()
            .AddSingleton<SdlEventLoop>()
            .AddSingleton<IGamepadService, SdlGamepadService>();
}
