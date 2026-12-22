namespace TvGameMode.App.Infrastructure;

public interface IUpdateHandover
{
    Task<bool> TryHandOverAsync(IReadOnlyList<string> arguments);
}
