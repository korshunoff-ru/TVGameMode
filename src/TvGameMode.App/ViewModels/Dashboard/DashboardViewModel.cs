using TvGameMode.App.ViewModels.Settings;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed class DashboardViewModel
{
    public DashboardViewModel(
        SceneViewModel scene,
        SwitchPanelViewModel panel,
        SwitchProgressViewModel progress,
        ComboPanelViewModel combo)
    {
        Scene = scene;
        Panel = panel;
        Progress = progress;
        Combo = combo;
        panel.OpenLogRequested += (_, _) => OpenSettingsRequested?.Invoke(this, SettingsPage.Log);
        panel.ConnectRequested += (_, _) => OpenSettingsRequested?.Invoke(this, SettingsPage.TvConnection);
    }

    public event EventHandler<SettingsPage>? OpenSettingsRequested;

    public SceneViewModel Scene { get; }

    public SwitchPanelViewModel Panel { get; }

    public SwitchProgressViewModel Progress { get; }

    public ComboPanelViewModel Combo { get; }
}
