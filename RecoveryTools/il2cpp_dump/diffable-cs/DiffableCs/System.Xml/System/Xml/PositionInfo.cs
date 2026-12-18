namespace System.Xml;

[Token(Token = "0x20000B4")]
internal class PositionInfo : IXmlLineInfo
{

	[Token(Token = "0x170002B9")]
	public override int LineNumber
	{
		[Address(RVA = "0x1643BB8", Offset = "0x1643BB8", Length = "0x8")]
		[Token(Token = "0x60009E0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002BA")]
	public override int LinePosition
	{
		[Address(RVA = "0x1643BC0", Offset = "0x1643BC0", Length = "0x8")]
		[Token(Token = "0x60009E1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1643CA0", Offset = "0x1643CA0", Length = "0x8")]
	[Token(Token = "0x60009E3")]
	public PositionInfo() { }

	[Address(RVA = "0x1643BB8", Offset = "0x1643BB8", Length = "0x8")]
	[Token(Token = "0x60009E0")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x1643BC0", Offset = "0x1643BC0", Length = "0x8")]
	[Token(Token = "0x60009E1")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x1643BC8", Offset = "0x1643BC8", Length = "0xB0")]
	[Token(Token = "0x60009E2")]
	public static PositionInfo GetPositionInfo(object o) { }

	[Address(RVA = "0x1643BB0", Offset = "0x1643BB0", Length = "0x8")]
	[Token(Token = "0x60009DF")]
	public override bool HasLineInfo() { }

}

