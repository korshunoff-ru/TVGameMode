using TvGameMode.Core.Domain;
using TvGameMode.Core.Switching;

namespace TvGameMode.Core.Coordination;

public sealed record CoordinatorState(
    Mode? ActiveMode,
    bool IsSwitching,
    bool IsConfigured,
    StatusKind Status,
    SwitchProgress? Progress,
    Mode? TargetMode = null);
