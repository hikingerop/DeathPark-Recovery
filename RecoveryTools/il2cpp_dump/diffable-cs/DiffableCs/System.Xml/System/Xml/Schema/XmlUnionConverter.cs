namespace System.Xml.Schema;

[Token(Token = "0x2000260")]
internal class XmlUnionConverter : XmlBaseConverter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CA9")]
	private XmlValueConverter[] converters; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CAA")]
	private bool hasAtomicMember; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000CAB")]
	private bool hasListMember; //Field offset: 0x31

	[Address(RVA = "0x15EB93C", Offset = "0x15EB93C", Length = "0x23C")]
	[Token(Token = "0x6001878")]
	protected XmlUnionConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15EBBD0", Offset = "0x15EBBD0", Length = "0x3F4")]
	[Token(Token = "0x600187A")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15EBB78", Offset = "0x15EBB78", Length = "0x58")]
	[Token(Token = "0x6001879")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

}

