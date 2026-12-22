using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvTestsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public TvTestsViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private Task WakeAsync() => _fixture.TvConnection.Tests.TestWakeCommand.ExecuteAsync(null);

    private Task HdmiAsync() => _fixture.TvConnection.Tests.TestHdmiCommand.ExecuteAsync(null);

    private Core.Tests.Support.SwitchFixture Switch => _fixture.Coordinator.Switch;

    [Fact]
    public async Task Wake_test_sends_the_magic_packet_and_waits_for_the_boot_time()
    {
        Switch.Reachability.BecomesReachableWhileWaiting = true;
        _fixture.SmartTv.Mac = "11:22:33:44:55:66";
        _fixture.SmartTv.BootWaitSeconds = 8;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBe([SettingsFactory.Mac("11:22:33:44:55:66")]);
        Switch.Reachability.Waited.ShouldBe([TimeSpan.FromSeconds(8)]);
        _fixture.TvConnection.Tests.Status.Tone.ShouldBe(RowTone.Success);
    }

    [Fact]
    public async Task Wake_test_reports_failure_when_the_tv_does_not_answer()
    {
        Switch.Reachability.BecomesReachableWhileWaiting = false;

        await WakeAsync();

        _fixture.TvConnection.Tests.Status.ShouldBe(new RowStatus(Strings.ToastWakeFailedBody, RowTone.Error));
    }

    [Fact]
    public async Task Wake_test_needs_a_mac_even_when_wake_on_lan_is_off()
    {
        _fixture.SmartTv.WakeOnLan = false;
        _fixture.SmartTv.Mac = string.Empty;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBeEmpty();
        _fixture.SmartTv.MacError.ShouldBe(Strings.ErrorTvMac);
        _fixture.TvConnection.Tests.Status.Text.ShouldBe(Strings.TvMacMissing);
    }

    [Fact]
    public async Task Wake_test_without_a_valid_ip_does_not_send_anything()
    {
        _fixture.SmartTv.Ip = string.Empty;

        await WakeAsync();

        Switch.WakeOnLan.Sent.ShouldBeEmpty();
        _fixture.TvConnection.Tests.Status.Tone.ShouldBe(RowTone.Error);
    }

    [Fact]
    public async Task Hdmi_test_switches_to_the_input_chosen_in_the_settings()
    {
        await _fixture.ConnectTvAsync();
        _fixture.SmartTv.HdmiInputId = "3";

        await HdmiAsync();

        Switch.Tv.InputSwitcher.Switched.ShouldBe([3]);
        _fixture.TvConnection.Tests.Status.Tone.ShouldBe(RowTone.Success);
    }

    [Fact]
    public async Task Hdmi_test_shows_an_error_when_the_tv_rejects_the_command()
    {
        await _fixture.ConnectTvAsync();
        Switch.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.TvInputSwitchFailed));

        await HdmiAsync();

        _fixture.TvConnection.Tests.Status.Tone.ShouldBe(RowTone.Error);
    }
}
