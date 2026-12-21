using Microsoft.Extensions.DependencyInjection;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.ViewModels.Gallery;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.App.Views;

namespace TvGameMode.App.Composition;

public static class UiRegistration
{
    public static IServiceCollection AddUi(this IServiceCollection services) =>
        services
            .AddSingleton<IUiContext, WpfUiContext>()
            .AddSingleton<ToastCenter>()
            .AddSingleton<IToastService>(provider => provider.GetRequiredService<ToastCenter>())
            .AddSingleton<GalleryViewModel>()
            .AddSingleton<ControlGalleryWindow>()
            .AddSingleton<MainWindow>();
}
