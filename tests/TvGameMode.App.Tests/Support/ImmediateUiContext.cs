using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Tests.Support;

public sealed class ImmediateUiContext : IUiContext
{
    public void Post(Action action) => action();
}
