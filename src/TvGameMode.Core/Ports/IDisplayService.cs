using TvGameMode.Core.Display;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IDisplayService
{
    event EventHandler? DisplaysChanged;

    IReadOnlyList<MonitorInfo> ListMonitors();

    DisplayState GetState();

    Result<DisplaySnapshot> CaptureSnapshot();

    Task<StepResult> ApplyAsync(DisplayConfiguration configuration, CancellationToken cancellationToken);

    Task<StepResult> RestoreAsync(DisplaySnapshot snapshot, CancellationToken cancellationToken);
}
