using TvGameMode.Core.Security;

namespace TvGameMode.Core.Tv;

public static class AdbAuthorization
{
    private const string GrantedMarker = "adb-authorized";

    public static Secret Granted { get; } = new(GrantedMarker);
}
