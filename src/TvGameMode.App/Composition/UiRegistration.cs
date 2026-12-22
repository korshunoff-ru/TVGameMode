using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Hosting;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Logging;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Gallery;
using TvGameMode.App.ViewModels.Logs;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.App.ViewModels.Tray;
using TvGameMode.App.Views;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Composition;

public static class UiRegistration
{
    public static IServiceCollection AddUi(this IServiceCollection services) =>
        services
            .AddSingleton<IUiContext, WpfUiContext>()
            .AddSingleton<IAppLifecycle, ApplicationLifecycle>()
            .AddSingleton<LanguageCatalog>()
            .AddSingleton<LanguageResolver>()
            .AddSingleton<IUiCulture, ProcessUiCulture>()
            .AddSingleton<ICultureSource, UiLanguageCultureSource>()
            .AddSingleton<ILocalizedResources, WpfLocalizedResources>()
            .AddSingleton<IBindingRefresher, WpfBindingRefresher>()
            .AddSingleton<ILanguageAware>(provider => provider.GetRequiredService<StatusBarViewModel>())
            .AddSingleton<ILanguageAware>(provider => provider.GetRequiredService<ComboPanelViewModel>())
            .AddSingleton<ILanguageAware>(provider => provider.GetRequiredService<GeneralSettingsViewModel>())
            .AddSingleton<ILanguageAware>(provider => provider.GetRequiredService<TvDiscoveryViewModel>())
            .AddSingleton<ILanguageAware>(provider => provider.GetRequiredService<SmartTvViewModel>())
            .AddSingleton<LanguageApplier>()
            .AddSingleton<LanguageBootstrapper>()
            .AddSingleton<LanguageSwitcher>()
            .AddSingleton<LanguageViewModel>()
            .AddSingleton<AppInfo>()
            .AddSingleton<SteamStatusPoller>()
            .AddHostedService(provider => provider.GetRequiredService<SteamStatusPoller>())
            .AddSingleton<ToastCenter>()
            .AddSingleton<IToastService>(provider => provider.GetRequiredService<ToastCenter>())
            .AddDashboard()
            .AddSettings()
            .AddShell()
            .AddTray()
            .AddSingleton<GalleryViewModel>()
            .AddSingleton<ControlGalleryWindow>();

    private static IServiceCollection AddDashboard(this IServiceCollection services) =>
        services
            .AddSingleton<SetupBannerViewModel>()
            .AddSingleton<ProfileCardFactory>()
            .AddSingleton<SwitchProgressViewModel>()
            .AddSingleton<ComboPanelViewModel>()
            .AddSingleton<DashboardViewModel>();

    private static IServiceCollection AddSettings(this IServiceCollection services) =>
        services
            .AddSingleton<DeviceCatalog>()
            .AddSingleton<SettingsDraftSession>()
            .AddSingleton<InstalledPathsFiller>()
            .AddSingleton<SettingsSaveService>()
            .AddSingleton<ProfileEditorFactory>()
            .AddSingleton<IFilePicker, WpfFilePicker>()
            .AddSingleton<ScreensAndAudioViewModel>()
            .AddSingleton<GeneralSettingsViewModel>()
            .AddSmartTv()
            .AddSingleton<IClipboardService, WpfClipboardService>()
            .AddSingleton<IFolderOpener, ExplorerFolderOpener>()
            .AddSingleton<LogFileService>()
            .AddSingleton<LogFeed>()
            .AddSingleton<LogsViewModel>()
            .AddSingleton<SettingsTabs>()
            .AddSingleton<SettingsViewModel>();

    private static IServiceCollection AddSmartTv(this IServiceCollection services) =>
        services
            .AddSingleton<TvDraft>()
            .AddSingleton<TvReporter>()
            .AddSingleton<TvPairingService>()
            .AddSingleton<TvWakeTest>()
            .AddSingleton<TvHdmiTest>()
            .AddSingleton<TvInputProbe>()
            .AddSingleton<TvSteamLinkProbe>()
            .AddSingleton<TvTests>()
            .AddSingleton<TvDiscoveryViewModel>()
            .AddSingleton<TvPairingViewModel>()
            .AddSingleton<TvTestsViewModel>()
            .AddSingleton<AdbToolsViewModel>()
            .AddSingleton<SmartTvParts>()
            .AddSingleton<SmartTvViewModel>();

    private static IServiceCollection AddTray(this IServiceCollection services) =>
        services
            .AddSingleton<TrayMenuActions>()
            .AddSingleton<TrayViewModel>()
            .AddSingleton<TrayIconHost>();

    private static IServiceCollection AddShell(this IServiceCollection services) =>
        services
            .AddSingleton<GamepadIndicatorViewModel>()
            .AddSingleton<StatusBarViewModel>()
            .AddSingleton<HeaderViewModel>()
            .AddSingleton<ShellPagesViewModel>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<MainWindow>()
            .AddSingleton<StartupPresenter>()
            .AddSingleton(provider => new Lazy<MainWindowViewModel>(provider.GetRequiredService<MainWindowViewModel>))
            .AddSingleton<NotificationToastActions>();
}
