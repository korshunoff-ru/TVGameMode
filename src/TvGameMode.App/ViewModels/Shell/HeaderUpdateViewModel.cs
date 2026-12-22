using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Updates;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class HeaderUpdateViewModel : ObservableObject, ILanguageAware
{
    private readonly UpdateService _updates;
    private readonly UpdateRestart _restart;
    private readonly IToastService _toasts;

    public HeaderUpdateViewModel(UpdateService updates, UpdateRestart restart, IToastService toasts, IUiContext ui)
    {
        _updates = updates;
        _restart = restart;
        _toasts = toasts;
        updates.StateChanged += (_, _) => ui.Post(Refresh);
        InstallCommand.PropertyChanged += (_, _) => Refresh();
    }

    public bool IsOffered => InstallCommand.IsRunning || _updates.State.Stage is UpdateStage.Available or UpdateStage.Ready;

    public string OfferText =>
        InstallCommand.IsRunning
            ? Strings.UpdateInstalling
            : string.Format(CultureInfo.CurrentCulture, Strings.UpdateOffer, _updates.State.Version);

    public void OnLanguageChanged() => Refresh();

    [RelayCommand]
    private async Task InstallAsync(CancellationToken cancellationToken)
    {
        if (_updates.State.Stage != UpdateStage.Ready)
            await _updates.CheckAsync(cancellationToken);

        if (_updates.State.Stage != UpdateStage.Ready || !await _restart.TryRestartAsync(cancellationToken))
            _toasts.Show(new ToastMessage(ToastKind.Error, Strings.UpdateNotInstalled, Strings.ToastSeeLogs));
    }

    private void Refresh() => OnPropertyChanged(string.Empty);
}
