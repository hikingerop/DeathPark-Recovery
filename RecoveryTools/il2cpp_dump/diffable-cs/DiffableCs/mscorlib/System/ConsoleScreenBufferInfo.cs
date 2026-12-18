namespace System;

[Token(Token = "0x20001B7")]
internal struct ConsoleScreenBufferInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400089D")]
	public Coord Size; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400089E")]
	public Coord CursorPosition; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400089F")]
	public short Attribute; //Field offset: 0x8
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x40008A0")]
	public SmallRect Window; //Field offset: 0xA
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x40008A1")]
	public Coord MaxWindowSize; //Field offset: 0x12

}

