using Microsoft.Extensions.Logging;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class SettingsSaver(
    IObservableSettingsStore store,
    ModeCoordinator coordinator,
    IAutostartService autostart,
    IToastService toasts,
    ILogger<SettingsSaver> logger)
{
    public async Task SaveAsync(Func<AppSettings, AppSettings> change, CancellationToken cancellationToken)
    {
        var before = store.Current.App;
        try
        {
            await store.UpdateAsync(change, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogError("Settings could not be saved: {Reason}", exception.Message);
            toasts.Show(new ToastMessage(ToastKind.Error, Strings.ToastNotSavedTitle, Strings.ToastSeeLogs));
            return;
        }

        coordinator.RefreshConfiguration();
        ApplyAutostart(before, store.Current.App);
    }

    private void ApplyAutostart(ShellSettings before, ShellSettings current)
    {
        var result = autostart.Configure(current.Autostart, current.StartMinimized);
        if (result.IsFailed && current != before)
            toasts.Show(new ToastMessage(ToastKind.Warning, Strings.ToastAutostartFailedTitle, Strings.ToastSeeLogs));
    }
}
