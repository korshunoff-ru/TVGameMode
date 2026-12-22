using TvGameMode.App.ViewModels.Settings;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed class DashboardViewModel
{
    public DashboardViewModel(
        SetupBannerViewModel banner,
        SceneViewModel scene,
        SwitchPanelViewModel panel,
        SwitchProgressViewModel progress,
        ComboPanelViewModel combo)
    {
        Banner = banner;
        Scene = scene;
        Panel = panel;
        Progress = progress;
        Combo = combo;
        banner.OpenSettingsRequested += (_, page) => OpenSettingsRequested?.Invoke(this, page);
        panel.OpenLogRequested += (_, _) => OpenSettingsRequested?.Invoke(this, SettingsPage.Log);
        panel.ConnectRequested += (_, _) => OpenSettingsRequested?.Invoke(this, SettingsPage.TvConnection);
    }

    public event EventHandler<SettingsPage>? OpenSettingsRequested;

    public SetupBannerViewModel Banner { get; }

    public SceneViewModel Scene { get; }

    public SwitchPanelViewModel Panel { get; }

    public SwitchProgressViewModel Progress { get; }

    public ComboPanelViewModel Combo { get; }
}
