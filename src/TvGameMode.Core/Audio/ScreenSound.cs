using TvGameMode.Core.Display;

namespace TvGameMode.Core.Audio;

public static class ScreenSound
{
    public static IReadOnlyList<AudioEndpoint> WithoutForgotten(IReadOnlyList<AudioEndpoint> endpoints, IReadOnlyList<MonitorInfo> monitors)
    {
        var silent = monitors.Where(monitor => !endpoints.Any(endpoint => endpoint.IsPresent && BelongsTo(endpoint, monitor.Name))).ToList();
        return [.. endpoints.Where(endpoint => endpoint.IsPresent || BelongsToAny(endpoint, silent))];
    }

    public static bool BelongsTo(AudioEndpoint endpoint, string screenName) =>
        endpoint.Name.Contains(screenName, StringComparison.OrdinalIgnoreCase);

    private static bool BelongsToAny(AudioEndpoint endpoint, IReadOnlyList<MonitorInfo> monitors) =>
        monitors.Any(monitor => BelongsTo(endpoint, monitor.Name));
}
