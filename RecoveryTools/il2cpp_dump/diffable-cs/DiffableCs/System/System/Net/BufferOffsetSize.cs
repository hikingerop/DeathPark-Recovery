namespace System.Net;

[Token(Token = "0x200020B")]
internal class BufferOffsetSize
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400082D")]
	internal Byte[] Buffer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400082E")]
	internal int Offset; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400082F")]
	internal int Size; //Field offset: 0x1C

	[Address(RVA = "0x1764710", Offset = "0x1764710", Length = "0xAC")]
	[Token(Token = "0x6000D97")]
	internal BufferOffsetSize(Byte[] buffer, int offset, int size, bool copyBuffer) { }

	[Address(RVA = "0x17647BC", Offset = "0x17647BC", Length = "0x1C")]
	[Token(Token = "0x6000D98")]
	internal BufferOffsetSize(Byte[] buffer, bool copyBuffer) { }

}

