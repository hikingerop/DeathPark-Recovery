namespace System.Xml.Linq;

[Token(Token = "0x2000016")]
internal struct ElementWriter
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002E")]
	private XmlWriter _writer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400002F")]
	private NamespaceResolver _resolver; //Field offset: 0x8

	[Address(RVA = "0x15486B0", Offset = "0x15486B0", Length = "0xC")]
	[Token(Token = "0x6000089")]
	public ElementWriter(XmlWriter writer) { }

	[Address(RVA = "0x1549B0C", Offset = "0x1549B0C", Length = "0xF0")]
	[Token(Token = "0x600008B")]
	private string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace) { }

	[Address(RVA = "0x1549844", Offset = "0x1549844", Length = "0x110")]
	[Token(Token = "0x600008C")]
	private void PushAncestors(XElement e) { }

	[Address(RVA = "0x1549D70", Offset = "0x1549D70", Length = "0xB4")]
	[Token(Token = "0x600008D")]
	private void PushElement(XElement e) { }

	[Address(RVA = "0x15486BC", Offset = "0x15486BC", Length = "0x190")]
	[Token(Token = "0x600008A")]
	public void WriteElement(XElement e) { }

	[Address(RVA = "0x1549AB4", Offset = "0x1549AB4", Length = "0x2C")]
	[Token(Token = "0x600008E")]
	private void WriteEndElement() { }

	[Address(RVA = "0x1549AE0", Offset = "0x1549AE0", Length = "0x2C")]
	[Token(Token = "0x600008F")]
	private void WriteFullEndElement() { }

	[Address(RVA = "0x1549954", Offset = "0x1549954", Length = "0x160")]
	[Token(Token = "0x6000090")]
	private void WriteStartElement(XElement e) { }

}

