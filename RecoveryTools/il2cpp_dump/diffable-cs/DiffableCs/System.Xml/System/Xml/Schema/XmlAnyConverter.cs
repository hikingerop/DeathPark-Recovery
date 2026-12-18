namespace System.Xml.Schema;

[Token(Token = "0x200025D")]
internal class XmlAnyConverter : XmlBaseConverter
{
	[Token(Token = "0x4000CA4")]
	public static readonly XmlValueConverter Item; //Field offset: 0x0
	[Token(Token = "0x4000CA5")]
	public static readonly XmlValueConverter AnyAtomic; //Field offset: 0x8

	[Address(RVA = "0x15EA468", Offset = "0x15EA468", Length = "0x7C")]
	[Token(Token = "0x6001868")]
	private static XmlAnyConverter() { }

	[Address(RVA = "0x15E7214", Offset = "0x15E7214", Length = "0x68")]
	[Token(Token = "0x6001854")]
	protected XmlAnyConverter(XmlTypeCode typeCode) { }

	[Address(RVA = "0x15E8604", Offset = "0x15E8604", Length = "0x240")]
	[Token(Token = "0x600185F")]
	public virtual object ChangeType(decimal value, Type destinationType) { }

	[Address(RVA = "0x15E8F94", Offset = "0x15E8F94", Length = "0x1454")]
	[Token(Token = "0x6001864")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E8DA8", Offset = "0x15E8DA8", Length = "0x1EC")]
	[Token(Token = "0x6001863")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E8BDC", Offset = "0x15E8BDC", Length = "0x1CC")]
	[Token(Token = "0x6001862")]
	public virtual object ChangeType(long value, Type destinationType) { }

	[Address(RVA = "0x15E8A10", Offset = "0x15E8A10", Length = "0x1CC")]
	[Token(Token = "0x6001861")]
	public virtual object ChangeType(int value, Type destinationType) { }

	[Address(RVA = "0x15E8844", Offset = "0x15E8844", Length = "0x1CC")]
	[Token(Token = "0x6001860")]
	public virtual object ChangeType(double value, Type destinationType) { }

	[Address(RVA = "0x15E80FC", Offset = "0x15E80FC", Length = "0x1D0")]
	[Token(Token = "0x600185D")]
	public virtual object ChangeType(bool value, Type destinationType) { }

	[Address(RVA = "0x15E8424", Offset = "0x15E8424", Length = "0x1E0")]
	[Token(Token = "0x600185E")]
	public virtual object ChangeType(DateTime value, Type destinationType) { }

	[Address(RVA = "0x15E741C", Offset = "0x15E741C", Length = "0x130")]
	[Token(Token = "0x6001865")]
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E82CC", Offset = "0x15E82CC", Length = "0x158")]
	[Token(Token = "0x6001866")]
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E727C", Offset = "0x15E727C", Length = "0x1A0")]
	[Token(Token = "0x6001855")]
	public virtual bool ToBoolean(object value) { }

	[Address(RVA = "0x15E754C", Offset = "0x15E754C", Length = "0x1A8")]
	[Token(Token = "0x6001856")]
	public virtual DateTime ToDateTime(object value) { }

	[Address(RVA = "0x15E76F4", Offset = "0x15E76F4", Length = "0x1BC")]
	[Token(Token = "0x6001857")]
	public virtual DateTimeOffset ToDateTimeOffset(object value) { }

	[Address(RVA = "0x15E78B0", Offset = "0x15E78B0", Length = "0x1BC")]
	[Token(Token = "0x6001858")]
	public virtual decimal ToDecimal(object value) { }

	[Address(RVA = "0x15E7A6C", Offset = "0x15E7A6C", Length = "0x1A0")]
	[Token(Token = "0x6001859")]
	public virtual double ToDouble(object value) { }

	[Address(RVA = "0x15E7C0C", Offset = "0x15E7C0C", Length = "0x1A0")]
	[Token(Token = "0x600185A")]
	public virtual int ToInt32(object value) { }

	[Address(RVA = "0x15E7DAC", Offset = "0x15E7DAC", Length = "0x1A0")]
	[Token(Token = "0x600185B")]
	public virtual long ToInt64(object value) { }

	[Address(RVA = "0x15EA3E8", Offset = "0x15EA3E8", Length = "0x80")]
	[Token(Token = "0x6001867")]
	private XPathNavigator ToNavigator(XPathNavigator nav) { }

	[Address(RVA = "0x15E7F4C", Offset = "0x15E7F4C", Length = "0x1B0")]
	[Token(Token = "0x600185C")]
	public virtual float ToSingle(object value) { }

}

