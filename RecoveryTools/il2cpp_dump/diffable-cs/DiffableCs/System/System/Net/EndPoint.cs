namespace System.Net;

[Token(Token = "0x20001ED")]
public abstract class EndPoint
{

	[Token(Token = "0x170002B5")]
	public override AddressFamily AddressFamily
	{
		[Address(RVA = "0x175E6B0", Offset = "0x175E6B0", Length = "0x24")]
		[Token(Token = "0x6000CEF")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1750154", Offset = "0x1750154", Length = "0x8")]
	[Token(Token = "0x6000CF2")]
	protected EndPoint() { }

	[Address(RVA = "0x175E7F8", Offset = "0x175E7F8", Length = "0x24")]
	[Token(Token = "0x6000CF1")]
	public override EndPoint Create(SocketAddress socketAddress) { }

	[Address(RVA = "0x175E6B0", Offset = "0x175E6B0", Length = "0x24")]
	[Token(Token = "0x6000CEF")]
	public override AddressFamily get_AddressFamily() { }

	[Address(RVA = "0x175E754", Offset = "0x175E754", Length = "0x24")]
	[Token(Token = "0x6000CF0")]
	public override SocketAddress Serialize() { }

}

