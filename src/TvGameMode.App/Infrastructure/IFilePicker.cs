namespace TvGameMode.App.Infrastructure;

public interface IFilePicker
{
    string? PickSteamExecutable(string? currentPath);

    string? PickAdbExecutable(string? currentPath);
}
