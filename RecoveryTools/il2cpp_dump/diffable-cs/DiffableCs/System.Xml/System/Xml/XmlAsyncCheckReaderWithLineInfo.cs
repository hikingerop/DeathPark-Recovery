namespace System.Xml;

[Token(Token = "0x2000045")]
internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000150")]
	private readonly IXmlLineInfo readerAsIXmlLineInfo; //Field offset: 0x20

	[Token(Token = "0x1700006D")]
	public override int LineNumber
	{
		[Address(RVA = "0x16085A4", Offset = "0x16085A4", Length = "0xA4")]
		[Token(Token = "0x600022C")]
		 get { } //Length: 164
	}

	[Token(Token = "0x1700006E")]
	public override int LinePosition
	{
		[Address(RVA = "0x1608648", Offset = "0x1608648", Length = "0xA4")]
		[Token(Token = "0x600022D")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x160766C", Offset = "0x160766C", Length = "0x98")]
	[Token(Token = "0x600022A")]
	public XmlAsyncCheckReaderWithLineInfo(XmlReader reader) { }

	[Address(RVA = "0x16085A4", Offset = "0x16085A4", Length = "0xA4")]
	[Token(Token = "0x600022C")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x1608648", Offset = "0x1608648", Length = "0xA4")]
	[Token(Token = "0x600022D")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x1608504", Offset = "0x1608504", Length = "0xA0")]
	[Token(Token = "0x600022B")]
	public override bool HasLineInfo() { }

}

