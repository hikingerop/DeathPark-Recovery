namespace System.Xml.Schema;

[Token(Token = "0x2000256")]
internal class XmlNumeric10Converter : XmlBaseConverter
{

	[Address(RVA = "0x15D6240", Offset = "0x15D6240", Length = "0x68")]
	[Token(Token = "0x60017E7")]
	protected XmlNumeric10Converter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15D8E84", Offset = "0x15D8E84", Length = "0xE14")]
	[Token(Token = "0x60017F9")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D8A68", Offset = "0x15D8A68", Length = "0x41C")]
	[Token(Token = "0x60017F8")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D8650", Offset = "0x15D8650", Length = "0x418")]
	[Token(Token = "0x60017F7")]
	public virtual object ChangeType(long value, Type destinationType) { }

	[Address(RVA = "0x15D824C", Offset = "0x15D824C", Length = "0x404")]
	[Token(Token = "0x60017F6")]
	public virtual object ChangeType(int value, Type destinationType) { }

	[Address(RVA = "0x15D7A24", Offset = "0x15D7A24", Length = "0x440")]
	[Token(Token = "0x60017F5")]
	public virtual object ChangeType(decimal value, Type destinationType) { }

	[Address(RVA = "0x15D678C", Offset = "0x15D678C", Length = "0x3C8")]
	[Token(Token = "0x60017FA")]
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D7E64", Offset = "0x15D7E64", Length = "0x3E8")]
	[Token(Token = "0x60017FB")]
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D62A8", Offset = "0x15D62A8", Length = "0x58")]
	[Token(Token = "0x60017E8")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15D63D0", Offset = "0x15D63D0", Length = "0x3BC")]
	[Token(Token = "0x60017EA")]
	public virtual decimal ToDecimal(object value) { }

	[Address(RVA = "0x15D6300", Offset = "0x15D6300", Length = "0xD0")]
	[Token(Token = "0x60017E9")]
	public virtual decimal ToDecimal(string value) { }

	[Address(RVA = "0x15D6CB8", Offset = "0x15D6CB8", Length = "0x3AC")]
	[Token(Token = "0x60017ED")]
	public virtual int ToInt32(object value) { }

	[Address(RVA = "0x15D6BAC", Offset = "0x15D6BAC", Length = "0x10C")]
	[Token(Token = "0x60017EC")]
	public virtual int ToInt32(string value) { }

	[Address(RVA = "0x15D6B54", Offset = "0x15D6B54", Length = "0x58")]
	[Token(Token = "0x60017EB")]
	public virtual int ToInt32(long value) { }

	[Address(RVA = "0x15D706C", Offset = "0x15D706C", Length = "0x10C")]
	[Token(Token = "0x60017EF")]
	public virtual long ToInt64(string value) { }

	[Address(RVA = "0x15D7178", Offset = "0x15D7178", Length = "0x38C")]
	[Token(Token = "0x60017F0")]
	public virtual long ToInt64(object value) { }

	[Address(RVA = "0x15D7064", Offset = "0x15D7064", Length = "0x8")]
	[Token(Token = "0x60017EE")]
	public virtual long ToInt64(int value) { }

	[Address(RVA = "0x15D75C0", Offset = "0x15D75C0", Length = "0x58")]
	[Token(Token = "0x60017F2")]
	public virtual string ToString(int value) { }

	[Address(RVA = "0x15D7618", Offset = "0x15D7618", Length = "0x58")]
	[Token(Token = "0x60017F3")]
	public virtual string ToString(long value) { }

	[Address(RVA = "0x15D7670", Offset = "0x15D7670", Length = "0x3B4")]
	[Token(Token = "0x60017F4")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D7504", Offset = "0x15D7504", Length = "0xBC")]
	[Token(Token = "0x60017F1")]
	public virtual string ToString(decimal value) { }

}

