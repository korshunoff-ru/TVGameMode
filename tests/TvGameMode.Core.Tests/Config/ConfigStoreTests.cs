using System.Collections.Immutable;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Config;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Config;

public sealed class ConfigStoreTests : IDisposable
{
    private readonly TempDirectory _directory = new();
    private readonly FakeSecretProtector _protector = new();
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 12, 21, 10, 15, 30, TimeSpan.Zero));
    private readonly ConfigPaths _paths;

    public ConfigStoreTests() => _paths = new ConfigPaths(_directory.Path);

    public void Dispose() => _directory.Dispose();

    [Fact]
    public async Task First_run_returns_defaults_and_creates_no_files()
    {
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.FirstRun);
        result.Settings.Combo.IsAssigned.ShouldBeFalse();
        File.Exists(_paths.Config).ShouldBeFalse();
    }

    [Fact]
    public async Task Saved_settings_are_read_back_unchanged()
    {
        var original = SampleSettings();
        using (var writer = CreateStore())
            await writer.SaveAsync(original, CancellationToken.None);

        using var reader = CreateStore();
        var result = await reader.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.Loaded);
        AssertSampleSettings(result.Settings);
    }

    [Fact]
    public async Task Written_file_uses_the_documented_json_names()
    {
        using var store = CreateStore();

        await store.SaveAsync(SampleSettings(), CancellationToken.None);

        var text = await File.ReadAllTextAsync(_paths.Config);
        text.ShouldContain("\"schemaVersion\": 2");
        text.ShouldContain("\"lastMode\": \"tv\"");
        text.ShouldContain("\"topology\": \"external\"");
        text.ShouldContain("\"platform\": \"webos\"");
        text.ShouldContain("\"resolution\": \"3840x2160\"");
        text.ShouldContain("\"path\":");
    }

    [Fact]
    public async Task Pairing_secret_is_not_stored_in_plain_text()
    {
        using var store = CreateStore();

        await store.SaveAsync(SampleSettings(), CancellationToken.None);

        var text = await File.ReadAllTextAsync(_paths.Config);
        text.ShouldNotContain(SecretValue);
        text.ShouldContain("\"secrets\": \"protected:");
    }

    [Fact]
    public async Task Undecryptable_secrets_are_reset_but_settings_survive()
    {
        using (var writer = CreateStore())
            await writer.SaveAsync(SampleSettings(), CancellationToken.None);
        _protector.ShouldFailToUnprotect = true;

        using var reader = CreateStore();
        var result = await reader.LoadAsync(CancellationToken.None);

        result.WereSecretsReset.ShouldBeTrue();
        result.Settings.Pairings.ShouldBeEmpty();
        result.Settings.Combo.IsAssigned.ShouldBeTrue();
    }

    [Fact]
    public async Task Second_save_keeps_previous_version_as_backup()
    {
        using var store = CreateStore();
        await store.SaveAsync(SampleSettings(), CancellationToken.None);

        await store.SaveAsync(SampleSettings() with { LastMode = Mode.Pc }, CancellationToken.None);

        (await File.ReadAllTextAsync(_paths.Backup)).ShouldContain("\"lastMode\": \"tv\"");
        (await File.ReadAllTextAsync(_paths.Config)).ShouldContain("\"lastMode\": \"pc\"");
        File.Exists(_paths.Temp).ShouldBeFalse();
    }

    [Fact]
    public async Task Corrupt_config_is_restored_from_backup()
    {
        using (var writer = CreateStore())
        {
            await writer.SaveAsync(SampleSettings(), CancellationToken.None);
            await writer.SaveAsync(SampleSettings(), CancellationToken.None);
        }

        await File.WriteAllTextAsync(_paths.Config, "{ not json");

        using var reader = CreateStore();
        var result = await reader.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.RestoredFromBackup);
        AssertSampleSettings(result.Settings);
        (await File.ReadAllTextAsync(_paths.Config)).ShouldContain("schemaVersion");
        File.Exists(_paths.BrokenAt(_time.GetUtcNow())).ShouldBeTrue();
    }

    [Fact]
    public async Task Corrupt_config_and_backup_start_fresh_and_keep_broken_file()
    {
        await File.WriteAllTextAsync(_paths.Config, "{ not json");
        await File.WriteAllTextAsync(_paths.Backup, "[1, 2");
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.ResetAfterCorruption);
        result.Settings.Combo.IsAssigned.ShouldBeFalse();
        File.Exists(_paths.Config).ShouldBeFalse();
        (await File.ReadAllTextAsync(_paths.BrokenAt(_time.GetUtcNow()))).ShouldBe("{ not json");
    }

    [Fact]
    public async Task Config_with_wrong_value_type_is_treated_as_corrupt()
    {
        await File.WriteAllTextAsync(_paths.Config, """{ "profiles": { "tv": { "topology": "sideways" } } }""");
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.ResetAfterCorruption);
    }

    [Fact]
    public async Task Missing_config_with_valid_backup_is_restored()
    {
        using (var writer = CreateStore())
        {
            await writer.SaveAsync(SampleSettings(), CancellationToken.None);
            await writer.SaveAsync(SampleSettings(), CancellationToken.None);
        }

        File.Delete(_paths.Config);
        using var reader = CreateStore();

        var result = await reader.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.RestoredFromBackup);
        File.Exists(_paths.Config).ShouldBeTrue();
    }

    [Fact]
    public async Task Unknown_fields_survive_load_and_save()
    {
        await File.WriteAllTextAsync(
            _paths.Config,
            """{ "schemaVersion": 2, "futureFeature": { "level": 7 }, "app": { "newFlag": true } }""");
        using var store = CreateStore();
        var loaded = await store.LoadAsync(CancellationToken.None);

        await store.SaveAsync(loaded.Settings, CancellationToken.None);

        var text = await File.ReadAllTextAsync(_paths.Config);
        text.ShouldContain("\"futureFeature\"");
        text.ShouldContain("\"level\": 7");
        text.ShouldContain("\"newFlag\": true");
    }

    [Fact]
    public async Task Old_schema_is_migrated_before_reading()
    {
        await File.WriteAllTextAsync(_paths.Config, """{ "schemaVersion": 1, "lastModeOld": "tv" }""");
        using var store = CreateStore(new RenameFieldMigration(1, "lastModeOld", "lastMode"));

        var result = await store.LoadAsync(CancellationToken.None);

        result.Settings.LastMode.ShouldBe(Mode.Tv);
    }

    [Fact]
    public async Task Missing_sections_fall_back_to_defaults()
    {
        await File.WriteAllTextAsync(_paths.Config, """{ "schemaVersion": 2 }""");
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Outcome.ShouldBe(ConfigLoadOutcome.Loaded);
        result.Settings.TvProfile.Topology.ShouldBe(Topology.External);
        result.Settings.PcProfile.Topology.ShouldBe(Topology.Internal);
        result.Settings.App.HoldTime.ShouldBe(TimeSpan.FromSeconds(0.5));
        result.Settings.App.Language.ShouldBe("system");
    }

    [Fact]
    public async Task Blank_language_in_the_config_means_the_system_language()
    {
        await File.WriteAllTextAsync(_paths.Config, """{ "app": { "language": "  " } }""");
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Settings.App.Language.ShouldBe("system");
    }

    [Fact]
    public async Task Invalid_values_inside_known_fields_fall_back_to_defaults()
    {
        await File.WriteAllTextAsync(
            _paths.Config,
            """{ "smartTv": { "ip": "999.1.1.1", "bootWaitSec": -4, "adb": { "connectPort": 0 } }, "combo": ["LB", "Nope"] }""");
        using var store = CreateStore();

        var result = await store.LoadAsync(CancellationToken.None);

        result.Settings.SmartTv.Ip.ShouldBeNull();
        result.Settings.SmartTv.BootWait.ShouldBe(TimeSpan.FromSeconds(5));
        result.Settings.SmartTv.Adb.ConnectPort.Value.ShouldBe(5555);
        result.Settings.Combo.Buttons.ShouldBe(GamepadButtons.LB);
    }

    private const string SecretValue = "super-secret-client-key";
    private const string AdbExecutablePath = @"C:\Tools\platform-tools\adb.exe";

    private ConfigStore CreateStore(params IConfigMigration[] migrations) =>
        new(
            new ConfigFiles(_paths, _time, NullLogger<ConfigFiles>.Instance),
            new ConfigCodec(new ConfigMigrator(migrations), _protector),
            NullLogger<ConfigStore>.Instance);

    private static AppSettings SampleSettings()
    {
        var volume = SettingsFactory.VolumeLevel(55);
        var resolution = SettingsFactory.Resolution("3840x2160");
        var ip = SettingsFactory.Ip("192.168.1.42");
        var mac = SettingsFactory.Mac("a4-7e-39-1b-c2-08");
        var pairing = new PairingKey(TvPlatform.Webos, ip);
        return SettingsFactory.Configured() with
        {
            LastMode = Mode.Tv,
            App = SettingsFactory.Configured().App with { Language = "en" },
            TvProfile = SettingsFactory.Configured().TvProfile with
            {
                Resolution = resolution,
                RefreshHz = 120,
                Hdr = HdrSetting.On,
                Volume = volume,
                DisplayDelay = TimeSpan.FromSeconds(2.5),
            },
            SmartTv = new SmartTvSettings
            {
                IsEnabled = true,
                Ip = ip,
                Mac = mac,
                Name = "LG OLED C3",
                HdmiInput = 2,
                Adb = new AdbSettings { Path = AdbExecutablePath },
            },
            Pairings = ImmutableDictionary<PairingKey, Secret>.Empty.Add(pairing, new Secret(SecretValue)),
        };
    }

    private static void AssertSampleSettings(AppSettings settings)
    {
        settings.LastMode.ShouldBe(Mode.Tv);
        settings.App.Language.ShouldBe("en");
        settings.Displays.Pc!.Id.Value.ShouldBe("pc-monitor");
        settings.Displays.Tv!.Id.Value.ShouldBe("tv-monitor");
        settings.PcProfile.Audio!.Id.Value.ShouldBe("pc-audio");
        settings.TvProfile.Audio!.Id.Value.ShouldBe("tv-audio");
        settings.TvProfile.Resolution!.Value.ToString().ShouldBe("3840x2160");
        settings.TvProfile.RefreshHz.ShouldBe(120);
        settings.TvProfile.Hdr.ShouldBe(HdrSetting.On);
        settings.TvProfile.Volume.ShouldBeOfType<VolumeSetting.Level>().Percent.ShouldBe(55);
        settings.TvProfile.DisplayDelay.ShouldBe(TimeSpan.FromSeconds(2.5));
        settings.PcProfile.Volume.ShouldBeOfType<VolumeSetting.Unchanged>();
        settings.Combo.Buttons.ShouldBe(GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start);
        settings.SmartTv.Mac!.Value.Value.ShouldBe("A4:7E:39:1B:C2:08");
        settings.SmartTv.HdmiInput.ShouldBe(2);
        settings.SmartTv.Adb.Path.ShouldBe(AdbExecutablePath);
        settings.Pairings.Values.ShouldHaveSingleItem().Value.ShouldBe(SecretValue);
    }
}
