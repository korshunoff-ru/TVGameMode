using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class TvDiscoveryViewModel : ObservableObject, ILanguageAware
{
    private readonly ITvDiscovery _discovery;
    private readonly TvDraft _draft;
    private readonly TvReporter _reporter;
    private IReadOnlyList<DiscoveredTv> _found = [];
    private IReadOnlyList<TvCard> _cards = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ScanText))]
    private bool _isScanning;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HintText))]
    private bool _hasScanned;

    public TvDiscoveryViewModel(ITvDiscovery discovery, TvDraft draft, TvReporter reporter)
    {
        _discovery = discovery;
        _draft = draft;
        _reporter = reporter;
        draft.Changed += (_, _) => Refresh();
    }

    public IReadOnlyList<TvCard> Cards => _cards;

    public string ScanText => IsScanning ? Strings.SmartTvScanning : Strings.SmartTvScan;

    public string? HintText
    {
        get
        {
            if (!HasScanned)
                return Strings.SmartTvScanHint;

            return _found.Count == 0 ? Strings.SmartTvScanEmpty : null;
        }
    }

    [RelayCommand(CanExecute = nameof(CanScan))]
    private async Task ScanAsync(CancellationToken cancellationToken)
    {
        IsScanning = true;
        _reporter.ScanStarted();
        try
        {
            _found = await _discovery.DiscoverAsync(cancellationToken);
        }
        finally
        {
            IsScanning = false;
        }

        HasScanned = true;
        Refresh();
        _reporter.ScanFinished(_found.Count, _found.Count(tv => tv.IsOnline));
    }

    [RelayCommand]
    private async Task SelectAsync(TvCard? card, CancellationToken cancellationToken)
    {
        if (card is null)
            return;

        var mac = await _discovery.ResolveMacAsync(card.Tv.Ip, cancellationToken);
        _draft.Select(card.Tv, mac);
        _reporter.TvSelected(card.Tv);
        if (mac is null)
            _reporter.MacNotFound(card.Tv.Ip);
    }

    private bool CanScan() => !IsScanning;

    partial void OnIsScanningChanged(bool value) => ScanCommand.NotifyCanExecuteChanged();

    public void OnLanguageChanged() => Refresh();

    private void Refresh()
    {
        var next = _found.Select(CardOf).ToList();
        if (!next.SequenceEqual(_cards))
        {
            _cards = next;
            OnPropertyChanged(nameof(Cards));
        }

        OnPropertyChanged(nameof(HintText));
    }

    private TvCard CardOf(DiscoveredTv tv) =>
        new(
            tv,
            TvDisplayName.Of(tv.Name, tv.Ip),
            string.Format(CultureInfo.CurrentCulture, Strings.TvCardAddress, tv.Ip.Value, TvPlatformLabels.Of(tv.Platform)),
            tv.IsOnline ? Strings.TvStatusOnline : Strings.TvStatusOffline,
            IsSelected(tv, _draft.Tv));

    private static bool IsSelected(DiscoveredTv tv, SmartTvSettings selected) =>
        tv.Ip == selected.Ip && tv.Uuid == selected.Uuid && tv.Name == selected.Name;
}
