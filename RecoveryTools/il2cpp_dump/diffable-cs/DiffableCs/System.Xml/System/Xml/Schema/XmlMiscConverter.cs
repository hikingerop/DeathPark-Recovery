namespace System.Xml.Schema;

[Token(Token = "0x200025A")]
internal class XmlMiscConverter : XmlBaseConverter
{

	[Address(RVA = "0x15DE880", Offset = "0x15DE880", Length = "0x68")]
	[Token(Token = "0x6001820")]
	protected XmlMiscConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DEF8C", Offset = "0x15DEF8C", Length = "0x4F8")]
	[Token(Token = "0x6001823")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DF5DC", Offset = "0x15DF5DC", Length = "0xCCC")]
	[Token(Token = "0x6001824")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DEE5C", Offset = "0x15DEE5C", Length = "0x130")]
	[Token(Token = "0x6001825")]
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DF484", Offset = "0x15DF484", Length = "0x158")]
	[Token(Token = "0x6001826")]
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DE8E8", Offset = "0x15DE8E8", Length = "0x58")]
	[Token(Token = "0x6001821")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DE940", Offset = "0x15DE940", Length = "0x51C")]
	[Token(Token = "0x6001822")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

