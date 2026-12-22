using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvTestsViewModel(TvTests tests, TvDraft draft, TvReporter reporter) : ObservableObject
{
    public event EventHandler? HdmiTestFinished;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestWakeCommand), nameof(TestHdmiCommand))]
    private bool _isBusy;

    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task TestWakeAsync(CancellationToken cancellationToken)
    {
        var issues = draft.Check(TvFieldScopes.Wake, requireMac: true);
        if (issues.Count > 0 || draft.Tv.Mac is not { } mac)
        {
            reporter.InvalidInput(issues);
            return;
        }

        IsBusy = true;
        try
        {
            var result = await tests.Wake.RunAsync(draft.Settings, mac, cancellationToken);
            reporter.WakeFinished(TvDisplayName.Of(draft.Tv), result);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task TestHdmiAsync(CancellationToken cancellationToken)
    {
        var issues = draft.Check(TvFieldScopes.Address);
        if (issues.Count > 0)
        {
            reporter.InvalidInput(issues);
            return;
        }

        if (!draft.IsPaired)
        {
            reporter.HdmiNeedsPairing();
            return;
        }

        IsBusy = true;
        try
        {
            var result = await tests.Hdmi.RunAsync(draft.Settings, cancellationToken);
            reporter.HdmiFinished(draft.Tv.HdmiInput, result);
        }
        finally
        {
            IsBusy = false;
        }

        HdmiTestFinished?.Invoke(this, EventArgs.Empty);
    }

    private bool CanRun() => !IsBusy;
}
