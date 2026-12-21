using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class ShellPagesViewModel(DashboardViewModel dashboard) : ObservableObject
{
    [ObservableProperty]
    private bool _isSettingsOpen;

    public DashboardViewModel Dashboard { get; } = dashboard;

    public SettingsTab? RequestedTab { get; private set; }

    public void OpenSettings(SettingsTab? tab)
    {
        RequestedTab = tab;
        IsSettingsOpen = true;
    }

    public void ToggleSettings() => IsSettingsOpen = !IsSettingsOpen;
}
