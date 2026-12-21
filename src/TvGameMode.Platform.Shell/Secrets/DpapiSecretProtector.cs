using System.Security.Cryptography;
using System.Text;
using TvGameMode.Core.Ports;

namespace TvGameMode.Platform.Shell.Secrets;

internal sealed class DpapiSecretProtector : ISecretProtector
{
    public string Protect(string plainText)
    {
        var protectedBytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(plainText), null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(protectedBytes);
    }

    public bool TryUnprotect(string protectedText, out string plainText)
    {
        plainText = string.Empty;
        try
        {
            var plainBytes = ProtectedData.Unprotect(Convert.FromBase64String(protectedText), null, DataProtectionScope.CurrentUser);
            plainText = Encoding.UTF8.GetString(plainBytes);
            return true;
        }
        catch (CryptographicException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
