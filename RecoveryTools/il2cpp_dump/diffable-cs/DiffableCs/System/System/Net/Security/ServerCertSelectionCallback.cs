namespace System.Net.Security;

[Token(Token = "0x20002C2")]
internal sealed class ServerCertSelectionCallback : MulticastDelegate
{

	[Address(RVA = "0x16D5490", Offset = "0x16D5490", Length = "0x9C")]
	[Token(Token = "0x6001233")]
	public ServerCertSelectionCallback(object object, IntPtr method) { }

	[Address(RVA = "0x16D552C", Offset = "0x16D552C", Length = "0x14")]
	[Token(Token = "0x6001234")]
	public override X509Certificate Invoke(string hostName) { }

}

