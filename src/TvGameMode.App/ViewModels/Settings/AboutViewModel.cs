using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Updates;

namespace TvGameMode.App.ViewModels.Settings;

public sealed partial class AboutViewModel : ObservableObject, ILanguageAware
{
    private readonly AppInfo _app;
    private readonly ILinkOpener _links;
    private readonly UpdateService _updates;

    public AboutViewModel(AppInfo app, ILinkOpener links, UpdateService updates, IUiContext ui)
    {
        _app = app;
        _links = links;
        _updates = updates;
        updates.StateChanged += (_, _) => ui.Post(Refresh);
    }

    public string VersionText => string.Format(CultureInfo.CurrentCulture, Strings.AppVersion, _app.Version);

    public bool CanUpdate => _updates.IsSupported;

    public RowStatus? UpdateStatus =>
        _updates.State switch
        {
            { Stage: UpdateStage.Checking } => new RowStatus(Strings.UpdateChecking),
            { Stage: UpdateStage.UpToDate } => new RowStatus(Strings.UpdateLatest, RowTone.Success),
            { Stage: UpdateStage.Available, Version: { } version } => new RowStatus(string.Format(CultureInfo.CurrentCulture, Strings.UpdateAvailable, version), RowTone.Success),
            { Stage: UpdateStage.Ready, Version: { } version } => new RowStatus(string.Format(CultureInfo.CurrentCulture, Strings.UpdateReady, version), RowTone.Success),
            { Stage: UpdateStage.Failed } => new RowStatus(Strings.UpdateFailed, RowTone.Error),
            _ => null,
        };

    private bool CanCheck => _updates.State.Stage != UpdateStage.Checking;

    public void OnLanguageChanged() => Refresh();

    [RelayCommand]
    private void OpenProject() => _links.Open(AppInfo.ProjectAddress);

    [RelayCommand(CanExecute = nameof(CanCheck))]
    private Task CheckUpdatesAsync(CancellationToken cancellationToken) => _updates.CheckAsync(cancellationToken);

    private void Refresh()
    {
        OnPropertyChanged(string.Empty);
        CheckUpdatesCommand.NotifyCanExecuteChanged();
    }
}
