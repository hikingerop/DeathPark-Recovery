namespace System.Xml.Schema;

[Token(Token = "0x200025E")]
internal class XmlAnyListConverter : XmlListConverter
{
	[Token(Token = "0x4000CA6")]
	public static readonly XmlValueConverter ItemList; //Field offset: 0x0
	[Token(Token = "0x4000CA7")]
	public static readonly XmlValueConverter AnyAtomicList; //Field offset: 0x8

	[Address(RVA = "0x15EA7A0", Offset = "0x15EA7A0", Length = "0x144")]
	[Token(Token = "0x600186B")]
	private static XmlAnyListConverter() { }

	[Address(RVA = "0x15EA4E4", Offset = "0x15EA4E4", Length = "0x4")]
	[Token(Token = "0x6001869")]
	protected XmlAnyListConverter(XmlBaseConverter atomicConverter) { }

	[Address(RVA = "0x15EA558", Offset = "0x15EA558", Length = "0x248")]
	[Token(Token = "0x600186A")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

}

