namespace TvGameMode.Core.Coordination;

internal sealed class DelegateProgress<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
