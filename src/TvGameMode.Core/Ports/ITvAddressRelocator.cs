namespace TvGameMode.Core.Ports;

public interface ITvAddressRelocator
{
    Task<bool> TryRelocateAsync(CancellationToken cancellationToken);
}
