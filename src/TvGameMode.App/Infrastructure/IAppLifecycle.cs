namespace TvGameMode.App.Infrastructure;

public interface IAppLifecycle
{
    Task ExitAsync(CancellationToken cancellationToken);
}
