using System.Windows;

namespace TvGameMode.App.Infrastructure;

public sealed class WpfUiContext : IUiContext
{
    public void Post(Action action) => Application.Current?.Dispatcher.BeginInvoke(action);
}
