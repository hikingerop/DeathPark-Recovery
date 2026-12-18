namespace System.Xml;

[Token(Token = "0x200008C")]
internal class DomNameTable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400041D")]
	private XmlName[] entries; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400041E")]
	private int count; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400041F")]
	private int mask; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000420")]
	private XmlDocument ownerDocument; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000421")]
	private XmlNameTable nameTable; //Field offset: 0x28

	[Address(RVA = "0x162BE94", Offset = "0x162BE94", Length = "0x84")]
	[Token(Token = "0x6000745")]
	public DomNameTable(XmlDocument document) { }

	[Address(RVA = "0x162C074", Offset = "0x162C074", Length = "0x24C")]
	[Token(Token = "0x6000747")]
	public XmlName AddName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x162BF30", Offset = "0x162BF30", Length = "0x144")]
	[Token(Token = "0x6000746")]
	public XmlName GetName(string prefix, string localName, string ns, IXmlSchemaInfo schemaInfo) { }

	[Address(RVA = "0x162C2C0", Offset = "0x162C2C0", Length = "0x128")]
	[Token(Token = "0x6000748")]
	private void Grow() { }

}

