using Microsoft.Win32;
using TvGameMode.App.Resources;

namespace TvGameMode.App.Infrastructure;

public sealed class WpfFilePicker : IFilePicker
{
    public string? PickSteamExecutable(string? currentPath)
    {
        var dialog = new OpenFileDialog
        {
            Filter = Strings.BrowseSteamFilter,
            FileName = currentPath ?? string.Empty,
            CheckFileExists = true,
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
