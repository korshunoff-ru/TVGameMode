using System.Windows;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Hosting;

public sealed class StartupPresenter(MainWindow window, WindowVisibilityState visibility, ISettingsAccessor settings)
{
    public void Present(IEnumerable<string> arguments)
    {
        var mode = StartupModes.For(StartupModes.IsMinimizedStart(arguments), settings.Current.App.TrayIcon);
        switch (mode)
        {
            case StartupMode.StayInTray:
                visibility.Update(isHidden: true);
                break;
            case StartupMode.ShowMinimized:
                window.WindowState = WindowState.Minimized;
                window.Show();
                break;
            default:
                window.Show();
                break;
        }
    }
}
