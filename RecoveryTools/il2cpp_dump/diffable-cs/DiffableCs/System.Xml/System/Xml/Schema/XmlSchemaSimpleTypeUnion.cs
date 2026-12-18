namespace System.Xml.Schema;

[Token(Token = "0x2000246")]
public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BE7")]
	private XmlSchemaObjectCollection baseTypes; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BE8")]
	private XmlQualifiedName[] memberTypes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BE9")]
	private XmlSchemaSimpleType[] baseMemberTypes; //Field offset: 0x60

	[Token(Token = "0x17000656")]
	[XmlIgnore]
	public XmlSchemaSimpleType[] BaseMemberTypes
	{
		[Address(RVA = "0x15C541C", Offset = "0x15C541C", Length = "0x8")]
		[Token(Token = "0x600169F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000654")]
	[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
	public XmlSchemaObjectCollection BaseTypes
	{
		[Address(RVA = "0x15C5404", Offset = "0x15C5404", Length = "0x8")]
		[Token(Token = "0x600169C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000655")]
	[XmlAttribute("memberTypes")]
	public XmlQualifiedName[] MemberTypes
	{
		[Address(RVA = "0x15C540C", Offset = "0x15C540C", Length = "0x8")]
		[Token(Token = "0x600169D")]
		 get { } //Length: 8
		[Address(RVA = "0x15C5414", Offset = "0x15C5414", Length = "0x8")]
		[Token(Token = "0x600169E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15C55A0", Offset = "0x15C55A0", Length = "0x60")]
	[Token(Token = "0x60016A2")]
	public XmlSchemaSimpleTypeUnion() { }

	[Address(RVA = "0x15C542C", Offset = "0x15C542C", Length = "0x174")]
	[Token(Token = "0x60016A1")]
	internal virtual XmlSchemaObject Clone() { }

	[Address(RVA = "0x15C541C", Offset = "0x15C541C", Length = "0x8")]
	[Token(Token = "0x600169F")]
	public XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	[Address(RVA = "0x15C5404", Offset = "0x15C5404", Length = "0x8")]
	[Token(Token = "0x600169C")]
	public XmlSchemaObjectCollection get_BaseTypes() { }

	[Address(RVA = "0x15C540C", Offset = "0x15C540C", Length = "0x8")]
	[Token(Token = "0x600169D")]
	public XmlQualifiedName[] get_MemberTypes() { }

	[Address(RVA = "0x15C5414", Offset = "0x15C5414", Length = "0x8")]
	[Token(Token = "0x600169E")]
	public void set_MemberTypes(XmlQualifiedName[] value) { }

	[Address(RVA = "0x15C5424", Offset = "0x15C5424", Length = "0x8")]
	[Token(Token = "0x60016A0")]
	internal void SetBaseMemberTypes(XmlSchemaSimpleType[] baseMemberTypes) { }

}

