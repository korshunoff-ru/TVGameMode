using TvGameMode.App.Infrastructure;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Tray;

public sealed class TrayMenuActions(MainWindowViewModel shell, ModeCoordinator coordinator, IAppLifecycle lifecycle)
{
    public Task SwitchAsync(Mode mode, CancellationToken cancellationToken) => coordinator.SwitchAsync(mode, cancellationToken);

    public void ShowWindow() => shell.ShowWindow();

    public void OpenSettings()
    {
        shell.ShowWindow();
        shell.OpenSettings(null);
    }

    public Task ExitAsync(CancellationToken cancellationToken) => lifecycle.ExitAsync(cancellationToken);
}
