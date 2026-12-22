using System.Globalization;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Composition;
using TvGameMode.App.Hosting;
using TvGameMode.App.Localization;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.Views;
using TvGameMode.Core.Config;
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
        if (await TryInstallUpdateAsync(e.Args) || !await TryBecomePrimaryAsync() || await TryHandOverAsync(e.Args))
        {
            Shutdown();
            return;
        }

        await ApplyLanguageAsync();
        await _host.StartAsync();
        _host.Services.GetRequiredService<TrayIconHost>().Show();
        ShowStartupWindow(e.Args);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }

    private async Task<bool> TryInstallUpdateAsync(string[] arguments)
    {
        if (UpdateArguments.Parse(arguments) is not { } update)
            return false;

        await _host!.Services.GetRequiredService<UpdateStartup>().InstallAsync(update);
        return true;
    }

    private Task<bool> TryHandOverAsync(string[] arguments) =>
        _host!.Services.GetRequiredService<UpdateStartup>().TryHandOverAsync(arguments);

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

    private async Task ApplyLanguageAsync()
    {
        await _host!.Services.GetRequiredService<PersistentSettingsStore>().LoadAsync(CancellationToken.None);
        await _host.Services.GetRequiredService<LanguageBootstrapper>().StartAsync(CancellationToken.None);
        _host.Services.GetRequiredService<ILogger<App>>().LogInformation("Interface language: {Culture}", UiLanguage.Culture.Name);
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
