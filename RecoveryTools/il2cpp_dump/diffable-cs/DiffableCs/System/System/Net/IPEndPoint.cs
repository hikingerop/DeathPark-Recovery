namespace System.Net;

[Token(Token = "0x20001D2")]
public class IPEndPoint : EndPoint
{
	[Token(Token = "0x40006C6")]
	internal static IPEndPoint Any; //Field offset: 0x0
	[Token(Token = "0x40006C7")]
	internal static IPEndPoint IPv6Any; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006C4")]
	private IPAddress _address; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006C5")]
	private int _port; //Field offset: 0x18

	[Token(Token = "0x17000271")]
	public IPAddress Address
	{
		[Address(RVA = "0x175015C", Offset = "0x175015C", Length = "0x8")]
		[Token(Token = "0x6000C19")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000270")]
	public virtual AddressFamily AddressFamily
	{
		[Address(RVA = "0x1750074", Offset = "0x1750074", Length = "0x28")]
		[Token(Token = "0x6000C17")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000272")]
	public int Port
	{
		[Address(RVA = "0x1750164", Offset = "0x1750164", Length = "0x8")]
		[Token(Token = "0x6000C1A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1750684", Offset = "0x1750684", Length = "0xC8")]
	[Token(Token = "0x6000C20")]
	private static IPEndPoint() { }

	[Address(RVA = "0x175009C", Offset = "0x175009C", Length = "0xB8")]
	[Token(Token = "0x6000C18")]
	public IPEndPoint(IPAddress address, int port) { }

	[Address(RVA = "0x17502EC", Offset = "0x17502EC", Length = "0x1F8")]
	[Token(Token = "0x6000C1D")]
	public virtual EndPoint Create(SocketAddress socketAddress) { }

	[Address(RVA = "0x17505A8", Offset = "0x17505A8", Length = "0xAC")]
	[Token(Token = "0x6000C1E")]
	public virtual bool Equals(object comparand) { }

	[Address(RVA = "0x175015C", Offset = "0x175015C", Length = "0x8")]
	[Token(Token = "0x6000C19")]
	public IPAddress get_Address() { }

	[Address(RVA = "0x1750074", Offset = "0x1750074", Length = "0x28")]
	[Token(Token = "0x6000C17")]
	public virtual AddressFamily get_AddressFamily() { }

	[Address(RVA = "0x1750164", Offset = "0x1750164", Length = "0x8")]
	[Token(Token = "0x6000C1A")]
	public int get_Port() { }

	[Address(RVA = "0x1750654", Offset = "0x1750654", Length = "0x30")]
	[Token(Token = "0x6000C1F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x175022C", Offset = "0x175022C", Length = "0x64")]
	[Token(Token = "0x6000C1C")]
	public virtual SocketAddress Serialize() { }

	[Address(RVA = "0x175016C", Offset = "0x175016C", Length = "0xC0")]
	[Token(Token = "0x6000C1B")]
	public virtual string ToString() { }

}

