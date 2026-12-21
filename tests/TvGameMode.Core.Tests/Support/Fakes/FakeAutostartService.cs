using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeAutostartService : IAutostartService
{
    public bool IsEnabled { get; private set; }

    public bool StartsMinimized { get; private set; }

    public StepResult Result { get; set; } = StepResult.Success;

    public StepResult Configure(bool isEnabled, bool startMinimized)
    {
        IsEnabled = isEnabled;
        StartsMinimized = startMinimized;
        return Result;
    }
}
