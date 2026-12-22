using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public sealed partial class SettingsViewModel(
    SettingsDraftSession session,
    SettingsSaveService saver,
    SettingsTabs tabs,
    IToastService toasts) : ObservableObject
{
    private readonly CultureCached<IReadOnlyList<ChoiceItem<SettingsPage>>> _pages = new(() =>
    [
        new(SettingsPage.ScreensAndAudio, Strings.SettingsTabScreensAndAudio),
        new(SettingsPage.SmartTv, Strings.SettingsTabSmartTv),
        new(SettingsPage.General, Strings.SettingsTabGeneral),
        new(SettingsPage.Logs, Strings.SettingsTabLogs),
    ]);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFooterVisible))]
    private SettingsPage _selectedPage = SettingsPage.ScreensAndAudio;

    public event EventHandler? CloseRequested;

    public SettingsTabs Tabs { get; } = tabs;

    public IReadOnlyList<ChoiceItem<SettingsPage>> Pages => _pages.Value;

    public bool IsFooterVisible => SelectedPage != SettingsPage.Logs;

    public void Open(SettingsTab? tab)
    {
        saver.Begin(session);
        Select(tab);
    }

    public void Select(SettingsTab? tab)
    {
        if (tab is { } requested)
            SelectedPage = requested.ToPage();
    }

    [RelayCommand]
    private void Cancel()
    {
        if (session.IsDirty)
            toasts.Show(new ToastMessage(ToastKind.Info, Strings.ToastChangesNotSavedTitle, Strings.ToastChangesNotSavedBody));

        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        var result = await saver.SaveAsync(session, cancellationToken);
        if (result.Outcome == SaveOutcome.Invalid)
        {
            ShowFirstError();
            return;
        }

        ShowSavedToasts(result);
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ShowFirstError()
    {
        if (session.Issues.Select(issue => issue.Tab).FirstOrDefault(tab => tab is not null) is { } tab)
            SelectedPage = tab.ToPage();

        toasts.Show(new ToastMessage(ToastKind.Error, Strings.ToastCheckFieldsTitle, Strings.ToastCheckFieldsBody));
    }

    private void ShowSavedToasts(SaveResult result)
    {
        if (result.IsAutostartFailed)
            toasts.Show(new ToastMessage(ToastKind.Warning, Strings.ToastAutostartFailedTitle, Strings.ToastSeeLogs));

        toasts.Show(result.Outcome switch
        {
            SaveOutcome.SavedButIncomplete => new ToastMessage(
                ToastKind.Warning,
                Strings.ToastSavedIncompleteTitle,
                SetupBannerViewModel.FormatMissing(saver.MissingNow)),
            SaveOutcome.SetupCompleted => new ToastMessage(ToastKind.Success, Strings.ToastSetupCompletedTitle, Strings.ToastSetupCompletedBody),
            _ => new ToastMessage(ToastKind.Success, Strings.ToastSettingsSavedTitle, Strings.ToastSettingsSavedBody),
        });
    }
}
