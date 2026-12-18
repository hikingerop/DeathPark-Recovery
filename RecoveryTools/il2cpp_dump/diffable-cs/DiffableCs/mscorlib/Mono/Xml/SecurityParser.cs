namespace Mono.Xml;

[Token(Token = "0x2000029")]
internal class SecurityParser : SmallXmlParser, IContentHandler
{
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000BD")]
	private SecurityElement root; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000BE")]
	private SecurityElement current; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000BF")]
	private Stack stack; //Field offset: 0x78

	[Address(RVA = "0x11283A8", Offset = "0x11283A8", Length = "0x60")]
	[Token(Token = "0x6000061")]
	public SecurityParser() { }

	[Address(RVA = "0x1128518", Offset = "0x1128518", Length = "0x88")]
	[Token(Token = "0x6000062")]
	public void LoadXml(string xml) { }

	[Address(RVA = "0x1128A7C", Offset = "0x1128A7C", Length = "0x80")]
	[Token(Token = "0x6000069")]
	public override void OnChars(string ch) { }

	[Address(RVA = "0x11289F4", Offset = "0x11289F4", Length = "0x88")]
	[Token(Token = "0x6000068")]
	public override void OnEndElement(string name) { }

	[Address(RVA = "0x1128AFC", Offset = "0x1128AFC", Length = "0x4")]
	[Token(Token = "0x600006A")]
	public override void OnEndParsing(SmallXmlParser parser) { }

	[Address(RVA = "0x1128778", Offset = "0x1128778", Length = "0x4")]
	[Token(Token = "0x6000066")]
	public override void OnIgnorableWhitespace(string s) { }

	[Address(RVA = "0x1128774", Offset = "0x1128774", Length = "0x4")]
	[Token(Token = "0x6000065")]
	public override void OnProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x112877C", Offset = "0x112877C", Length = "0x278")]
	[Token(Token = "0x6000067")]
	public override void OnStartElement(string name, IAttrList attrs) { }

	[Address(RVA = "0x1128770", Offset = "0x1128770", Length = "0x4")]
	[Token(Token = "0x6000064")]
	public override void OnStartParsing(SmallXmlParser parser) { }

	[Address(RVA = "0x1128768", Offset = "0x1128768", Length = "0x8")]
	[Token(Token = "0x6000063")]
	public SecurityElement ToXml() { }

}

