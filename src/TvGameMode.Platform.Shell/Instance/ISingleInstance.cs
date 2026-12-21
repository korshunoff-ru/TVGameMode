namespace TvGameMode.Platform.Shell.Instance;

public interface ISingleInstance : IDisposable
{
    event EventHandler? ActivationRequested;

    bool TryBecomePrimary();

    Task<bool> SignalPrimaryAsync(CancellationToken cancellationToken);
}
