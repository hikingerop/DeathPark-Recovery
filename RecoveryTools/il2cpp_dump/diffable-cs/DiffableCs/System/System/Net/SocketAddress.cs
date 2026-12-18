namespace System.Net;

[DefaultMember("Item")]
[Token(Token = "0x20001FE")]
public class SocketAddress
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007DC")]
	internal int m_Size; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007DD")]
	internal Byte[] m_Buffer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007DE")]
	private bool m_changed; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40007DF")]
	private int m_hash; //Field offset: 0x24

	[Token(Token = "0x170002C5")]
	public AddressFamily Family
	{
		[Address(RVA = "0x17504E4", Offset = "0x17504E4", Length = "0x30")]
		[Token(Token = "0x6000D24")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170002C7")]
	public byte Item
	{
		[Address(RVA = "0x175F3FC", Offset = "0x175F3FC", Length = "0x74")]
		[Token(Token = "0x6000D26")]
		 get { } //Length: 116
	}

	[Token(Token = "0x170002C6")]
	public int Size
	{
		[Address(RVA = "0x175F3F4", Offset = "0x175F3F4", Length = "0x8")]
		[Token(Token = "0x6000D25")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x175F470", Offset = "0x175F470", Length = "0x118")]
	[Token(Token = "0x6000D27")]
	public SocketAddress(AddressFamily family, int size) { }

	[Address(RVA = "0x175F588", Offset = "0x175F588", Length = "0x228")]
	[Token(Token = "0x6000D28")]
	internal SocketAddress(IPAddress ipAddress) { }

	[Address(RVA = "0x1750290", Offset = "0x1750290", Length = "0x5C")]
	[Token(Token = "0x6000D29")]
	internal SocketAddress(IPAddress ipaddress, int port) { }

	[Address(RVA = "0x175F984", Offset = "0x175F984", Length = "0xE4")]
	[Token(Token = "0x6000D2C")]
	public virtual bool Equals(object comparand) { }

	[Address(RVA = "0x17504E4", Offset = "0x17504E4", Length = "0x30")]
	[Token(Token = "0x6000D24")]
	public AddressFamily get_Family() { }

	[Address(RVA = "0x175F3FC", Offset = "0x175F3FC", Length = "0x74")]
	[Token(Token = "0x6000D26")]
	public byte get_Item(int offset) { }

	[Address(RVA = "0x175F3F4", Offset = "0x175F3F4", Length = "0x8")]
	[Token(Token = "0x6000D25")]
	public int get_Size() { }

	[Address(RVA = "0x175FA68", Offset = "0x175FA68", Length = "0x144")]
	[Token(Token = "0x6000D2D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x175F7B0", Offset = "0x175F7B0", Length = "0x1D4")]
	[Token(Token = "0x6000D2A")]
	internal IPAddress GetIPAddress() { }

	[Address(RVA = "0x1750514", Offset = "0x1750514", Length = "0x94")]
	[Token(Token = "0x6000D2B")]
	internal IPEndPoint GetIPEndPoint() { }

	[Address(RVA = "0x175FBAC", Offset = "0x175FBAC", Length = "0x238")]
	[Token(Token = "0x6000D2E")]
	public virtual string ToString() { }

}

