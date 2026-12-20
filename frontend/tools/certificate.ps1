using namespace System.Security.Cryptography
using namespace System.Security.Cryptography.X509Certificates

param([Parameter(Mandatory)][string]$Directory)

# The signing key only exists during creation. Only the disposable P10 browser trusts this CA.
$ErrorActionPreference = 'Stop'
$now = [DateTimeOffset]::UtcNow
function New-TlsRequest([string]$Subject, [RSA]$Key) {
    return [CertificateRequest]::new($Subject, $Key, [HashAlgorithmName]::SHA256, [RSASignaturePadding]::Pkcs1)
}

$issuerKey = [RSA]::Create(3072)
$leafKey = [RSA]::Create(2048)
try {
    $authority = New-TlsRequest 'CN=HawalekNow P10 local only' $issuerKey
    $authority.CertificateExtensions.Add([X509BasicConstraintsExtension]::new($true, $true, 0, $true))
    $authority.CertificateExtensions.Add([X509KeyUsageExtension]::new([X509KeyUsageFlags]::KeyCertSign, $true))
    $ca = $authority.CreateSelfSigned($now.AddMinutes(-5), $now.AddDays(91))
    $request = New-TlsRequest 'CN=localhost' $leafKey
    $names = [SubjectAlternativeNameBuilder]::new()
    $names.AddDnsName('localhost')
    $names.AddIpAddress([ipaddress]::Loopback)
    $request.CertificateExtensions.Add($names.Build())
    $request.CertificateExtensions.Add([X509BasicConstraintsExtension]::new($false, $false, 0, $true))
    $purposes = [OidCollection]::new()
    $null = $purposes.Add([Oid]::new('1.3.6.1.5.5.7.3.1'))
    $request.CertificateExtensions.Add([X509EnhancedKeyUsageExtension]::new($purposes, $true))
    $certificate = $request.Create($ca, $now.AddMinutes(-2), $now.AddDays(90), [RandomNumberGenerator]::GetBytes(16))
    [IO.File]::WriteAllText("$Directory/ca.pem", $ca.ExportCertificatePem())
    [IO.File]::WriteAllText("$Directory/localhost.pem", $certificate.ExportCertificatePem())
    [IO.File]::WriteAllText("$Directory/localhost.key", $leafKey.ExportPkcs8PrivateKeyPem())
} finally {
    $issuerKey.Dispose()
    $leafKey.Dispose()
}
