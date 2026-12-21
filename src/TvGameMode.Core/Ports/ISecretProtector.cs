namespace TvGameMode.Core.Ports;

public interface ISecretProtector
{
    string Protect(string plainText);

    bool TryUnprotect(string protectedText, out string plainText);
}
