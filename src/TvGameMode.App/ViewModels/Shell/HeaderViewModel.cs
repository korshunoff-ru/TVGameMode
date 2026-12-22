using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class HeaderViewModel(
    LanguageViewModel language,
    ISettingsAccessor settings,
    IAppLifecycle lifecycle,
    ITrayNotice trayNotice,
    HeaderUpdateViewModel update,
    AppInfo app) : ObservableObject
{
    private bool _isTrayExplained;

    [ObservableProperty]
    private bool _isSettingsOpen;

    [ObservableProperty]
    private bool _isSettingsAvailable = true;

    public event EventHandler<WindowAction>? WindowActionRequested;

    public event EventHandler? SettingsToggleRequested;

    public LanguageViewModel Language { get; } = language;

    public HeaderUpdateViewModel Update { get; } = update;

    public string Version { get; } = app.Version;

    [RelayCommand]
    private void ToggleSettings() => SettingsToggleRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void Minimize() => WindowActionRequested?.Invoke(this, WindowAction.Minimize);

    [RelayCommand]
    private Task CloseAsync(CancellationToken cancellationToken)
    {
        if (ClosePolicy.Decide(settings.Current.App) == CloseAction.Exit)
            return lifecycle.ExitAsync(cancellationToken);

        WindowActionRequested?.Invoke(this, WindowAction.HideToTray);
        ExplainTrayOnce();
        return Task.CompletedTask;
    }

    private void ExplainTrayOnce()
    {
        if (_isTrayExplained || !settings.Current.App.Notifications)
            return;

        _isTrayExplained = true;
        trayNotice.Show();
    }
}
