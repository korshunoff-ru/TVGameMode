namespace TvGameMode.App.Infrastructure;

public interface IAppRestarter
{
    Task RestartAsync(CancellationToken cancellationToken);
}
