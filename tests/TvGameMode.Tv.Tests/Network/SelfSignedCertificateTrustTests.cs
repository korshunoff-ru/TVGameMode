using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tests.Network;

public sealed class SelfSignedCertificateTrustTests
{
    [Fact]
    public void Self_signed_certificate_is_accepted()
    {
        using var certificate = CreateCertificate();

        SelfSignedCertificateTrust.Accepts(
            certificate,
            SslPolicyErrors.RemoteCertificateChainErrors | SslPolicyErrors.RemoteCertificateNameMismatch).ShouldBeTrue();
    }

    [Fact]
    public void Missing_certificate_is_rejected()
    {
        SelfSignedCertificateTrust.Accepts(null, SslPolicyErrors.None).ShouldBeFalse();
    }

    [Fact]
    public void Unavailable_certificate_is_rejected()
    {
        using var certificate = CreateCertificate();

        SelfSignedCertificateTrust.Accepts(certificate, SslPolicyErrors.RemoteCertificateNotAvailable).ShouldBeFalse();
    }

    private static X509Certificate2 CreateCertificate()
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=tv", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
    }
}
