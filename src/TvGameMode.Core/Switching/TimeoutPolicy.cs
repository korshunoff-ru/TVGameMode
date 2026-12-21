using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public static class TimeoutPolicy
{
    public const int TvInputAttempts = 2;
    public const int TvPowerOffAttempts = 1;
    public const int TvWakeUpAttempts = 1;
    public const int AudioLookupAttempts = 3;

    private const int TvCommandSeconds = 3;
    private const int AudioRetrySeconds = 1;
    private const int PipelineReserveSeconds = 20;

    public static TimeSpan TvCommand { get; } = TimeSpan.FromSeconds(TvCommandSeconds);

    public static TimeSpan AudioRetryInterval { get; } = TimeSpan.FromSeconds(AudioRetrySeconds);

    public static TimeSpan PipelineReserve { get; } = TimeSpan.FromSeconds(PipelineReserveSeconds);

    public static TimeSpan GlobalLimit(AppSettings settings, ProfileSettings profile) =>
        settings.SmartTv.BootWait + profile.DisplayDelay + PipelineReserve;
}
