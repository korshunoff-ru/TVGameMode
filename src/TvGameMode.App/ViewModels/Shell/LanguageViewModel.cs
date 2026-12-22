using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class LanguageViewModel(LanguageCatalog catalog, IObservableSettingsStore store, IAppRestarter restarter) : ObservableObject
{
    public IReadOnlyList<DeviceOption> Options { get; } =
    [
        new DeviceOption(Defaults.Language, Strings.LanguageSystem, Icon: DeviceIcon.Globe),
        .. catalog.Options.Select(option => new DeviceOption(option.Code, option.Name, Icon: DeviceIcon.Globe)),
    ];

    public string SelectedId
    {
        get => Options.Any(option => option.Id == store.Current.App.Language) ? store.Current.App.Language : Defaults.Language;
        set
        {
            if (value is not null && value != SelectedId)
                ChangeCommand.Execute(value);
        }
    }

    [RelayCommand]
    private async Task ChangeAsync(string language, CancellationToken cancellationToken)
    {
        await store.UpdateAsync(settings => settings with { App = settings.App with { Language = language } }, cancellationToken);
        await restarter.RestartAsync(cancellationToken);
    }
}
