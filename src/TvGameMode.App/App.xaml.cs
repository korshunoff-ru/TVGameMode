using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TvGameMode.App.Composition;
using TvGameMode.App.Hosting;
using TvGameMode.App.Views;

namespace TvGameMode.App;

public partial class App : Application
{
    private const string GalleryArgument = "--gallery";

    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _host = AppHostFactory.Create(e.Args);
        _host.Services.GetRequiredService<GlobalExceptionHandler>().Attach(this);
        await _host.StartAsync();
        _host.Services.GetRequiredService<TrayIconHost>().Show();
        StartupWindow(e.Args).Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    private Window StartupWindow(string[] arguments) =>
        arguments.Contains(GalleryArgument)
            ? _host!.Services.GetRequiredService<ControlGalleryWindow>()
            : _host!.Services.GetRequiredService<MainWindow>();
}
