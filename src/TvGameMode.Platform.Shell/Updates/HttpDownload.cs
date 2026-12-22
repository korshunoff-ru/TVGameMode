namespace TvGameMode.Platform.Shell.Updates;

internal sealed record HttpDownload(Uri Address, Stream Destination, TimeSpan Timeout);
