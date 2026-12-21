using TvGameMode.Core.Domain;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed class DashboardViewModel
{
    public DashboardViewModel(
        SetupBannerViewModel banner,
        ProfileCardFactory cards,
        SwitchProgressViewModel progress,
        ComboPanelViewModel combo)
    {
        Banner = banner;
        Progress = progress;
        Combo = combo;
        PcCard = cards.Create(Mode.Pc);
        TvCard = cards.Create(Mode.Tv);
        banner.OpenSettingsRequested += (_, tab) => OpenSettingsRequested?.Invoke(this, tab);
    }

    public event EventHandler<SettingsTab>? OpenSettingsRequested;

    public SetupBannerViewModel Banner { get; }

    public ProfileCardViewModel PcCard { get; }

    public ProfileCardViewModel TvCard { get; }

    public SwitchProgressViewModel Progress { get; }

    public ComboPanelViewModel Combo { get; }
}
