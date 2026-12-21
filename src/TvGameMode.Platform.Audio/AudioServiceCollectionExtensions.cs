using Microsoft.Extensions.DependencyInjection;
using TvGameMode.Core.Ports;

namespace TvGameMode.Platform.Audio;

public static class AudioServiceCollectionExtensions
{
    public static IServiceCollection AddAudioPlatform(this IServiceCollection services) =>
        services.AddSingleton<IAudioService, WasapiAudioService>();
}
