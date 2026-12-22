using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TvGameMode.App.Composition;
using TvGameMode.App.Hosting;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.Views;
using TvGameMode.Platform.Shell.Instance;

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
        await PreviousInstanceWaiter.WaitAsync(e.Args, CancellationToken.None);
        if (!await TryBecomePrimaryAsync())
        {
            Shutdown();
            return;
        }

        await _host.StartAsync();
        _host.Services.GetRequiredService<TrayIconHost>().Show();
        ShowStartupWindow(e.Args);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    private async Task<bool> TryBecomePrimaryAsync()
    {
        var instance = _host!.Services.GetRequiredService<ISingleInstance>();
        if (instance.TryBecomePrimary())
        {
            instance.ActivationRequested += (_, _) => Dispatcher.Invoke(ActivateMainWindow);
            return true;
        }

        await instance.SignalPrimaryAsync(CancellationToken.None);
        return false;
    }

    private void ActivateMainWindow() =>
        _host!.Services.GetRequiredService<MainWindowViewModel>().ShowWindow();

    private void ShowStartupWindow(string[] arguments)
    {
        if (arguments.Contains(GalleryArgument))
            _host!.Services.GetRequiredService<ControlGalleryWindow>().Show();
        else
            _host!.Services.GetRequiredService<StartupPresenter>().Present(arguments);
    }
}
