using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;
using TvGameMode.Sandbox.Cli;
using TvGameMode.Sandbox.Commands;

namespace TvGameMode.Sandbox;

public static class SandboxServices
{
    public static IServiceCollection AddSandbox(this IServiceCollection services) =>
        services
            .AddSingleton(TimeProvider.System)
            .AddSingleton(Console.Out)
            .AddSingleton<ICultureSource, SystemCultureSource>()
            .AddSingleton<SandboxConsole>()
            .AddSingleton<SandboxApp>()
            .AddKeyedTransient<ICommandGroup, DisplayCommands>("display")
            .AddKeyedTransient<ICommandGroup, AudioCommands>("audio")
            .AddKeyedTransient<ICommandGroup, GamepadCommands>("gamepad")
            .AddKeyedTransient<ICommandGroup, SteamCommands>("steam")
            .AddKeyedTransient<ICommandGroup, TvCommands>("tv")
            .AddKeyedTransient<ICommandGroup, ShellCommands>("shell")
            .AddKeyedTransient<ICommandGroup, SecretCommands>("secret")
            .AddKeyedTransient<ICommandGroup, InstanceCommands>("instance");
}
