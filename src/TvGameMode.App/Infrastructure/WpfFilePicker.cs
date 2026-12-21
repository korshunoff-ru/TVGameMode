using Microsoft.Win32;
using TvGameMode.App.Resources;

namespace TvGameMode.App.Infrastructure;

public sealed class WpfFilePicker : IFilePicker
{
    public string? PickSteamExecutable(string? currentPath) => Pick(Strings.BrowseSteamFilter, currentPath);

    public string? PickAdbExecutable(string? currentPath) => Pick(Strings.BrowseAdbFilter, currentPath);

    private static string? Pick(string filter, string? currentPath)
    {
        var dialog = new OpenFileDialog
        {
            Filter = filter,
            FileName = currentPath ?? string.Empty,
            CheckFileExists = true,
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
