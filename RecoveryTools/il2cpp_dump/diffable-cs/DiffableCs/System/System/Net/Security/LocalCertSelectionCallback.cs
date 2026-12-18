namespace System.Net.Security;

[Token(Token = "0x20002C1")]
internal sealed class LocalCertSelectionCallback : MulticastDelegate
{

	[Address(RVA = "0x16D53DC", Offset = "0x16D53DC", Length = "0xA0")]
	[Token(Token = "0x6001231")]
	public LocalCertSelectionCallback(object object, IntPtr method) { }

	[Address(RVA = "0x16D547C", Offset = "0x16D547C", Length = "0x14")]
	[Token(Token = "0x6001232")]
	public override X509Certificate Invoke(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers) { }

}

