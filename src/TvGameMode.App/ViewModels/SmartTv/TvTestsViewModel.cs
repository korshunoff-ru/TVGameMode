using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Results;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvTestsViewModel(TvTests tests, TvDraft draft, TvReporter reporter) : ObservableObject, ILanguageAware
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TestWakeCommand), nameof(TestHdmiCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private RowStatus _status = Idle;

    public event EventHandler? HdmiTestFinished;

    private static RowStatus Idle => new(Strings.TvTestHint);

    public void OnLanguageChanged() => Status = Idle;

    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task TestWakeAsync(CancellationToken cancellationToken)
    {
        var issues = draft.CheckAddress(requireMac: true);
        if (issues.Count > 0 || draft.Tv.Mac is not { } mac)
        {
            reporter.InvalidInput(issues);
            Status = new RowStatus(Strings.TvMacMissing, RowTone.Error);
            return;
        }

        var result = await RunAsync(Strings.TvTestWaiting, () => tests.Wake.RunAsync(draft.Settings, mac, cancellationToken));
        reporter.WakeFinished(TvDisplayName.Of(draft.Tv), result);
        Status = result.IsSuccess
            ? new RowStatus(Strings.TvTestWakeOk, RowTone.Success)
            : new RowStatus(Strings.ToastWakeFailedBody, RowTone.Error);
    }

    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task TestHdmiAsync(CancellationToken cancellationToken)
    {
        var input = draft.Tv.HdmiInput;
        var result = await RunAsync(Strings.TvTestSwitching, () => tests.Hdmi.RunAsync(draft.Settings, cancellationToken));
        reporter.HdmiFinished(input, result);
        Status = result.IsSuccess
            ? new RowStatus(string.Format(CultureInfo.CurrentCulture, Strings.TvTestHdmiOk, input), RowTone.Success)
            : new RowStatus(TvFailureTexts.Of(result.Failure), RowTone.Error);
        HdmiTestFinished?.Invoke(this, EventArgs.Empty);
    }

    private bool CanRun() => !IsBusy;

    private async Task<StepResult> RunAsync(string busyText, Func<Task<StepResult>> run)
    {
        IsBusy = true;
        Status = new RowStatus(busyText);
        try
        {
            return await run();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
