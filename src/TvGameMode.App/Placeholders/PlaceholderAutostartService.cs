using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderAutostartService : IAutostartService
{
    public bool IsEnabled { get; private set; }

    public StepResult Configure(bool isEnabled, bool startMinimized)
    {
        IsEnabled = isEnabled;
        return StepResult.Success;
    }
}
