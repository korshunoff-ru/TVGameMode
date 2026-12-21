using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace TvGameMode.Tv.Network.WebSockets;

public static class SelfSignedCertificateTrust
{
    private const SslPolicyErrors AcceptedErrors =
        SslPolicyErrors.RemoteCertificateChainErrors | SslPolicyErrors.RemoteCertificateNameMismatch;

    public static bool Accepts(X509Certificate? certificate, SslPolicyErrors errors) =>
        certificate is not null && (errors & ~AcceptedErrors) == SslPolicyErrors.None;
}
