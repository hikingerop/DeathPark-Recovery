namespace Mono.Security.Interface;

[Token(Token = "0x200002E")]
public sealed class MonoRemoteCertificateValidationCallback : MulticastDelegate
{

	[Address(RVA = "0x1108D20", Offset = "0x1108D20", Length = "0xA0")]
	[Token(Token = "0x600012A")]
	public MonoRemoteCertificateValidationCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1108DC0", Offset = "0x1108DC0", Length = "0x14")]
	[Token(Token = "0x600012B")]
	public override bool Invoke(string targetHost, X509Certificate certificate, X509Chain chain, MonoSslPolicyErrors sslPolicyErrors) { }

}

