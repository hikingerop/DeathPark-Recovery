namespace System.Net;

[Token(Token = "0x20001EC")]
internal class SystemNetworkCredential : NetworkCredential
{
	[Token(Token = "0x4000777")]
	internal static readonly SystemNetworkCredential defaultCredential; //Field offset: 0x0

	[Address(RVA = "0x175E63C", Offset = "0x175E63C", Length = "0x74")]
	[Token(Token = "0x6000CEE")]
	private static SystemNetworkCredential() { }

	[Address(RVA = "0x175E61C", Offset = "0x175E61C", Length = "0x20")]
	[Token(Token = "0x6000CED")]
	private SystemNetworkCredential() { }

}

