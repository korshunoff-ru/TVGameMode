using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Gallery;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.App.Views;

namespace TvGameMode.App.Composition;

public static class UiRegistration
{
    public static IServiceCollection AddUi(this IServiceCollection services) =>
        services
            .AddSingleton<IUiContext, WpfUiContext>()
            .AddSingleton<IAppLifecycle, ApplicationLifecycle>()
            .AddSingleton<AppInfo>()
            .AddSingleton<SteamStatusPoller>()
            .AddHostedService(provider => provider.GetRequiredService<SteamStatusPoller>())
            .AddSingleton<ToastCenter>()
            .AddSingleton<IToastService>(provider => provider.GetRequiredService<ToastCenter>())
            .AddShell()
            .AddSingleton<GalleryViewModel>()
            .AddSingleton<ControlGalleryWindow>();

    private static IServiceCollection AddShell(this IServiceCollection services) =>
        services
            .AddSingleton<GamepadIndicatorViewModel>()
            .AddSingleton<StatusBarViewModel>()
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<MainWindow>();
}
