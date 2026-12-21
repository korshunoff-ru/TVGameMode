using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class SetupBannerViewModel : ObservableObject
{
    private const string ListSeparator = ", ";

    private readonly IObservableSettingsStore _settings;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private bool _isVisible;

    [ObservableProperty]
    private string _missingText = string.Empty;

    public SetupBannerViewModel(IObservableSettingsStore settings, IUiContext ui)
    {
        _settings = settings;
        _ui = ui;
        settings.SettingsChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    public event EventHandler<SettingsTab>? OpenSettingsRequested;

    [RelayCommand]
    private void OpenSettings() => OpenSettingsRequested?.Invoke(this, FirstTabWithMissingFields());

    public void Refresh()
    {
        var missing = SettingsCompleteness.FindMissing(_settings.Current);
        IsVisible = missing.Count > 0;
        MissingText = FormatMissing(missing);
    }

    public static string FormatMissing(IReadOnlyList<SettingsIssue> missing) =>
        string.Format(
            CultureInfo.CurrentCulture,
            Strings.DashboardBannerMissing,
            string.Join(ListSeparator, missing.Select(issue => MissingFieldTexts.Of(issue.Field))));

    private SettingsTab FirstTabWithMissingFields() =>
        SettingsCompleteness.FindMissing(_settings.Current).Select(issue => issue.Tab).FirstOrDefault(tab => tab is not null)
        ?? SettingsTab.ScreensAndAudio;
}
