using Microsoft.Extensions.Logging;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbPairingTests
{
    private const string PairedOutput = "Successfully paired to 192.168.1.50:37099 [guid=adb-ABC123-xyz]";
    private const string ConnectedOutput = "connected to 192.168.1.50:5555";

    private static readonly TimeSpan PairingTimeout = TimeSpan.FromSeconds(30);

    private readonly AdbFixture _fixture = new();

    [Fact]
    public async Task Pairing_with_code_pairs_then_connects_with_the_vendor_keys_directory()
    {
        _fixture.Runner.Returns(0, PairedOutput).Returns(0, ConnectedOutput);

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, 37099), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines().ShouldBe([$"pair 192.168.1.50:37099 {AdbFixture.Code}", "connect 192.168.1.50:5555"]);
        _fixture.Runner.Commands[0].FileName.ShouldBe(AdbFixture.Paths.Executable);
        _fixture.Runner.Commands[0].Environment["ADB_VENDOR_KEYS"].ShouldBe(AdbFixture.Paths.KeysDirectory);
    }

    [Fact]
    public async Task Pairing_runs_pair_and_connect_through_the_adb_executable_from_the_settings()
    {
        const string CustomAdb = @"C:\Tools\platform-tools\adb.exe";
        _fixture.Runner.Returns(0, PairedOutput).Returns(0, ConnectedOutput);

        await _fixture.CreateController(adbPath: CustomAdb).Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, 37099), CancellationToken.None);

        _fixture.Runner.Commands.Select(command => command.FileName).ShouldBe([CustomAdb, CustomAdb]);
    }

    [Fact]
    public async Task Pairing_without_code_only_connects()
    {
        _fixture.Runner.Returns(0, ConnectedOutput);

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(null, null), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        _fixture.CommandLines().ShouldBe(["connect 192.168.1.50:5555"]);
    }

    [Fact]
    public async Task Wrong_code_fails_pairing_and_does_not_try_to_connect()
    {
        _fixture.Runner.Returns(0, "Failed: Wrong password or connection was dropped");

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, 37099), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbPairingFailed);
        _fixture.Runner.Commands.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Code_without_pairing_port_fails_before_running_adb()
    {
        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, null), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbPairingFailed);
        _fixture.Runner.Commands.ShouldBeEmpty();
    }

    [Fact]
    public async Task Missing_adb_executable_is_reported_without_starting_a_process()
    {
        var fixture = new AdbFixture(isAdbInstalled: false);

        var result = await fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(null, null), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
        fixture.Runner.Commands.ShouldBeEmpty();
    }

    [Fact]
    public async Task Process_that_cannot_start_is_reported_as_missing_adb()
    {
        _fixture.Runner.Fails(FailureKind.AdbNotInstalled);

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(null, null), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
    }

    [Fact]
    public async Task Tv_that_has_not_authorized_this_computer_fails_pairing()
    {
        _fixture.Runner.Returns(0, "failed to authenticate to 192.168.1.50:5555");

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(null, null), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbPairingFailed);
    }

    [Fact]
    public async Task Tv_that_refuses_the_connection_is_reported_as_unreachable()
    {
        _fixture.Runner.Returns(0, "failed to connect to '192.168.1.50:5555': Connection refused");

        var result = await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(null, null), CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.TvUnreachable);
    }

    [Fact]
    public async Task Pairing_that_hangs_times_out_after_thirty_seconds()
    {
        var fixture = new AdbFixture(neverFinishes: true);
        var pairing = fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, 37099), CancellationToken.None);

        var result = await fixture.Time.DriveAsync(pairing, PairingTimeout);

        result.Failure?.Kind.ShouldBe(FailureKind.PairingTimedOut);
    }

    [Fact]
    public async Task Pairing_code_never_reaches_the_log_even_when_adb_echoes_it()
    {
        _fixture.Runner.Returns(0, $"Failed: wrong code {AdbFixture.Code}");

        await _fixture.CreateController().Pairing.PairAsync(AdbFixture.PairingRequest(AdbFixture.Code, 37099), CancellationToken.None);

        _fixture.Logger.Entries.ShouldNotBeEmpty();
        _fixture.Logger.Entries.ShouldNotContain(entry => entry.Message.Contains(AdbFixture.Code, StringComparison.Ordinal));
        _fixture.Logger.Entries.ShouldContain(entry => entry.Level == LogLevel.Information && entry.Message.Contains("pair 192.168.1.50:37099 ******", StringComparison.Ordinal));
    }
}
