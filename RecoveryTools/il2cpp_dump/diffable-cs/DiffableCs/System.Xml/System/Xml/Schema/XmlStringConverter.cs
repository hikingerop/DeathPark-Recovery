namespace System.Xml.Schema;

[Token(Token = "0x200025B")]
internal class XmlStringConverter : XmlBaseConverter
{

	[Address(RVA = "0x15E02A8", Offset = "0x15E02A8", Length = "0x68")]
	[Token(Token = "0x6001827")]
	protected XmlStringConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15E054C", Offset = "0x15E054C", Length = "0x274")]
	[Token(Token = "0x600182A")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E07C0", Offset = "0x15E07C0", Length = "0x404")]
	[Token(Token = "0x600182B")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E0310", Offset = "0x15E0310", Length = "0x58")]
	[Token(Token = "0x6001828")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15E0368", Offset = "0x15E0368", Length = "0x1E4")]
	[Token(Token = "0x6001829")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

