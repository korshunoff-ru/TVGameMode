using System.Collections.ObjectModel;
using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.ViewModels.Toasts;

public sealed class ToastCenter(TimeProvider time, IUiContext ui) : IToastService, IDisposable
{
    private static readonly TimeSpan ShortLifetime = TimeSpan.FromSeconds(3.2);
    private static readonly TimeSpan LongLifetime = TimeSpan.FromSeconds(6);

    private readonly Dictionary<ToastItem, ITimer> _timers = [];

    public ObservableCollection<ToastItem> Toasts { get; } = [];

    public void Show(ToastMessage message) => ui.Post(() => Add(new ToastItem(message)));

    public void Dispose()
    {
        foreach (var timer in _timers.Values)
            timer.Dispose();

        _timers.Clear();
    }

    private static TimeSpan LifetimeOf(ToastKind kind) =>
        kind is ToastKind.Warning or ToastKind.Error ? LongLifetime : ShortLifetime;

    private void Add(ToastItem item)
    {
        Toasts.Add(item);
        _timers[item] = time.CreateTimer(_ => ui.Post(() => Remove(item)), null, LifetimeOf(item.Kind), Timeout.InfiniteTimeSpan);
    }

    private void Remove(ToastItem item)
    {
        Toasts.Remove(item);
        if (_timers.Remove(item, out var timer))
            timer.Dispose();
    }
}
