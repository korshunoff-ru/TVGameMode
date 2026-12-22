using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TvGameMode.App.ViewModels.Settings;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsSession _session;

    [ObservableProperty]
    private SettingsPage _selectedPage = SettingsPage.PlayOnTv;

    public SettingsViewModel(SettingsSession session, SettingsPages pages)
    {
        _session = session;
        Pages = pages;
        pages.PlayOnTv.ConnectRequested += (_, _) => SelectedPage = SettingsPage.TvConnection;
    }

    public event EventHandler? CloseRequested;

    public SettingsPages Pages { get; }

    public void Open(SettingsPage? page)
    {
        _session.Begin();
        Select(page);
    }

    public void Select(SettingsPage? page) => SelectedPage = page ?? SelectedPage;

    [RelayCommand]
    private void Home() => CloseRequested?.Invoke(this, EventArgs.Empty);
}
