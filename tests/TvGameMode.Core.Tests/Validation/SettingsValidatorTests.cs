using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Validation;

namespace TvGameMode.Core.Tests.Validation;

public sealed class SettingsValidatorTests
{
    private const string SteamPath = @"C:\Steam\steam.exe";
    private const string AdbExecutable = @"C:\Tools\platform-tools\adb.exe";

    private readonly SettingsValidator _validator;

    public SettingsValidatorTests()
    {
        var files = new FakeFileProbe(SteamPath, AdbExecutable);
        _validator = new SettingsValidator(
        [
            new DisplayConflictRule(),
            new SmartTvAddressRule(),
            new AdbPairingRule(),
            new AdbPathRule(files),
            new SteamPathRule(files),
        ]);
    }

    [Fact]
    public void Default_configured_settings_have_no_issues() =>
        Validate(SettingsFactory.Configured(), new SmartTvInput()).ShouldBeEmpty();

    [Fact]
    public void Same_monitor_in_both_roles_is_a_conflict_on_tv_monitor()
    {
        var settings = SettingsFactory.Configured() with
        {
            Displays = new DisplayAssignment
            {
                Pc = SettingsFactory.Monitor("same"),
                Tv = SettingsFactory.Monitor("same"),
            },
        };

        var issue = Validate(settings, new SmartTvInput()).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.TvMonitor, SettingsIssueKind.Conflict));
    }

    [Fact]
    public void Disabled_smart_tv_ignores_address_input() =>
        Validate(SettingsFactory.Configured(), new SmartTvInput { Ip = "garbage", Mac = "garbage" }).ShouldBeEmpty();

    [Theory]
    [InlineData(null, SettingsIssueKind.Missing)]
    [InlineData("  ", SettingsIssueKind.Missing)]
    [InlineData("300.1.1.1", SettingsIssueKind.Invalid)]
    public void Enabled_smart_tv_requires_valid_ip(string? ip, SettingsIssueKind kind)
    {
        var input = new SmartTvInput { Ip = ip, Mac = "A4:7E:39:1B:C2:08" };

        var issue = Validate(EnabledTv(), input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.TvIp, kind));
        issue.Tab.ShouldBe(SettingsTab.SmartTv);
    }

    [Fact]
    public void Mac_is_required_when_wake_on_lan_is_on()
    {
        var input = new SmartTvInput { Ip = "192.168.1.42" };

        var issue = Validate(EnabledTv(), input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.TvMac, SettingsIssueKind.Missing));
    }

    [Fact]
    public void Mac_is_optional_when_wake_on_lan_is_off()
    {
        var settings = EnabledTv(wakeOnLan: false);

        Validate(settings, new SmartTvInput { Ip = "192.168.1.42" }).ShouldBeEmpty();
    }

    [Fact]
    public void Malformed_mac_is_invalid_even_without_wake_on_lan()
    {
        var settings = EnabledTv(wakeOnLan: false);
        var input = new SmartTvInput { Ip = "192.168.1.42", Mac = "A4:7E:39" };

        var issue = Validate(settings, input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.TvMac, SettingsIssueKind.Invalid));
    }

    [Fact]
    public void Mac_with_dashes_is_accepted()
    {
        var input = new SmartTvInput { Ip = "192.168.1.42", Mac = "a4-7e-39-1b-c2-08" };

        Validate(EnabledTv(), input).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("0", SettingsIssueKind.Invalid)]
    [InlineData("65536", SettingsIssueKind.Invalid)]
    [InlineData("55a5", SettingsIssueKind.Invalid)]
    [InlineData("", SettingsIssueKind.Missing)]
    public void Adb_connect_port_must_be_in_range(string port, SettingsIssueKind kind)
    {
        var input = AdbInput() with { AdbConnectPort = port };

        var issue = Validate(EnabledTv(TvPlatform.Android), input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.AdbConnectPort, kind));
    }

    [Fact]
    public void Adb_code_requires_pair_port()
    {
        var input = AdbInput() with { AdbPairingCode = "123456", AdbPairPort = "" };

        var issue = Validate(EnabledTv(TvPlatform.Android), input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.AdbPairPort, SettingsIssueKind.Missing));
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12345a")]
    public void Adb_code_must_be_exactly_six_digits(string code)
    {
        var input = AdbInput() with { AdbPairingCode = code, AdbPairPort = "37123" };

        var issue = Validate(EnabledTv(TvPlatform.Android), input).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.AdbPairingCode, SettingsIssueKind.Invalid));
    }

    [Fact]
    public void Adb_without_code_needs_no_pair_port() =>
        Validate(EnabledTv(TvPlatform.Android), AdbInput()).ShouldBeEmpty();

    [Fact]
    public void Adb_rules_do_not_apply_to_other_platforms() =>
        Validate(EnabledTv(), new SmartTvInput { Ip = "192.168.1.42", Mac = "A4:7E:39:1B:C2:08", AdbConnectPort = "0" })
            .ShouldBeEmpty();

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData(AdbExecutable)]
    public void Empty_or_existing_adb_path_is_allowed(string? path) =>
        Validate(EnabledTv(TvPlatform.Android, path), AdbInput()).ShouldBeEmpty();

    [Fact]
    public void Missing_adb_executable_is_invalid_on_smart_tv_tab()
    {
        var issue = Validate(EnabledTv(TvPlatform.Android, @"C:\Tools\missing\adb.exe"), AdbInput()).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.AdbPath, SettingsIssueKind.Invalid));
        issue.Tab.ShouldBe(SettingsTab.SmartTv);
    }

    [Fact]
    public void Adb_path_is_ignored_for_other_platforms_and_when_smart_tv_is_off()
    {
        var missing = @"C:\Tools\missing\adb.exe";

        Validate(EnabledTv(TvPlatform.Webos, missing), new SmartTvInput { Ip = "192.168.1.42", Mac = "A4:7E:39:1B:C2:08" }).ShouldBeEmpty();
        Validate(EnabledTv(TvPlatform.Android, missing, isEnabled: false), new SmartTvInput()).ShouldBeEmpty();
    }

    [Fact]
    public void Empty_steam_path_is_allowed() =>
        Validate(WithSteamPath(null), new SmartTvInput()).ShouldBeEmpty();

    [Fact]
    public void Existing_steam_executable_is_allowed() =>
        Validate(WithSteamPath(SteamPath), new SmartTvInput()).ShouldBeEmpty();

    [Theory]
    [InlineData(@"C:\Steam\missing\steam.exe")]
    [InlineData(@"C:\Steam\other.exe")]
    public void Missing_or_wrong_steam_file_is_invalid_on_general_tab(string path)
    {
        var issue = Validate(WithSteamPath(path), new SmartTvInput()).ShouldHaveSingleItem();

        issue.ShouldBe(new SettingsIssue(SettingsField.SteamPath, SettingsIssueKind.Invalid));
        issue.Tab.ShouldBe(SettingsTab.General);
    }

    private static SmartTvInput AdbInput() =>
        new() { Ip = "192.168.1.42", Mac = "A4:7E:39:1B:C2:08", AdbConnectPort = "5555" };

    private static AppSettings EnabledTv(TvPlatform platform = TvPlatform.Webos, bool wakeOnLan = true) =>
        EnabledTv(platform, null, wakeOnLan);

    private static AppSettings EnabledTv(TvPlatform platform, string? adbPath, bool wakeOnLan = true, bool isEnabled = true) =>
        SettingsFactory.Configured() with
        {
            SmartTv = new SmartTvSettings
            {
                IsEnabled = isEnabled,
                Platform = platform,
                WakeOnLan = wakeOnLan,
                Adb = new AdbSettings { Path = adbPath },
            },
        };

    private static AppSettings WithSteamPath(string? path) =>
        SettingsFactory.Configured() with { Steam = new SteamSettings { Path = path } };

    private IReadOnlyList<SettingsIssue> Validate(AppSettings settings, SmartTvInput input) =>
        _validator.Validate(new SettingsDraft(settings, input));
}
