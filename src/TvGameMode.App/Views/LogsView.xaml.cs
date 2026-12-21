using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using TvGameMode.App.Logging;
using TvGameMode.App.ViewModels.Logs;

namespace TvGameMode.App.Views;

public partial class LogsView : UserControl
{
    private const double BottomTolerance = 30;

    private LogFeed? _feed;

    public LogsView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_feed is not null)
            _feed.Entries.CollectionChanged -= OnEntriesChanged;

        _feed = (e.NewValue as LogsViewModel)?.Feed;
        if (_feed is null)
            return;

        _feed.Entries.CollectionChanged += OnEntriesChanged;
        Rebuild();
    }

    private void OnEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        var wasAtBottom = IsAtBottom();
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add:
                AppendEntries(e.NewItems!.Cast<LogEntry>());
                break;
            case NotifyCollectionChangedAction.Remove:
                RemoveFirstLines(e.OldItems!.Count);
                break;
            default:
                Rebuild();
                break;
        }

        if (wasAtBottom)
            Output.ScrollToEnd();
    }

    private bool IsAtBottom() => Output.VerticalOffset + Output.ViewportHeight >= Output.ExtentHeight - BottomTolerance;

    private void Rebuild()
    {
        Output.Document.Blocks.Clear();
        AppendEntries(_feed!.Entries);
        Output.ScrollToEnd();
    }

    private void AppendEntries(IEnumerable<LogEntry> entries)
    {
        foreach (var entry in entries)
            Output.Document.Blocks.Add(LogLineBuilder.Build(entry));
    }

    private void RemoveFirstLines(int count)
    {
        for (var removed = 0; removed < count && Output.Document.Blocks.FirstBlock is { } first; removed++)
            Output.Document.Blocks.Remove(first);
    }
}
