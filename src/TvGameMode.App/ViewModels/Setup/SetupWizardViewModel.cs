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

    public SetupWizardViewModel(SettingsSession session, SetupPages pages)
    {
        _session = session;
        Welcome = pages.Welcome;
        Screens = pages.Screens;
        Combo = pages.Combo;
        Connection = pages.Connection;
        Finish = pages.Finish;
        session.Changed += (_, _) => Refresh();
        Screens.PropertyChanged += (_, _) => Refresh();
        Combo.PropertyChanged += (_, _) => Refresh();
        Connection.PropertyChanged += (_, _) => Refresh();
    }

    public event EventHandler? Finished;

    public WelcomeViewModel Welcome { get; }

    public bool IsWelcome { get; private set; }

    public SetupFinishViewModel Finish { get; }

    public bool IsFinish { get; private set; }

    public bool IsStep => !IsWelcome && !IsFinish;

    public SetupScreensViewModel Screens { get; }

    public SetupComboViewModel Combo { get; }

    public TvConnectionViewModel Connection { get; }

    public bool IsNeeded => !SettingsCompleteness.IsComplete(_session.Current);

    public SetupStep Step => Steps[Math.Min(_index, Steps.Count - 1)];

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

    public string ConnectionLead => UseSteamLink ? Strings.WizardConnectLeadSteamLink : HdmiConnectionLead;

    private string HdmiConnectionLead =>
        string.Format(CultureInfo.CurrentCulture, Strings.WizardConnectLeadHdmi, _session.Current.Displays.Tv?.Name ?? Strings.DeviceTv);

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
        IsWelcome = true;
        IsFinish = false;
        Welcome.Enter();
        MoveTo(0);
    }

    public void Close()
    {
        Welcome.Leave();
        Screens.Leave();
        Combo.Leave();
    }

    public void OnLanguageChanged()
    {
        Welcome.Refresh();
        Screens.Refresh();
        Combo.Refresh();
        Finish.Refresh();
    }

    [RelayCommand]
    private void Start()
    {
        Welcome.Leave();
        IsWelcome = false;
        Refresh();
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
        if (!IsLast)
        {
            MoveTo(_index + 1);
            return;
        }

        IsFinish = true;
        Finish.Refresh();
        Refresh();
    }

    [RelayCommand]
    private void Complete() => Finished?.Invoke(this, EventArgs.Empty);

    private void MoveTo(int index)
    {
        _index = index;
        if (Step == SetupStep.Screens)
            Screens.Enter();
        else if (Step == SetupStep.Combo)
            Combo.Enter();
        else if (Step == SetupStep.Connection)
            Connection.SearchWhenNotChosen();

        Refresh();
    }

    private void Refresh()
    {
        OnPropertyChanged(string.Empty);
        BackCommand.NotifyCanExecuteChanged();
        NextCommand.NotifyCanExecuteChanged();
    }
}
