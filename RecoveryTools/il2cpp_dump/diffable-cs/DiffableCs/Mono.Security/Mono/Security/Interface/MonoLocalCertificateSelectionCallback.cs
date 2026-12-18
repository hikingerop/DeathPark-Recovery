namespace Mono.Security.Interface;

[Token(Token = "0x200002F")]
public sealed class MonoLocalCertificateSelectionCallback : MulticastDelegate
{

	[Address(RVA = "0x1108DD4", Offset = "0x1108DD4", Length = "0xA0")]
	[Token(Token = "0x600012C")]
	public MonoLocalCertificateSelectionCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1108E74", Offset = "0x1108E74", Length = "0x14")]
	[Token(Token = "0x600012D")]
	public override X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers) { }

}

