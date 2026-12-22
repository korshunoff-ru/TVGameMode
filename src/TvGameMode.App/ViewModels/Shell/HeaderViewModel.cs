using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class HeaderViewModel(
    LanguageViewModel language,
    ISettingsAccessor settings,
    IAppLifecycle lifecycle) : ObservableObject
{
    [ObservableProperty]
    private bool _isSettingsOpen;

    [ObservableProperty]
    private bool _isSettingsAvailable = true;

    public event EventHandler<WindowAction>? WindowActionRequested;

    public event EventHandler? SettingsToggleRequested;

    public LanguageViewModel Language { get; } = language;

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
        return Task.CompletedTask;
    }
}
