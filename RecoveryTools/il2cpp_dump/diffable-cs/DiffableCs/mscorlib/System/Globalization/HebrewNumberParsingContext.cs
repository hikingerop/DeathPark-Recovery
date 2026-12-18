namespace System.Globalization;

[Token(Token = "0x200051E")]
internal struct HebrewNumberParsingContext
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001504")]
	internal HS state; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4001505")]
	internal int result; //Field offset: 0x4

	[Address(RVA = "0x12041C4", Offset = "0x12041C4", Length = "0xC")]
	[Token(Token = "0x60025D8")]
	public HebrewNumberParsingContext(int result) { }

}

