namespace System.Xml.Schema;

[Token(Token = "0x2000257")]
internal class XmlNumeric2Converter : XmlBaseConverter
{

	[Address(RVA = "0x15D9C98", Offset = "0x15D9C98", Length = "0x68")]
	[Token(Token = "0x60017FC")]
	protected XmlNumeric2Converter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DA950", Offset = "0x15DA950", Length = "0x324")]
	[Token(Token = "0x6001806")]
	public virtual object ChangeType(double value, Type destinationType) { }

	[Address(RVA = "0x15DAC74", Offset = "0x15DAC74", Length = "0x360")]
	[Token(Token = "0x6001807")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DAFD4", Offset = "0x15DAFD4", Length = "0x6A4")]
	[Token(Token = "0x6001808")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15D9D00", Offset = "0x15D9D00", Length = "0x58")]
	[Token(Token = "0x60017FD")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15D9D58", Offset = "0x15D9D58", Length = "0xD8")]
	[Token(Token = "0x60017FE")]
	public virtual double ToDouble(string value) { }

	[Address(RVA = "0x15D9E30", Offset = "0x15D9E30", Length = "0x2F8")]
	[Token(Token = "0x60017FF")]
	public virtual double ToDouble(object value) { }

	[Address(RVA = "0x15DA128", Offset = "0x15DA128", Length = "0x8")]
	[Token(Token = "0x6001800")]
	public virtual float ToSingle(double value) { }

	[Address(RVA = "0x15DA130", Offset = "0x15DA130", Length = "0xD8")]
	[Token(Token = "0x6001801")]
	public virtual float ToSingle(string value) { }

	[Address(RVA = "0x15DA208", Offset = "0x15DA208", Length = "0x308")]
	[Token(Token = "0x6001802")]
	public virtual float ToSingle(object value) { }

	[Address(RVA = "0x15DA510", Offset = "0x15DA510", Length = "0xB4")]
	[Token(Token = "0x6001803")]
	public virtual string ToString(double value) { }

	[Address(RVA = "0x15DA5C4", Offset = "0x15DA5C4", Length = "0x90")]
	[Token(Token = "0x6001804")]
	public virtual string ToString(float value) { }

	[Address(RVA = "0x15DA654", Offset = "0x15DA654", Length = "0x2FC")]
	[Token(Token = "0x6001805")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

