using System.Text;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderSecretProtector : ISecretProtector
{
    public string Protect(string plainText) => Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));

    public bool TryUnprotect(string protectedText, out string plainText)
    {
        plainText = string.Empty;
        try
        {
            plainText = Encoding.UTF8.GetString(Convert.FromBase64String(protectedText));
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
