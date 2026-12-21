using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvHdmiTest(TvControllerResolver resolver, TvCommandRunner runner)
{
    public Task<StepResult> RunAsync(AppSettings settings, CancellationToken cancellationToken)
    {
        var controller = resolver.Resolve(settings);
        var hdmiInput = settings.SmartTv.HdmiInput;
        return runner.RunAsync(token => controller.Input.SwitchToHdmiAsync(hdmiInput, token), TimeoutPolicy.TvInputAttempts, cancellationToken);
    }
}
