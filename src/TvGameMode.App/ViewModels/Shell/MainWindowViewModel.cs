using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class MainWindowViewModel(
    GamepadIndicatorViewModel gamepad,
    StatusBarViewModel statusBar,
    ToastCenter toastCenter,
    ISettingsAccessor settings,
    IAppLifecycle lifecycle,
    AppInfo appInfo) : ObservableObject
{
    [ObservableProperty]
    private bool _isSettingsOpen;

    public event EventHandler<WindowAction>? WindowActionRequested;

    public GamepadIndicatorViewModel Gamepad { get; } = gamepad;

    public StatusBarViewModel StatusBar { get; } = statusBar;

    public ObservableCollection<ToastItem> Toasts => toastCenter.Toasts;

    public string VersionText => appInfo.VersionText;

    public void ShowWindow() => WindowActionRequested?.Invoke(this, WindowAction.Restore);

    [RelayCommand]
    private void ToggleSettings() => IsSettingsOpen = !IsSettingsOpen;

    [RelayCommand]
    private void Minimize() => WindowActionRequested?.Invoke(this, WindowAction.Minimize);

    [RelayCommand]
    private Task CloseAsync(CancellationToken cancellationToken)
    {
        if (ClosePolicy.Decide(settings.Current.App) == CloseAction.Exit)
            return lifecycle.ExitAsync(cancellationToken);

        WindowActionRequested?.Invoke(this, WindowAction.HideToTray);
        return Task.CompletedTask;
    }
}
