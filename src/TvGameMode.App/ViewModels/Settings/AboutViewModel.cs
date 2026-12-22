using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;

namespace TvGameMode.App.ViewModels.Settings;

public sealed partial class AboutViewModel(AppInfo app, ILinkOpener links) : ObservableObject, ILanguageAware
{
    public string VersionText => string.Format(CultureInfo.CurrentCulture, Strings.AppVersion, app.Version);

    public void OnLanguageChanged() => OnPropertyChanged(nameof(VersionText));

    [RelayCommand]
    private void OpenProject() => links.Open(AppInfo.ProjectAddress);
}
