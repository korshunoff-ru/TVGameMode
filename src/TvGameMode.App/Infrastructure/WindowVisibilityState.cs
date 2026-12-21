using TvGameMode.Core.Ports;

namespace TvGameMode.App.Infrastructure;

public sealed class WindowVisibilityState : IWindowVisibility
{
    public bool IsHidden { get; private set; }

    public void Update(bool isHidden) => IsHidden = isHidden;
}
