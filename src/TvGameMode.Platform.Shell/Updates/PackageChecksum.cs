using System.Security.Cryptography;

namespace TvGameMode.Platform.Shell.Updates;

public static class PackageChecksum
{
    private const char FieldSeparator = ' ';

    public static bool Matches(string packagePath, string checksumText)
    {
        var expected = checksumText.Trim().Split(FieldSeparator)[0];
        if (expected.Length != SHA256.HashSizeInBytes * 2)
            return false;

        using var package = File.OpenRead(packagePath);
        return string.Equals(Convert.ToHexString(SHA256.HashData(package)), expected, StringComparison.OrdinalIgnoreCase);
    }
}
