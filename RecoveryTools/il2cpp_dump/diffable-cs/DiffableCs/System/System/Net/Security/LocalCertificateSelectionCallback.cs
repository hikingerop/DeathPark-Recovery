namespace System.Net.Security;

[Token(Token = "0x20002BE")]
public sealed class LocalCertificateSelectionCallback : MulticastDelegate
{

	[Address(RVA = "0x16D51AC", Offset = "0x16D51AC", Length = "0x104")]
	[Token(Token = "0x600122D")]
	public LocalCertificateSelectionCallback(object object, IntPtr method) { }

	[Address(RVA = "0x16D52B0", Offset = "0x16D52B0", Length = "0x14")]
	[Token(Token = "0x600122E")]
	public override X509Certificate Invoke(object sender, string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers) { }

}

