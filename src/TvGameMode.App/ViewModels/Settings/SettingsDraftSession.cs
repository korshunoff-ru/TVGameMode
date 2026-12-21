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
        _original = original;
        Current = original;
        Input = InputOf(original.SmartTv);
        Issues = [];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Update(Func<AppSettings, AppSettings> change)
    {
        var next = change(Current);
        if (next == Current)
            return;

        Current = next;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void SetIssues(IReadOnlyList<SettingsIssue> issues)
    {
        Issues = issues;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public AppSettings ApplyTo(AppSettings live) =>
        Current with { Combo = live.Combo, Pairings = live.Pairings, LastMode = live.LastMode };

    private static SmartTvInput InputOf(SmartTvSettings tv) =>
        new()
        {
            Ip = tv.Ip?.Value,
            Mac = tv.Mac?.Value,
            AdbConnectPort = tv.Adb.ConnectPort.Value.ToString(CultureInfo.InvariantCulture),
        };

    private AppSettings KeepSavedImmediately(AppSettings settings) =>
        settings with { Combo = _original.Combo, Pairings = _original.Pairings, LastMode = _original.LastMode };
}
