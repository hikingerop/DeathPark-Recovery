namespace System.Xml.Schema;

[Token(Token = "0x2000240")]
public class XmlSchemaSimpleContentExtension : XmlSchemaContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BD8")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BD9")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BDA")]
	private XmlQualifiedName baseTypeName; //Field offset: 0x60

	[Token(Token = "0x17000647")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15C4C54", Offset = "0x15C4C54", Length = "0x8")]
		[Token(Token = "0x600167A")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4C5C", Offset = "0x15C4C5C", Length = "0x8")]
		[Token(Token = "0x600167B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000646")]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15C4C4C", Offset = "0x15C4C4C", Length = "0x8")]
		[Token(Token = "0x6001679")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000645")]
	[XmlAttribute("base")]
	public XmlQualifiedName BaseTypeName
	{
		[Address(RVA = "0x15C4BAC", Offset = "0x15C4BAC", Length = "0x8")]
		[Token(Token = "0x6001677")]
		 get { } //Length: 8
		[Address(RVA = "0x15C4BB4", Offset = "0x15C4BB4", Length = "0x98")]
		[Token(Token = "0x6001678")]
		 set { } //Length: 152
	}

	[Address(RVA = "0x15C4C6C", Offset = "0x15C4C6C", Length = "0x9C")]
	[Token(Token = "0x600167D")]
	public XmlSchemaSimpleContentExtension() { }

	[Address(RVA = "0x15C4C54", Offset = "0x15C4C54", Length = "0x8")]
	[Token(Token = "0x600167A")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15C4C4C", Offset = "0x15C4C4C", Length = "0x8")]
	[Token(Token = "0x6001679")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15C4BAC", Offset = "0x15C4BAC", Length = "0x8")]
	[Token(Token = "0x6001677")]
	public XmlQualifiedName get_BaseTypeName() { }

	[Address(RVA = "0x15C4C5C", Offset = "0x15C4C5C", Length = "0x8")]
	[Token(Token = "0x600167B")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15C4BB4", Offset = "0x15C4BB4", Length = "0x98")]
	[Token(Token = "0x6001678")]
	public void set_BaseTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15C4C64", Offset = "0x15C4C64", Length = "0x8")]
	[Token(Token = "0x600167C")]
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

}

