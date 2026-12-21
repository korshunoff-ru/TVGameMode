using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IAutostartService
{
    bool IsEnabled { get; }

    StepResult Configure(bool isEnabled, bool startMinimized);
}
