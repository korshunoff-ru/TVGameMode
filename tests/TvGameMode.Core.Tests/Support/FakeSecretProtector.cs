using System.Text;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support;

public sealed class FakeSecretProtector : ISecretProtector
{
    private const string Prefix = "protected:";

    public bool ShouldFailToUnprotect { get; set; }

    public string Protect(string plainText) => Prefix + Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));

    public bool TryUnprotect(string protectedText, out string plainText)
    {
        plainText = string.Empty;
        if (ShouldFailToUnprotect || !protectedText.StartsWith(Prefix, StringComparison.Ordinal))
            return false;

        plainText = Encoding.UTF8.GetString(Convert.FromBase64String(protectedText[Prefix.Length..]));
        return true;
    }
}
