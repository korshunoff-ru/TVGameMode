using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class HeaderViewModel(
    LanguageViewModel language,
    ISettingsAccessor settings,
    IAppLifecycle lifecycle,
    NotificationPublisher notifications) : ObservableObject
{
    private bool _isTrayExplained;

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
        return ExplainTrayOnceAsync(cancellationToken);
    }

    private Task ExplainTrayOnceAsync(CancellationToken cancellationToken)
    {
        if (_isTrayExplained)
            return Task.CompletedTask;

        _isTrayExplained = true;
        return notifications.PublishAsync(new Notification(NotificationKind.Info, NotificationTopic.HiddenToTray), cancellationToken);
    }
}
