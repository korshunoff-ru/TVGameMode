using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Hosting;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Config;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Input;
using TvGameMode.Core.Modes;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Switching.Steps;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Composition;

public static class CoreRegistration
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services, AppDirectories directories) =>
        services
            .AddSingleton(TimeProvider.System)
            .AddSingleton(new ConfigPaths(directories.Data))
            .AddSettingsStorage()
            .AddSwitching()
            .AddInput()
            .AddValidation();

    private static IServiceCollection AddSettingsStorage(this IServiceCollection services) =>
        services
            .AddSingleton<ConfigFiles>()
            .AddSingleton<ConfigMigrator>()
            .AddSingleton<ConfigCodec>()
            .AddSingleton<ConfigStore>()
            .AddSingleton<PersistentSettingsStore>()
            .AddSingleton<IObservableSettingsStore>(provider => provider.GetRequiredService<PersistentSettingsStore>())
            .AddSingleton<ISettingsStore>(provider => provider.GetRequiredService<PersistentSettingsStore>())
            .AddSingleton<ISettingsAccessor>(provider => provider.GetRequiredService<PersistentSettingsStore>())
            .AddSingleton<ISettingsChangeSource>(provider => provider.GetRequiredService<PersistentSettingsStore>());

    private static IServiceCollection AddSwitching(this IServiceCollection services) =>
        services
            .AddSingleton<TvControllerResolver>()
            .AddSingleton<TvCommandRunner>()
            .AddSwitchSteps()
            .AddSingleton<SwitchPlanFactory>()
            .AddSingleton<StepGuard>()
            .AddSingleton<SwitchPipeline>()
            .AddSingleton<NotificationPublisher>()
            .AddSingleton<ModeCoordinator>()
            .AddSingleton<ModeWatcher>();

    private static IServiceCollection AddSwitchSteps(this IServiceCollection services) =>
        services
            .AddSingleton<ISwitchStep, EnsureTvAwakeStep>()
            .AddSingleton<TvRelocation>()
            .AddSingleton<ISwitchStep, RelocateTvStep>()
            .AddSingleton<ISwitchStep, WakeTvStep>()
            .AddSingleton<ISwitchStep, CaptureTvSourceStep>()
            .AddSingleton<TvInputCommand>()
            .AddSingleton<ISwitchStep, ConnectTvDisplayStep>()
            .AddSingleton<ISwitchStep, SwitchTvInputStep>()
            .AddSingleton<ISwitchStep, RestoreTvSourceStep>()
            .AddSingleton<ISwitchStep, CloseBigPictureStep>()
            .AddSingleton<ISwitchStep, ApplyDisplaysStep>()
            .AddSingleton<ISwitchStep, DisplayDelayStep>()
            .AddSingleton<ISwitchStep, SwitchAudioStep>()
            .AddSingleton<ISwitchStep, SetVolumeStep>()
            .AddSingleton<ISwitchStep, StartSteamStep>()
            .AddSingleton<SteamLinkConnector>()
            .AddSingleton<StreamEndWatcher>()
            .AddHostedService<StreamEndService>()
            .AddSingleton<ISwitchStep, OpenSteamLinkStep>()
            .AddSingleton<ISwitchStep, CloseSteamLinkStep>()
            .AddSingleton<ISwitchStep, StopStreamingStep>()
            .AddSingleton<ISwitchStep, TurnOffMonitorStep>()
            .AddSingleton<ISwitchStep, WakeMonitorStep>()
            .AddSingleton<ISwitchStep, TurnOffTvStep>();

    private static IServiceCollection AddInput(this IServiceCollection services) =>
        services
            .AddSingleton<ComboDetector>()
            .AddSingleton<ComboRecorder>()
            .AddSingleton<ComboRecordingController>()
            .AddSingleton<SetupWarningThrottle>()
            .AddSingleton<ComboSwitchTrigger>();

    private static IServiceCollection AddValidation(this IServiceCollection services) =>
        services
            .AddSingleton<ISettingsRule, DisplayConflictRule>()
            .AddSingleton<ISettingsRule, SmartTvAddressRule>()
            .AddSingleton<ISettingsRule, AdbPairingRule>()
            .AddSingleton<ISettingsRule, AdbPathRule>()
            .AddSingleton<ISettingsRule, SteamPathRule>()
            .AddSingleton<SettingsValidator>();
}
