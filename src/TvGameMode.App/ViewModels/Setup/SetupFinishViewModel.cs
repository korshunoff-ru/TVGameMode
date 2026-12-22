using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Setup;

public sealed class SetupFinishViewModel : ObservableObject
{
    private readonly SettingsSession _session;

    public SetupFinishViewModel(SettingsSession session)
    {
        _session = session;
        session.Changed += (_, _) => Refresh();
    }

    public SceneScreen Pc => Describe(Mode.Pc);

    public SceneScreen Tv => Describe(Mode.Tv);

    public IReadOnlyList<string> Buttons => ComboFormatter.Names(Settings.Combo);

    public string PromiseText => PromiseFormatter.Of(Settings, Mode.Pc);

    public string TvText => Settings.SmartTv.IsControllable ? Strings.FinishTvConnected : Strings.FinishTvManual;

    private AppSettings Settings => _session.Current;

    public void Refresh() => OnPropertyChanged(string.Empty);

    private SceneScreen Describe(Mode screen) =>
        new(SceneFormatter.NameOf(Settings, screen), SceneFormatter.CaptionOf(Settings, screen), SceneFormatter.IsLit(Settings, screen, Mode.Pc), IsTarget: false);
}
