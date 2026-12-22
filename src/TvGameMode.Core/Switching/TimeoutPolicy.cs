using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public static class TimeoutPolicy
{
    public const int TvInputAttempts = 2;
    public const int TvPowerOffAttempts = 1;
    public const int TvWakeUpAttempts = 1;
    public const int TvSourceRestoreAttempts = 2;
    public const int SteamLinkAttempts = 2;
    public const int AudioLookupAttempts = 3;

    private const int TvCommandSeconds = 3;
    private const int AudioRetrySeconds = 1;
    private const int PipelineReserveSeconds = 20;
    private const int BigPictureWaitSeconds = 30;
    private const int SteamLinkStartSeconds = 5;
    private const int MonitorOffSeconds = 5;
    private const int BigPicturePollMilliseconds = 500;

    public static TimeSpan TvCommand { get; } = TimeSpan.FromSeconds(TvCommandSeconds);

    public static TimeSpan AudioRetryInterval { get; } = TimeSpan.FromSeconds(AudioRetrySeconds);

    public static TimeSpan PipelineReserve { get; } = TimeSpan.FromSeconds(PipelineReserveSeconds);

    public static TimeSpan BigPictureWait { get; } = TimeSpan.FromSeconds(BigPictureWaitSeconds);

    public static TimeSpan BigPicturePollInterval { get; } = TimeSpan.FromMilliseconds(BigPicturePollMilliseconds);

    public static TimeSpan MonitorOffDelay { get; } = TimeSpan.FromSeconds(MonitorOffSeconds);

    public static TimeSpan SteamLinkStartDelay { get; } = TimeSpan.FromSeconds(SteamLinkStartSeconds);

    public static TimeSpan GlobalLimit(AppSettings settings, ProfileSettings profile) =>
        settings.SmartTv.BootWait + profile.DisplayDelay + BigPictureWait + PipelineReserve;
}
