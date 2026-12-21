namespace TvGameMode.App.Infrastructure;

public interface IUiContext
{
    void Post(Action action);
}
