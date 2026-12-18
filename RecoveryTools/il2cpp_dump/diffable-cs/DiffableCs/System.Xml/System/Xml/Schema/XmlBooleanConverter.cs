namespace System.Xml.Schema;

[Token(Token = "0x2000259")]
internal class XmlBooleanConverter : XmlBaseConverter
{

	[Address(RVA = "0x15DD638", Offset = "0x15DD638", Length = "0x68")]
	[Token(Token = "0x6001817")]
	protected XmlBooleanConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DDD24", Offset = "0x15DDD24", Length = "0x2F8")]
	[Token(Token = "0x600181D")]
	public virtual object ChangeType(bool value, Type destinationType) { }

	[Address(RVA = "0x15DE01C", Offset = "0x15DE01C", Length = "0x314")]
	[Token(Token = "0x600181E")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DE330", Offset = "0x15DE330", Length = "0x550")]
	[Token(Token = "0x600181F")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DD6A0", Offset = "0x15DD6A0", Length = "0x58")]
	[Token(Token = "0x6001818")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DD6F8", Offset = "0x15DD6F8", Length = "0xA4")]
	[Token(Token = "0x6001819")]
	public virtual bool ToBoolean(string value) { }

	[Address(RVA = "0x15DD79C", Offset = "0x15DD79C", Length = "0x2A8")]
	[Token(Token = "0x600181A")]
	public virtual bool ToBoolean(object value) { }

	[Address(RVA = "0x15DDA44", Offset = "0x15DDA44", Length = "0x58")]
	[Token(Token = "0x600181B")]
	public virtual string ToString(bool value) { }

	[Address(RVA = "0x15DDA9C", Offset = "0x15DDA9C", Length = "0x288")]
	[Token(Token = "0x600181C")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

