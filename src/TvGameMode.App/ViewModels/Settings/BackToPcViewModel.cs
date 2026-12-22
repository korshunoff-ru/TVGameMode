using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class BackToPcViewModel : ObservableObject, ILanguageAware
{
    private readonly SettingsSession _session;

    public BackToPcViewModel(SettingsSession session, DevicesViewModel devices)
    {
        _session = session;
        Devices = devices;
        session.Changed += (_, _) => OnPropertyChanged(string.Empty);
    }

    public DevicesViewModel Devices { get; }

    public bool UsesHdmi => !_session.Current.SmartTv.UseSteamLink;

    public bool CloseBigPicture
    {
        get => _session.Current.Steam.CloseBigPictureOnPc;
        set => _session.Update(settings => settings with { Steam = settings.Steam with { CloseBigPictureOnPc = value } });
    }

    public bool TurnTvOff
    {
        get => IsTvConnected && _session.Current.SmartTv.TurnOffOnPc;
        set => _session.Update(settings => settings with { SmartTv = settings.SmartTv with { TurnOffOnPc = value } });
    }

    public bool IsTvConnected => _session.Current.IsTvConnected;

    public string? TurnTvOffHint => IsTvConnected ? null : Strings.TurnTvOffNeedsConnection;

    public void OnLanguageChanged() => OnPropertyChanged(string.Empty);
}
