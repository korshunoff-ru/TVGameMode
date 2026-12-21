using System.Globalization;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Logging;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvReporter(IToastService toasts, ILogger<TvReporter> logger)
{
    public void ScanStarted() => logger.LogInformation("Searching for smart TVs on the local network");

    public void ScanFinished(int total, int online)
    {
        logger.LogSuccess("Found {TotalCount} smart TVs, {OnlineCount} online", total, online);
        toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastScanDoneTitle, Format(Strings.ToastScanDoneBody, total)));
    }

    public void TvSelected(DiscoveredTv tv) =>
        logger.LogInformation("Selected TV {TvName} at {TvIp} ({Platform})", tv.Name, tv.Ip.Value, tv.Platform);

    public void MacNotFound(IpAddressV4 ip)
    {
        logger.LogWarning("MAC address of {TvIp} is not in the ARP table", ip.Value);
        toasts.Show(new ToastMessage(ToastKind.Warning, Strings.ToastMacNotFoundTitle, Strings.ToastMacNotFoundBody));
    }

    public void InvalidInput(IReadOnlyList<SettingsIssue> issues)
    {
        var field = issues.Count > 0 ? issues[0].Field : SettingsField.TvIp;
        logger.LogWarning("Smart TV input is invalid: {Field}", field);
        toasts.Show(InvalidInputToast(field));
    }

    public void PairingStarted(TvPlatform platform, IpAddressV4 ip)
    {
        logger.LogInformation("Requesting {Platform} pairing with {TvIp}", platform, ip.Value);
        if (platform != TvPlatform.Android)
            toasts.Show(new ToastMessage(ToastKind.Info, Strings.ToastPairingWaitTitle, Strings.ToastPairingWaitBody));
    }

    public void PairingSucceeded(TvPlatform platform, IpAddressV4 ip)
    {
        logger.LogSuccess("Paired with {Platform} TV at {TvIp}", platform, ip.Value);
        toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastPairedTitle, Format(Strings.ToastPairedBody, PairingTexts.For(platform).PairedStatus)));
    }

    public void PairingFailed(TvPlatform platform, StepFailure failure)
    {
        logger.LogError("Pairing with {Platform} TV failed: {FailureKind}", platform, failure.Kind);
        toasts.Show(TvFailureTexts.Of(failure, ToastKind.Error));
    }

    public void WakeFinished(string tvName, StepResult result)
    {
        if (result.IsSuccess)
        {
            logger.LogSuccess("Wake test: {TvName} responded", tvName);
            toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastWakeOkTitle, Format(Strings.ToastWakeOkBody, tvName)));
            return;
        }

        logger.LogError("Wake test: {TvName} did not respond ({FailureKind})", tvName, result.Failure?.Kind);
        toasts.Show(new ToastMessage(ToastKind.Error, Strings.ToastWakeFailedTitle, Strings.ToastWakeFailedBody));
    }

    public void AdbInstallFinished(StepResult result)
    {
        if (result.IsSuccess)
        {
            logger.LogSuccess("Android SDK Platform-Tools downloaded and installed");
            toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastAdbInstalledTitle, Strings.ToastAdbInstalledBody));
            return;
        }

        logger.LogError("Android SDK Platform-Tools installation failed: {FailureKind}", result.Failure?.Kind);
        toasts.Show(new ToastMessage(ToastKind.Error, Strings.ToastAdbDownloadFailedTitle, Strings.ToastAdbDownloadFailedBody));
    }

    public void HdmiNeedsPairing()
    {
        logger.LogWarning("HDMI test skipped: the TV is not paired");
        toasts.Show(new ToastMessage(ToastKind.Warning, Strings.ToastHdmiNeedsPairingTitle, Strings.ToastHdmiNeedsPairingBody));
    }

    public void HdmiFinished(int hdmiInput, StepResult result)
    {
        if (result.IsSuccess)
        {
            logger.LogSuccess("HDMI test: switched to HDMI {HdmiInput}", hdmiInput);
            toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastHdmiOkTitle, Format(Strings.ToastHdmiOkBody, hdmiInput)));
            return;
        }

        logger.LogWarning("HDMI test: switching to HDMI {HdmiInput} ended with {Status} ({FailureKind})", hdmiInput, result.Status, result.Failure?.Kind);
        toasts.Show(TvFailureTexts.Of(result.Failure, result.IsFailed ? ToastKind.Error : ToastKind.Warning));
    }

    private static ToastMessage InvalidInputToast(SettingsField field) =>
        field switch
        {
            SettingsField.TvMac => new(ToastKind.Error, Strings.ToastMacInvalidTitle, Strings.ToastMacInvalidBody),
            SettingsField.AdbConnectPort or SettingsField.AdbPairPort or SettingsField.AdbPairingCode =>
                new(ToastKind.Error, Strings.ToastAdbFieldsTitle, Strings.ToastAdbFieldsBody),
            _ => new(ToastKind.Error, Strings.ToastIpMissingTitle, Strings.ToastIpMissingBody),
        };

    private static string Format(string template, object argument) =>
        string.Format(CultureInfo.CurrentCulture, template, argument);
}
