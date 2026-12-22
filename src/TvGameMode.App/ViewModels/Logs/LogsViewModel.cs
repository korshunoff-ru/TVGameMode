using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Logging;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;

namespace TvGameMode.App.ViewModels.Logs;

public sealed partial class LogsViewModel(LogFeed feed, LogFileService files, IClipboardService clipboard, TimeProvider time) : ObservableObject, ILanguageAware
{
    private static readonly TimeSpan CopiedLifetime = TimeSpan.FromSeconds(1.5);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CopyText))]
    private bool _isCopied;

    public LogFeed Feed { get; } = feed;

    public string CopyText => IsCopied ? Strings.LogCopied : Strings.LogsCopy;

    public void OnLanguageChanged() => OnPropertyChanged(nameof(CopyText));

    [RelayCommand]
    private async Task CopyAsync(CancellationToken cancellationToken)
    {
        clipboard.SetText(string.Join(Environment.NewLine, Feed.Entries.Select(entry => entry.ToString())));
        IsCopied = true;
        await Task.Delay(CopiedLifetime, time, cancellationToken);
        IsCopied = false;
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
