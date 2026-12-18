namespace System.Net.Security;

[Token(Token = "0x20002BF")]
public sealed class RemoteCertificateValidationCallback : MulticastDelegate
{

	[Address(RVA = "0x16D52C4", Offset = "0x16D52C4", Length = "0x104")]
	[Token(Token = "0x600122F")]
	public RemoteCertificateValidationCallback(object object, IntPtr method) { }

	[Address(RVA = "0x16D53C8", Offset = "0x16D53C8", Length = "0x14")]
	[Token(Token = "0x6001230")]
	public override bool Invoke(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

}

