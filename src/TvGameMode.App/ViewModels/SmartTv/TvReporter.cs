using Microsoft.Extensions.Logging;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Logging;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvReporter(ILogger<TvReporter> logger)
{
    public void ScanStarted() => logger.LogInformation("Searching for smart TVs on the local network");

    public void ScanFinished(int total, int online) =>
        logger.LogSuccess("Found {TotalCount} smart TVs, {OnlineCount} online", total, online);

    public void TvSelected(DiscoveredTv tv) =>
        logger.LogInformation("Selected TV {TvName} at {TvIp}", tv.Name, tv.Ip.Value);

    public void MacNotFound(IpAddressV4 ip) =>
        logger.LogWarning("MAC address of {TvIp} is not in the ARP table", ip.Value);

    public void InvalidInput(IReadOnlyList<SettingsIssue> issues) =>
        logger.LogWarning("Smart TV input is invalid: {Field}", issues.Select(issue => issue.Field).FirstOrDefault(SettingsField.TvIp));

    public void PairingStarted(IpAddressV4 ip) => logger.LogInformation("Requesting ADB pairing with {TvIp}", ip.Value);

    public void AccessCheckStarted(IpAddressV4 ip) =>
        logger.LogInformation("Checking whether {TvIp} already allows this computer", ip.Value);

    public void AccessNotGranted(IpAddressV4 ip) =>
        logger.LogInformation("{TvIp} does not allow this computer yet, a pairing code is needed", ip.Value);

    public void PairingSucceeded(IpAddressV4 ip) => logger.LogSuccess("Paired with the TV at {TvIp}", ip.Value);

    public void PairingFailed(StepFailure failure) =>
        logger.LogError("Pairing with the TV failed: {FailureKind}", failure.Kind);

    public void Disconnected(string tvName) => logger.LogInformation("Disconnected from {TvName}", tvName);

    public void WakeFinished(string tvName, StepResult result)
    {
        if (result.IsSuccess)
            logger.LogSuccess("Wake test: {TvName} responded", tvName);
        else
            logger.LogError("Wake test: {TvName} did not respond ({FailureKind})", tvName, result.Failure?.Kind);
    }

    public void AdbInstallFinished(StepResult result)
    {
        if (result.IsSuccess)
            logger.LogSuccess("Android SDK Platform-Tools downloaded and installed");
        else
            logger.LogError("Android SDK Platform-Tools installation failed: {FailureKind}", result.Failure?.Kind);
    }

    public void HdmiFinished(int hdmiInput, StepResult result)
    {
        if (result.IsSuccess)
            logger.LogSuccess("HDMI test: switched to HDMI {HdmiInput}", hdmiInput);
        else
            logger.LogWarning("HDMI test: switching to HDMI {HdmiInput} ended with {Status} ({FailureKind})", hdmiInput, result.Status, result.Failure?.Kind);
    }
}
