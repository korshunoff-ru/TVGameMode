using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed partial class SmartTvViewModel : ObservableObject, ILanguageAware
{
    private readonly TvDraft _draft;
    private readonly TvInputProbe _inputProbe;
    private readonly TvSteamLinkProbe _steamLinkProbe;
    private bool? _isSteamLinkInstalled;
    private IReadOnlyList<DeviceOption> _hdmiOptions;

    public SmartTvViewModel(TvDraft draft, SmartTvParts parts)
    {
        _draft = draft;
        _inputProbe = parts.InputProbe;
        _steamLinkProbe = parts.SteamLinkProbe;
        _hdmiOptions = HdmiOptionFactory.Create(TvInputSnapshot.Unknown, draft.Tv.HdmiInput);
        draft.Changed += (_, _) => OnPropertyChanged(string.Empty);
        parts.Tests.HdmiTestFinished += async (_, _) => await RefreshActiveInputAsync(CancellationToken.None);
    }

    public IReadOnlyList<DeviceOption> HdmiOptions
    {
        get => _hdmiOptions;
        private set => SetProperty(ref _hdmiOptions, value);
    }

    public void OnLanguageChanged() => OnPropertyChanged(string.Empty);

    [RelayCommand]
    private async Task RefreshActiveInputAsync(CancellationToken cancellationToken)
    {
        var snapshot = await _inputProbe.ReadAsync(_draft.Settings, cancellationToken);
        HdmiOptions = HdmiOptionFactory.Create(snapshot, _draft.Tv.HdmiInput);
        await RefreshSteamLinkAsync(cancellationToken);
    }

    public RowStatus? SteamLinkStatus =>
        (UseSteamLink, _isSteamLinkInstalled) switch
        {
            (true, true) => new RowStatus(Strings.SmartTvSteamLinkInstalled, RowTone.Success),
            (true, false) => new RowStatus(Strings.ToastSteamLinkMissing, RowTone.Error),
            _ => null,
        };

    private async Task RefreshSteamLinkAsync(CancellationToken cancellationToken)
    {
        _isSteamLinkInstalled = await _steamLinkProbe.IsInstalledAsync(_draft.Settings, cancellationToken);
        OnPropertyChanged(nameof(SteamLinkStatus));
    }

    public string Ip
    {
        get => _draft.Input.Ip ?? string.Empty;
        set => _draft.SetIp(value);
    }

    public string? IpError => _draft.ErrorOf(SettingsField.TvIp);

    public string Mac
    {
        get => _draft.Input.Mac ?? string.Empty;
        set => _draft.SetMac(value);
    }

    public string? MacError => _draft.ErrorOf(SettingsField.TvMac);

    public bool WakeOnLan
    {
        get => _draft.Tv.WakeOnLan;
        set => _draft.Edit(tv => tv with { WakeOnLan = value });
    }

    public string? WakeHint => _draft.Tv is { WakeOnLan: true, Mac: null } ? Strings.TvMacMissing : null;

    public double BootWaitSeconds
    {
        get => _draft.Tv.BootWait.TotalSeconds;
        set => _draft.Edit(tv => tv with { BootWait = TimeSpan.FromSeconds(value) });
    }

    public string HdmiInputId
    {
        get => _draft.Tv.HdmiInput.ToString(CultureInfo.InvariantCulture);
        set
        {
            if (int.TryParse(value, CultureInfo.InvariantCulture, out var input))
                _draft.Edit(tv => tv with { HdmiInput = input });
        }
    }

    public bool UseSteamLink => _draft.Tv.UseSteamLink;

    public bool UsesHdmi => !UseSteamLink;
}
