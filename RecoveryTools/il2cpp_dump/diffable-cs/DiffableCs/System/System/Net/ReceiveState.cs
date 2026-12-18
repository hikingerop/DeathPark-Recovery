namespace System.Net;

[Token(Token = "0x20001D8")]
internal class ReceiveState
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006E9")]
	internal ResponseDescription Resp; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006EA")]
	internal int ValidThrough; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006EB")]
	internal Byte[] Buffer; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006EC")]
	internal CommandStream Connection; //Field offset: 0x28

	[Address(RVA = "0x17525C4", Offset = "0x17525C4", Length = "0x98")]
	[Token(Token = "0x6000C43")]
	internal ReceiveState(CommandStream connection) { }

}

