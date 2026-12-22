using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Setup;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Setup;

public sealed partial class SetupWizardViewModel : ObservableObject, ILanguageAware
{
    private readonly SettingsSession _session;
    private int _index;

    public SetupWizardViewModel(SettingsSession session, SetupScreensViewModel screens, SetupComboViewModel combo, TvConnectionViewModel connection)
    {
        _session = session;
        Screens = screens;
        Combo = combo;
        Connection = connection;
        session.Changed += (_, _) => Refresh();
        screens.PropertyChanged += (_, _) => Refresh();
        combo.PropertyChanged += (_, _) => Refresh();
        connection.PropertyChanged += (_, _) => Refresh();
    }

    public event EventHandler? Finished;

    public SetupScreensViewModel Screens { get; }

    public SetupComboViewModel Combo { get; }

    public TvConnectionViewModel Connection { get; }

    public bool IsNeeded => !SettingsCompleteness.IsComplete(_session.Current);

    public SetupStep Step => Steps[_index];

    public string StepText => string.Format(CultureInfo.CurrentCulture, Strings.WizardStep, _index + 1, Steps.Count);

    public bool UseSteamLink
    {
        get => _session.Current.SmartTv.UseSteamLink;
        set => _session.Update(settings => settings with { SmartTv = settings.SmartTv with { UseSteamLink = value } });
    }

    public bool UseHdmi
    {
        get => !UseSteamLink;
        set => UseSteamLink = !value;
    }

    public string ConnectionTitle => UseSteamLink ? Strings.WizardConnectTitleSteamLink : Strings.WizardConnectTitleHdmi;

    public string ConnectionLead => UseSteamLink ? Strings.WizardConnectLeadSteamLink : Strings.WizardConnectLeadHdmi;

    public bool ChoosesHdmiInput => UseHdmi && Connection.IsConnected;

    public bool CanGoBack => _index > 0;

    public bool IsSkipping => Step == SetupStep.Connection && !Connection.IsConnected;

    public string NextText =>
        (IsSkipping, IsLast) switch
        {
            (true, true) => Strings.WizardSkip,
            (true, false) => Strings.WizardConnectLater,
            (false, true) => Strings.WizardDone,
            _ => Strings.WizardNext,
        };

    private IReadOnlyList<SetupStep> Steps => SetupSteps.For(UseSteamLink);

    private bool IsLast => _index == Steps.Count - 1;

    private bool CanGoNext =>
        Step switch
        {
            SetupStep.Screens => Screens.IsReady,
            SetupStep.Combo => Combo.IsReady,
            _ => true,
        };

    public void Open()
    {
        _session.Begin();
        MoveTo(0);
    }

    public void Close()
    {
        Screens.Leave();
        Combo.Leave();
    }

    public void OnLanguageChanged()
    {
        Screens.Refresh();
        Combo.Refresh();
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        Close();
        MoveTo(_index - 1);
    }

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void Next()
    {
        Close();
        if (IsLast)
            Finished?.Invoke(this, EventArgs.Empty);
        else
            MoveTo(_index + 1);
    }

    private void MoveTo(int index)
    {
        _index = index;
        if (Step == SetupStep.Screens)
            Screens.Enter();
        else if (Step == SetupStep.Combo)
            Combo.Enter();

        Refresh();
    }

    private void Refresh()
    {
        OnPropertyChanged(string.Empty);
        BackCommand.NotifyCanExecuteChanged();
        NextCommand.NotifyCanExecuteChanged();
    }
}
