using TvGameMode.Core.Coordination;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class SettingsSaveService(
    SettingsValidator validator,
    IObservableSettingsStore store,
    ModeCoordinator coordinator,
    IAutostartService autostart,
    InstalledPathsFiller installedPaths)
{
    public IReadOnlyList<SettingsIssue> MissingNow => SettingsCompleteness.FindMissing(store.Current);

    public void Begin(SettingsDraftSession session) => session.Begin(installedPaths.Fill(store.Current));

    public async Task<SaveResult> SaveAsync(SettingsDraftSession session, CancellationToken cancellationToken)
    {
        session.Update(TrimTexts);
        var issues = validator.Validate(new SettingsDraft(session.Current, session.Input));
        session.SetIssues(issues);
        if (issues.Count > 0)
            return new SaveResult(SaveOutcome.Invalid);

        var wasConfigured = coordinator.State.IsConfigured;
        await store.UpdateAsync(session.ApplyTo, cancellationToken).ConfigureAwait(false);
        var app = store.Current.App;
        var autostartResult = autostart.Configure(app.Autostart, app.StartMinimized);
        coordinator.RefreshConfiguration();
        return new SaveResult(OutcomeOf(wasConfigured), autostartResult.IsFailed);
    }

    private static AppSettings TrimTexts(AppSettings settings) =>
        settings with { Steam = settings.Steam with { Path = string.IsNullOrWhiteSpace(settings.Steam.Path) ? null : settings.Steam.Path.Trim() } };

    private SaveOutcome OutcomeOf(bool wasConfigured)
    {
        if (!coordinator.State.IsConfigured)
            return SaveOutcome.SavedButIncomplete;

        return wasConfigured ? SaveOutcome.Saved : SaveOutcome.SetupCompleted;
    }
}
