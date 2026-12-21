using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TvGameMode.Platform.Audio;
using TvGameMode.Platform.Display;
using TvGameMode.Platform.Gamepad;
using TvGameMode.Platform.Shell;
using TvGameMode.Platform.Steam;
using TvGameMode.Sandbox;
using TvGameMode.Tv.Network;

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

var builder = Host.CreateApplicationBuilder();
builder.Services.AddSandbox();
builder.Services.AddDisplayPlatform();
builder.Services.AddAudioPlatform();
builder.Services.AddGamepadPlatform();
builder.Services.AddSteamPlatform();
builder.Services.AddShellPlatform();
builder.Services.AddNetworkTv();

using var host = builder.Build();
return await host.Services.GetRequiredService<SandboxApp>().RunAsync(args, cancellation.Token);
