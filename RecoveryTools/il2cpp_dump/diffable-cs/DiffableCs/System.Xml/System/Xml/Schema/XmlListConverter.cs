namespace System.Xml.Schema;

[Token(Token = "0x200025F")]
internal class XmlListConverter : XmlBaseConverter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CA8")]
	protected XmlValueConverter atomicConverter; //Field offset: 0x28

	[Address(RVA = "0x15EA4E8", Offset = "0x15EA4E8", Length = "0x70")]
	[Token(Token = "0x600186C")]
	protected XmlListConverter(XmlBaseConverter atomicConverter) { }

	[Address(RVA = "0x15E0D5C", Offset = "0x15E0D5C", Length = "0x78")]
	[Token(Token = "0x600186D")]
	protected XmlListConverter(XmlBaseConverter atomicConverter, Type clrTypeDefault) { }

	[Address(RVA = "0x15E0C54", Offset = "0x15E0C54", Length = "0x68")]
	[Token(Token = "0x600186E")]
	protected XmlListConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15E65CC", Offset = "0x15E65CC", Length = "0xBA4")]
	[Token(Token = "0x6001871")]
	protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15EAA90", Offset = "0x15EAA90", Length = "0xE0")]
	[Token(Token = "0x6001870")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15EA8E4", Offset = "0x15EA8E4", Length = "0x1AC")]
	[Token(Token = "0x600186F")]
	public static XmlValueConverter Create(XmlValueConverter atomicConverter) { }

	[Address(RVA = "0x15EACF4", Offset = "0x15EACF4", Length = "0x258")]
	[Token(Token = "0x6001877")]
	private Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType) { }

	[Address(RVA = "0x15EAB70", Offset = "0x15EAB70", Length = "0x184")]
	[Token(Token = "0x6001872")]
	private bool IsListType(Type type) { }

	[Address(RVA = "0x15EAF4C", Offset = "0x15EAF4C", Length = "0x37C")]
	[Token(Token = "0x6001876")]
	private string ListAsString(IEnumerable list, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15EB2C8", Offset = "0x15EB2C8", Length = "0xA8")]
	[Token(Token = "0x6001875")]
	private List<String> StringAsList(string value) { }

	[Address(RVA = "0xF60808", Offset = "0xF60808", Length = "0x79C")]
	[Token(Token = "0x6001873")]
	private T[] ToArray(object list, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15EB370", Offset = "0x15EB370", Length = "0x5CC")]
	[Token(Token = "0x6001874")]
	private IList ToList(object list, IXmlNamespaceResolver nsResolver) { }

}

