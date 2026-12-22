using TvGameMode.App.Resources;
using TvGameMode.Core.Results;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvFailureTexts
{
    public static string Of(StepFailure? failure) =>
        failure?.Kind switch
        {
            FailureKind.PairingRejected => Strings.ToastPairingRejectedBody,
            FailureKind.PairingTimedOut => Strings.ToastPairingTimedOutBody,
            FailureKind.TvUnreachable or FailureKind.TimedOut => Strings.ToastTvUnreachableBody,
            FailureKind.AdbNotInstalled => Strings.ToastAdbNotInstalledBody,
            FailureKind.AdbPairingFailed => Strings.ToastAdbFailedBody,
            _ => Strings.TvCommandFailed,
        };
}
