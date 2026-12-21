using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvTestsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public TvTestsViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private Task WakeAsync() => _fixture.SmartTv.Tests.TestWakeCommand.ExecuteAsync(null);

    private Task HdmiAsync() => _fixture.SmartTv.Tests.TestHdmiCommand.ExecuteAsync(null);

    private Core.Tests.Support.SwitchFixture Switch => _fixture.Coordinator.Switch;

    [Fact]
    public async Task Wake_test_sends_the_magic_packet_and_waits_for_the_draft_boot_time()
    {
        Switch.Reachability.BecomesReachableWhileWaiting = true;
        _fixture.SmartTv.Mac = "11:22:33:44:55:66";
        _fixture.SmartTv.BootWaitSeconds = 8;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBe([SettingsFactory.Mac("11:22:33:44:55:66")]);
        Switch.Reachability.Waited.ShouldBe([TimeSpan.FromSeconds(8)]);
        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Success);
    }

    [Fact]
    public async Task Wake_test_reports_failure_when_the_tv_does_not_answer()
    {
        Switch.Reachability.BecomesReachableWhileWaiting = false;

        await WakeAsync();

        var toast = _fixture.Toasts.Toasts.Single();
        toast.Kind.ShouldBe(ToastKind.Error);
        toast.Title.ShouldBe(Strings.ToastWakeFailedTitle);
    }

    [Fact]
    public async Task Wake_test_needs_a_mac_even_when_wake_on_lan_is_off()
    {
        _fixture.SmartTv.WakeOnLan = false;
        _fixture.SmartTv.Mac = string.Empty;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBeEmpty();
        _fixture.SmartTv.MacError.ShouldBe(Strings.ErrorTvMac);
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastMacInvalidTitle);
    }

    [Fact]
    public async Task Wake_test_without_a_valid_ip_does_not_send_anything()
    {
        _fixture.SmartTv.Ip = string.Empty;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBeEmpty();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastIpMissingTitle);
    }

    [Fact]
    public async Task Hdmi_test_requires_pairing_first()
    {
        await HdmiAsync();

        Switch.Tv.InputSwitcher.Switched.ShouldBeEmpty();
        var toast = _fixture.Toasts.Toasts.Single();
        toast.Kind.ShouldBe(ToastKind.Warning);
        toast.Title.ShouldBe(Strings.ToastHdmiNeedsPairingTitle);
    }

    [Fact]
    public async Task Hdmi_test_switches_to_the_input_chosen_in_the_unsaved_draft()
    {
        await StorePairingAsync();
        _fixture.SmartTv.HdmiInputId = "3";

        await HdmiAsync();

        Switch.Tv.InputSwitcher.Switched.ShouldBe([3]);
        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Success);
        _fixture.Coordinator.Store.Current.SmartTv.HdmiInput.ShouldBe(2);
    }

    [Fact]
    public async Task Hdmi_test_shows_an_error_when_the_tv_rejects_the_command()
    {
        await StorePairingAsync();
        Switch.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.TvInputSwitchFailed));

        await HdmiAsync();

        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Error);
    }

    [Fact]
    public async Task Hdmi_test_shows_a_warning_when_the_model_has_no_direct_input()
    {
        await StorePairingAsync();
        Switch.Tv.InputSwitcher.Result = StepResult.Warning(new StepFailure(FailureKind.TvDirectInputUnsupported));

        await HdmiAsync();

        var toast = _fixture.Toasts.Toasts.Single();
        toast.Kind.ShouldBe(ToastKind.Warning);
        toast.Title.ShouldBe(Strings.ToastDirectInputUnsupportedTitle);
    }

    private Task StorePairingAsync() =>
        _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with
            {
                Pairings = settings.Pairings.SetItem(new PairingKey(TvPlatform.Webos, SettingsFactory.Ip("192.168.1.42")), new Secret("key")),
            },
            CancellationToken.None);
}
