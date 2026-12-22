using System.Globalization;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class SettingsSession
{
    private readonly IObservableSettingsStore _store;
    private readonly SettingsSaver _saver;
    private readonly SettingsValidator _validator;
    private int _pendingSaves;

    public SettingsSession(IObservableSettingsStore store, SettingsSaver saver, SettingsValidator validator, IUiContext ui)
    {
        _store = store;
        _saver = saver;
        _validator = validator;
        Current = ShellConsistency.Apply(store.Current);
        Input = InputOf(Current.SmartTv);
        store.SettingsChanged += (_, _) => ui.Post(Synchronize);
    }

    public event EventHandler? Changed;

    public AppSettings Current { get; private set; }

    public SmartTvInput Input { get; private set; }

    public IReadOnlyList<SettingsIssue> Issues { get; private set; } = [];

    public Task LastSaving { get; private set; } = Task.CompletedTask;

    public void Begin()
    {
        Current = ShellConsistency.Apply(_store.Current);
        Input = InputOf(Current.SmartTv);
        Issues = [];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Update(Func<AppSettings, AppSettings> change)
    {
        var next = Consistent(Current);
        if (next == Current)
            return;

        Current = next;
        Changed?.Invoke(this, EventArgs.Empty);
        LastSaving = SaveAsync(Consistent);

        AppSettings Consistent(AppSettings settings) => ShellConsistency.Apply(change(settings));
    }

    public void UpdateInput(Func<SmartTvInput, SmartTvInput> change)
    {
        var next = change(Input);
        if (next == Input)
            return;

        Input = next;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public IReadOnlyList<SettingsIssue> Check(AppSettings candidate, IReadOnlySet<SettingsField> scope)
    {
        var found = _validator.Validate(new SettingsDraft(candidate, Input)).Where(issue => scope.Contains(issue.Field)).ToList();
        ReplaceIssues(scope, found);
        return found;
    }

    public void ReplaceIssues(IReadOnlySet<SettingsField> scope, IReadOnlyList<SettingsIssue> found)
    {
        Issues = [.. Issues.Where(issue => !scope.Contains(issue.Field)), .. found];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public string? ErrorOf(SettingsField field) =>
        Issues.FirstOrDefault(issue => issue.Field == field) is { } found ? SettingsErrorTexts.Of(found) : null;

    private static SmartTvInput InputOf(SmartTvSettings tv) =>
        new()
        {
            Ip = tv.Ip?.Value,
            Mac = tv.Mac?.Value,
            AdbConnectPort = tv.Adb.ConnectPort.Value.ToString(CultureInfo.InvariantCulture),
        };

    private async Task SaveAsync(Func<AppSettings, AppSettings> change)
    {
        _pendingSaves++;
        try
        {
            await _saver.SaveAsync(change, CancellationToken.None);
        }
        finally
        {
            _pendingSaves--;
        }

        Synchronize();
    }

    private void Synchronize()
    {
        var saved = ShellConsistency.Apply(_store.Current);
        if (_pendingSaves > 0 || saved == Current)
            return;

        var previousTv = Current.SmartTv;
        Current = saved;
        if (saved.SmartTv != previousTv)
            Input = InputOf(saved.SmartTv) with { AdbPairPort = Input.AdbPairPort, AdbPairingCode = Input.AdbPairingCode };

        Changed?.Invoke(this, EventArgs.Empty);
    }
}
