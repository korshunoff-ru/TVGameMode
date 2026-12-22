using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Setup;

namespace TvGameMode.App.ViewModels.Setup;

public sealed class SetupScreensViewModel : ObservableObject
{
    private readonly SettingsSession _session;
    private readonly DeviceCatalog _catalog;
    private bool _isActive;
    private bool _isMatched;

    public SetupScreensViewModel(SettingsSession session, DeviceCatalog catalog, DevicesViewModel devices)
    {
        _session = session;
        _catalog = catalog;
        Devices = devices;
        catalog.Changed += (_, _) => Match();
        session.Changed += (_, _) => Refresh();
    }

    public DevicesViewModel Devices { get; }

    public string Title => _isMatched ? Strings.WizardScreensTitle : Strings.WizardScreensChooseTitle;

    public string Lead => _isMatched ? Strings.WizardScreensLead : Strings.WizardScreensChooseLead;

    public bool IsReady =>
        _session.Current is { Displays: { Pc: not null, Tv: not null }, PcProfile.Audio: not null, TvProfile.Audio: not null };

    public void Enter()
    {
        _isActive = true;
        Match();
    }

    public void Leave() => _isActive = false;

    public void Refresh() => OnPropertyChanged(string.Empty);

    private void Match()
    {
        if (!_isActive)
            return;

        var devices = new ConnectedDevices(_catalog.Monitors, _catalog.Endpoints);
        _session.Update(settings => DeviceMatcher.FillMissing(settings, devices));
        _isMatched = IsReady;
        Refresh();
    }
}
