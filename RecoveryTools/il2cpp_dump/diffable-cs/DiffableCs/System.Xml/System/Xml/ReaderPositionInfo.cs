namespace System.Xml;

[Token(Token = "0x20000B5")]
internal class ReaderPositionInfo : PositionInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B5")]
	private IXmlLineInfo lineInfo; //Field offset: 0x10

	[Token(Token = "0x170002BB")]
	public virtual int LineNumber
	{
		[Address(RVA = "0x1643D48", Offset = "0x1643D48", Length = "0xA4")]
		[Token(Token = "0x60009E6")]
		 get { } //Length: 164
	}

	[Token(Token = "0x170002BC")]
	public virtual int LinePosition
	{
		[Address(RVA = "0x1643DEC", Offset = "0x1643DEC", Length = "0xA4")]
		[Token(Token = "0x60009E7")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x1643C78", Offset = "0x1643C78", Length = "0x28")]
	[Token(Token = "0x60009E4")]
	public ReaderPositionInfo(IXmlLineInfo lineInfo) { }

	[Address(RVA = "0x1643D48", Offset = "0x1643D48", Length = "0xA4")]
	[Token(Token = "0x60009E6")]
	public virtual int get_LineNumber() { }

	[Address(RVA = "0x1643DEC", Offset = "0x1643DEC", Length = "0xA4")]
	[Token(Token = "0x60009E7")]
	public virtual int get_LinePosition() { }

	[Address(RVA = "0x1643CA8", Offset = "0x1643CA8", Length = "0xA0")]
	[Token(Token = "0x60009E5")]
	public virtual bool HasLineInfo() { }

}

