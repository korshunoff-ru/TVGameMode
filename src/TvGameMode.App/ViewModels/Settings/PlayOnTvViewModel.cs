using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed partial class PlayOnTvViewModel : ObservableObject, ILanguageAware
{
    private readonly CultureCached<IReadOnlyList<ChoiceItem<bool>>> _methods = new(() =>
    [
        new(false, Strings.MethodHdmi),
        new(true, Strings.ValueSteamLink),
    ]);

    private readonly SettingsSession _session;

    public PlayOnTvViewModel(SettingsSession session, DevicesViewModel devices)
    {
        _session = session;
        Devices = devices;
        session.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public event EventHandler? ConnectRequested;

    public DevicesViewModel Devices { get; }

    public IReadOnlyList<ChoiceItem<bool>> Methods => _methods.Value;

    public bool UseSteamLink
    {
        get => _session.Current.SmartTv.UseSteamLink;
        set => _session.Update(settings => settings with { SmartTv = settings.SmartTv with { UseSteamLink = value } });
    }

    public bool UsesHdmi => !UseSteamLink;

    public string MethodHint => UseSteamLink ? Strings.MethodSteamLinkHint : Strings.MethodHdmiHint;

    public bool NeedsConnection => UseSteamLink && !_session.Current.IsTvConnected;

    public bool TurnOffPcMonitor
    {
        get => _session.Current.SmartTv.TurnOffPcMonitor;
        set => _session.Update(settings => settings with { SmartTv = settings.SmartTv with { TurnOffPcMonitor = value } });
    }

    public bool StartSteamIfClosed
    {
        get => _session.Current.Steam.StartIfClosed;
        set => EditSteam(steam => steam with { StartIfClosed = value });
    }

    public bool BigPicture
    {
        get => _session.Current.Steam.BigPicture;
        set => EditSteam(steam => steam with { BigPicture = value });
    }

    public void OnLanguageChanged() => OnPropertyChanged(string.Empty);

    [RelayCommand]
    private void Connect() => ConnectRequested?.Invoke(this, EventArgs.Empty);

    private void EditSteam(Func<SteamSettings, SteamSettings> change) =>
        _session.Update(settings => settings with { Steam = change(settings.Steam) });
}
