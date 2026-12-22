using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class LanguageViewModel(
    LanguageCatalog catalog,
    LanguageResolver resolver,
    LanguageSwitcher switcher,
    IObservableSettingsStore store) : ObservableObject
{
    public IReadOnlyList<DeviceOption> Options { get; } =
        [.. catalog.Options.Select(option => new DeviceOption(option.Code, option.Name, Icon: DeviceIcon.Globe))];

    public string SelectedId
    {
        get => resolver.Resolve(store.Current.App.Language).Name;
        set
        {
            if (value is not null && value != SelectedId)
                ChangeCommand.Execute(value);
        }
    }

    public string SelectedCode => SelectedId.ToUpperInvariant();

    [RelayCommand]
    private async Task ChangeAsync(string language, CancellationToken cancellationToken)
    {
        await switcher.SwitchAsync(language, cancellationToken);
        OnPropertyChanged(nameof(SelectedId));
        OnPropertyChanged(nameof(SelectedCode));
    }
}
