namespace System.Xml.Schema;

[Token(Token = "0x2000174")]
internal class XsdSimpleValue
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400078E")]
	private XmlSchemaSimpleType xmlType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400078F")]
	private object typedValue; //Field offset: 0x18

	[Token(Token = "0x170003FE")]
	public object TypedValue
	{
		[Address(RVA = "0x1698C04", Offset = "0x1698C04", Length = "0x8")]
		[Token(Token = "0x6000F6E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003FD")]
	public XmlSchemaSimpleType XmlType
	{
		[Address(RVA = "0x1698BFC", Offset = "0x1698BFC", Length = "0x8")]
		[Token(Token = "0x6000F6D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1698BD0", Offset = "0x1698BD0", Length = "0x2C")]
	[Token(Token = "0x6000F6C")]
	public XsdSimpleValue(XmlSchemaSimpleType st, object value) { }

	[Address(RVA = "0x1698C04", Offset = "0x1698C04", Length = "0x8")]
	[Token(Token = "0x6000F6E")]
	public object get_TypedValue() { }

	[Address(RVA = "0x1698BFC", Offset = "0x1698BFC", Length = "0x8")]
	[Token(Token = "0x6000F6D")]
	public XmlSchemaSimpleType get_XmlType() { }

}

