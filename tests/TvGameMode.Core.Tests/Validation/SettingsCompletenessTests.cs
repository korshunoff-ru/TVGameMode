using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Validation;

namespace TvGameMode.Core.Tests.Validation;

public sealed class SettingsCompletenessTests
{
    [Fact]
    public void Fully_configured_settings_are_complete()
    {
        var settings = SettingsFactory.Configured();

        SettingsCompleteness.IsComplete(settings).ShouldBeTrue();
        SettingsCompleteness.FindMissing(settings).ShouldBeEmpty();
    }

    [Fact]
    public void Fresh_settings_miss_everything_in_display_order()
    {
        var missing = SettingsCompleteness.FindMissing(new AppSettings());

        missing.Select(issue => issue.Field).ShouldBe(
        [
            SettingsField.PcMonitor,
            SettingsField.TvMonitor,
            SettingsField.PcAudio,
            SettingsField.TvAudio,
            SettingsField.Combo,
        ]);
    }

    [Fact]
    public void Missing_pc_monitor_points_to_screens_and_audio_tab()
    {
        var settings = SettingsFactory.Configured() with
        {
            Displays = new DisplayAssignment { Tv = SettingsFactory.Monitor("tv-monitor") },
        };

        var issue = SettingsCompleteness.FindMissing(settings).ShouldHaveSingleItem();

        issue.Field.ShouldBe(SettingsField.PcMonitor);
        issue.Tab.ShouldBe(SettingsTab.ScreensAndAudio);
    }

    [Fact]
    public void Combo_of_one_button_counts_as_missing_and_has_no_settings_tab()
    {
        var settings = SettingsFactory.Configured() with { Combo = new Combo(GamepadButtons.A) };

        var issue = SettingsCompleteness.FindMissing(settings).ShouldHaveSingleItem();

        issue.Field.ShouldBe(SettingsField.Combo);
        issue.Tab.ShouldBeNull();
    }

    [Fact]
    public void Missing_audio_of_tv_profile_makes_settings_incomplete()
    {
        var settings = SettingsFactory.Configured() with { TvProfile = new ProfileSettings() };

        SettingsCompleteness.IsComplete(settings).ShouldBeFalse();
        SettingsCompleteness.FindMissing(settings).ShouldHaveSingleItem().Field.ShouldBe(SettingsField.TvAudio);
    }

    [Fact]
    public void Smart_tv_and_steam_are_optional()
    {
        var settings = SettingsFactory.Configured() with { SmartTv = new SmartTvSettings { IsEnabled = false } };

        SettingsCompleteness.IsComplete(settings).ShouldBeTrue();
    }
}
