namespace Mono.Unity;

[Token(Token = "0x2000008")]
internal static class CertHelper
{

	[Address(RVA = "0x1424D18", Offset = "0x1424D18", Length = "0x1A0")]
	[Token(Token = "0x6000023")]
	public static void AddCertificatesToNativeChain(unitytls_x509list* nativeCertificateChain, X509CertificateCollection certificates, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x1424EB8", Offset = "0x1424EB8", Length = "0x1A8")]
	[Token(Token = "0x6000024")]
	public static void AddCertificateToNativeChain(unitytls_x509list* nativeCertificateChain, X509Certificate certificate, unitytls_errorstate* errorState) { }

}

