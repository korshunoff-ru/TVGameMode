using TvGameMode.Core.Validation;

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
        banner.OpenSettingsRequested += (_, tab) => OpenSettingsRequested?.Invoke(this, tab);
        panel.OpenLogRequested += (_, _) => OpenLogRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler<SettingsTab>? OpenSettingsRequested;

    public event EventHandler? OpenLogRequested;

    public SetupBannerViewModel Banner { get; }

    public SceneViewModel Scene { get; }

    public SwitchPanelViewModel Panel { get; }

    public SwitchProgressViewModel Progress { get; }

    public ComboPanelViewModel Combo { get; }
}
