using System.Globalization;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class SettingsDraftSession
{
    private AppSettings _original = new();

    public event EventHandler? Changed;

    public AppSettings Current { get; private set; } = new();

    public SmartTvInput Input { get; private set; } = new();

    public IReadOnlyList<SettingsIssue> Issues { get; private set; } = [];

    public bool IsDirty => KeepSavedImmediately(Current) != _original;

    public void Begin(AppSettings original)
    {
        _original = ConsistentShell(original);
        Current = _original;
        Input = InputOf(original.SmartTv);
        Issues = [];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Update(Func<AppSettings, AppSettings> change) => Update(change, input => input);

    public void UpdateInput(Func<SmartTvInput, SmartTvInput> changeInput) => Update(settings => settings, changeInput);

    public void Update(Func<AppSettings, AppSettings> change, Func<SmartTvInput, SmartTvInput> changeInput)
    {
        var next = ConsistentShell(change(Current));
        var nextInput = changeInput(Input);
        if (next == Current && nextInput == Input)
            return;

        Current = next;
        Input = nextInput;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SetIssues(IReadOnlyList<SettingsIssue> issues)
    {
        Issues = issues;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void ReplaceIssues(IReadOnlySet<SettingsField> scope, IReadOnlyList<SettingsIssue> found) =>
        SetIssues([.. Issues.Where(issue => !scope.Contains(issue.Field)), .. found]);

    public void ClearIssue(SettingsField field)
    {
        if (Issues.Any(issue => issue.Field == field))
            SetIssues([.. Issues.Where(issue => issue.Field != field)]);
    }

    public string? ErrorOf(SettingsField field) =>
        Issues.FirstOrDefault(issue => issue.Field == field) is { } found ? SettingsErrorTexts.Of(found) : null;

    public AppSettings ApplyTo(AppSettings live) =>
        Current with
        {
            Combo = live.Combo,
            Pairings = live.Pairings,
            LastMode = live.LastMode,
            PreviousTvSource = live.PreviousTvSource,
        };

    private static AppSettings ConsistentShell(AppSettings settings) =>
        settings with { App = settings.App with { CloseToTray = settings.App.CloseToTray && settings.App.TrayIcon } };

    private static SmartTvInput InputOf(SmartTvSettings tv) =>
        new()
        {
            Ip = tv.Ip?.Value,
            Mac = tv.Mac?.Value,
            AdbConnectPort = tv.Adb.ConnectPort.Value.ToString(CultureInfo.InvariantCulture),
        };

    private AppSettings KeepSavedImmediately(AppSettings settings) =>
        settings with
        {
            Combo = _original.Combo,
            Pairings = _original.Pairings,
            LastMode = _original.LastMode,
            PreviousTvSource = _original.PreviousTvSource,
        };
}
