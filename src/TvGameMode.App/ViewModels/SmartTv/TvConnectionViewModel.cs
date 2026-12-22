using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvConnectionViewModel : ObservableObject, ILanguageAware
{
    private readonly TvDraft _draft;
    private readonly TvReporter _reporter;
    private TvChoice _choice;
    private bool _isCheckingAccess;

    [ObservableProperty]
    private bool _isManualOpen;

    public TvConnectionViewModel(TvDraft draft, SmartTvViewModel parameters, SmartTvParts parts, TvReporter reporter)
    {
        _draft = draft;
        _reporter = reporter;
        Parameters = parameters;
        Discovery = parts.Discovery;
        Pairing = parts.Pairing;
        Tests = parts.Tests;
        AdbTools = parts.AdbTools;
        draft.Changed += (_, _) => Refresh();
        Discovery.PropertyChanged += (_, _) => Refresh();
        AdbTools.PropertyChanged += (_, _) => Refresh();
        AdbTools.Installed += async (_, _) => await CheckAccessAsync(CancellationToken.None);
    }

    public SmartTvViewModel Parameters { get; }

    public TvDiscoveryViewModel Discovery { get; }

    public TvPairingViewModel Pairing { get; }

    public TvTestsViewModel Tests { get; }

    public AdbToolsViewModel AdbTools { get; }

    public TvConnectionStage Stage =>
        this switch
        {
            { Discovery.IsScanning: true } => TvConnectionStage.Searching,
            { _choice: TvChoice.Browsing } => TvConnectionStage.Found,
            { IsConnected: true } => TvConnectionStage.Connected,
            { HasChosenTv: false } => TvConnectionStage.Disconnected,
            { AdbTools.IsMissing: true } => TvConnectionStage.PlatformTools,
            { _isCheckingAccess: true } => TvConnectionStage.CheckingAccess,
            _ => TvConnectionStage.Pairing,
        };

    public bool IsConnected => _draft.IsConnected;

    public string Lead => _draft.Tv.UseSteamLink ? Strings.PageTvConnectionLeadSteamLink : Strings.PageTvConnectionLeadHdmi;

    public string TvName => TvDisplayName.Of(_draft.Tv);

    public string CheckingTitle => string.Format(CultureInfo.CurrentCulture, Strings.TvCheckingTitle, TvName);

    public string PairingTitle => string.Format(CultureInfo.CurrentCulture, Strings.TvPairTitle, TvName);

    public string ConnectedText => string.Format(CultureInfo.CurrentCulture, Strings.TvConnectedStatus, _draft.Tv.Ip?.Value);

    public string Summary =>
        string.Format(CultureInfo.CurrentCulture, Strings.TvSummary, _draft.Tv.Ip?.Value, _draft.Tv.BootWait.TotalSeconds);

    private bool HasChosenTv => _choice == TvChoice.Made || _draft.Tv.IsControllable;

    public void OnLanguageChanged() => Refresh();

    public void SearchWhenNotChosen()
    {
        if (Stage == TvConnectionStage.Disconnected)
            FindCommand.Execute(null);
    }

    [RelayCommand]
    private async Task FindAsync()
    {
        IsManualOpen = false;
        _choice = TvChoice.Browsing;
        await Discovery.ScanCommand.ExecuteAsync(null);
        Refresh();
    }

    [RelayCommand]
    private async Task ChooseAsync(TvCard? card, CancellationToken cancellationToken)
    {
        await Discovery.SelectCommand.ExecuteAsync(card);
        await ConnectToChosenAsync(cancellationToken);
    }

    [RelayCommand]
    private void ToggleManual() => IsManualOpen = !IsManualOpen;

    [RelayCommand]
    private async Task ContinueAsync(CancellationToken cancellationToken)
    {
        var issues = _draft.CheckAddress(requireMac: false);
        if (issues.Count > 0)
            _reporter.InvalidInput(issues);
        else
            await ConnectToChosenAsync(cancellationToken);
    }

    [RelayCommand]
    private void Disconnect()
    {
        if (_draft.Tv.Ip is not { } ip)
            return;

        _choice = TvChoice.Saved;
        _reporter.Disconnected(TvName);
        _draft.Disconnect(new PairingKey(ip));
    }

    private async Task ConnectToChosenAsync(CancellationToken cancellationToken)
    {
        IsManualOpen = false;
        _choice = TvChoice.Made;
        await CheckAccessAsync(cancellationToken);
    }

    private async Task CheckAccessAsync(CancellationToken cancellationToken)
    {
        if (AdbTools.IsMissing || !HasChosenTv)
        {
            Refresh();
            return;
        }

        _isCheckingAccess = true;
        Refresh();
        try
        {
            await Pairing.CheckAccessAsync(cancellationToken);
        }
        finally
        {
            _isCheckingAccess = false;
            Refresh();
        }
    }

    private void Refresh() => OnPropertyChanged(string.Empty);
}
