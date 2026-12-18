namespace System.Xml;

[Token(Token = "0x20000B7")]
internal struct LineInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40004B6")]
	internal int lineNo; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40004B7")]
	internal int linePos; //Field offset: 0x4

	[Address(RVA = "0x1643E90", Offset = "0x1643E90", Length = "0x8")]
	[Token(Token = "0x60009EB")]
	public LineInfo(int lineNo, int linePos) { }

	[Address(RVA = "0x1643E98", Offset = "0x1643E98", Length = "0x8")]
	[Token(Token = "0x60009EC")]
	public void Set(int lineNo, int linePos) { }

}

