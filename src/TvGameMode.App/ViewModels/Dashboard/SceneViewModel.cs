using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class SceneViewModel : ObservableObject, ILanguageAware
{
    private readonly ModeCoordinator _coordinator;
    private readonly IObservableSettingsStore _settings;

    [ObservableProperty]
    private SceneScreen _pc;

    [ObservableProperty]
    private SceneScreen _tv;

    public SceneViewModel(ModeCoordinator coordinator, IObservableSettingsStore settings, IUiContext ui)
    {
        _coordinator = coordinator;
        _settings = settings;
        _pc = Describe(Mode.Pc);
        _tv = Describe(Mode.Tv);
        coordinator.StateChanged += (_, _) => ui.Post(Refresh);
        settings.SettingsChanged += (_, _) => ui.Post(Refresh);
    }

    public void OnLanguageChanged() => Refresh();

    private void Refresh()
    {
        Pc = Describe(Mode.Pc);
        Tv = Describe(Mode.Tv);
    }

    private SceneScreen Describe(Mode screen)
    {
        var settings = _settings.Current;
        var state = _coordinator.State;
        return new SceneScreen(
            SceneFormatter.NameOf(settings, screen),
            SceneFormatter.CaptionOf(settings, screen),
            SceneFormatter.IsLit(settings, screen, state.ActiveMode),
            state.TargetMode == screen);
    }
}
