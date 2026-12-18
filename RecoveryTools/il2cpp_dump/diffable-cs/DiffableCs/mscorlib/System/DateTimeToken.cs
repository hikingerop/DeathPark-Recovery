namespace System;

[Token(Token = "0x20000BC")]
internal struct DateTimeToken
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002B8")]
	internal DTT dtt; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002B9")]
	internal TokenType suffix; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40002BA")]
	internal int num; //Field offset: 0x8

}

