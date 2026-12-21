namespace TvGameMode.Tv.AndroidAdb.PlatformTools;

public interface IPackageDownloader
{
    Task<bool> DownloadAsync(Uri source, Stream destination, CancellationToken cancellationToken);
}
