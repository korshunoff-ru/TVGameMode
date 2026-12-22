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
            _ => TvConnectionStage.Pairing,
        };

    public bool IsConnected => _draft.IsConnected;

    public string Lead => _draft.Tv.UseSteamLink ? Strings.PageTvConnectionLeadSteamLink : Strings.PageTvConnectionLeadHdmi;

    public string TvName => TvDisplayName.Of(_draft.Tv);

    public string PairingTitle => string.Format(CultureInfo.CurrentCulture, Strings.TvPairTitle, TvName);

    public string ConnectedText => string.Format(CultureInfo.CurrentCulture, Strings.TvConnectedStatus, _draft.Tv.Ip?.Value);

    public string Summary =>
        string.Format(CultureInfo.CurrentCulture, Strings.TvSummary, _draft.Tv.Ip?.Value, _draft.Tv.BootWait.TotalSeconds);

    private bool HasChosenTv => _choice == TvChoice.Made || _draft.Tv.IsControllable;

    public void OnLanguageChanged() => Refresh();

    [RelayCommand]
    private async Task FindAsync()
    {
        IsManualOpen = false;
        _choice = TvChoice.Browsing;
        await Discovery.ScanCommand.ExecuteAsync(null);
        Refresh();
    }

    [RelayCommand]
    private async Task ChooseAsync(TvCard? card)
    {
        await Discovery.SelectCommand.ExecuteAsync(card);
        Choose();
    }

    [RelayCommand]
    private void ToggleManual() => IsManualOpen = !IsManualOpen;

    [RelayCommand]
    private void Continue()
    {
        var issues = _draft.CheckAddress(requireMac: false);
        if (issues.Count > 0)
            _reporter.InvalidInput(issues);
        else
            Choose();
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

    private void Choose()
    {
        IsManualOpen = false;
        _choice = TvChoice.Made;
        Refresh();
    }

    private void Refresh() => OnPropertyChanged(string.Empty);
}
