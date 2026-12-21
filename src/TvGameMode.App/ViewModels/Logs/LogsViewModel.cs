using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Logging;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;

namespace TvGameMode.App.ViewModels.Logs;

public sealed partial class LogsViewModel(LogFeed feed, LogFileService files, IClipboardService clipboard, IToastService toasts)
{
    public LogFeed Feed { get; } = feed;

    [RelayCommand]
    private void Copy()
    {
        var lines = Feed.Entries.Select(entry => entry.ToString()).ToList();
        clipboard.SetText(string.Join(Environment.NewLine, lines));
        var body = string.Format(CultureInfo.CurrentCulture, Strings.ToastLogsCopiedBody, lines.Count);
        toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastLogsCopiedTitle, body));
    }

    [RelayCommand]
    private void OpenFolder() => files.OpenFolder();

    [RelayCommand]
    private void Clear()
    {
        Feed.Clear();
        files.TruncateCurrent();
    }
}
