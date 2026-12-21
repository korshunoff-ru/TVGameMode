using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.Core.Coordination;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class SwitchProgressViewModel : ObservableObject
{
    private readonly ModeCoordinator _coordinator;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private bool _isSwitching;

    [ObservableProperty]
    private string _stepText = Strings.ProgressStarting;

    [ObservableProperty]
    private string _counterText = string.Empty;

    [ObservableProperty]
    private double _fraction;

    public SwitchProgressViewModel(ModeCoordinator coordinator, IUiContext ui)
    {
        _coordinator = coordinator;
        _ui = ui;
        coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    private void Refresh()
    {
        var state = _coordinator.State;
        IsSwitching = state.IsSwitching;
        if (state.Progress is not { } progress)
        {
            (StepText, CounterText, Fraction) = (Strings.ProgressStarting, string.Empty, 0);
            return;
        }

        StepText = SwitchStepTexts.Of(progress.Step);
        CounterText = string.Format(CultureInfo.CurrentCulture, Strings.ProgressCounter, progress.Number, progress.Total);
        Fraction = (double)(progress.Number - 1) / progress.Total;
    }
}
