namespace System.Xml.Schema;

[Token(Token = "0x2000207")]
public class XmlSchemaComplexContentExtension : XmlSchemaContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B1B")]
	private XmlSchemaParticle particle; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B1C")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B1D")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B1E")]
	private XmlQualifiedName baseTypeName; //Field offset: 0x68

	[Token(Token = "0x170005A3")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15B73F4", Offset = "0x15B73F4", Length = "0x8")]
		[Token(Token = "0x60014C8")]
		 get { } //Length: 8
		[Address(RVA = "0x15B73FC", Offset = "0x15B73FC", Length = "0x8")]
		[Token(Token = "0x60014C9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005A2")]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15B73EC", Offset = "0x15B73EC", Length = "0x8")]
		[Token(Token = "0x60014C7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A0")]
	[XmlAttribute("base")]
	public XmlQualifiedName BaseTypeName
	{
		[Address(RVA = "0x15B733C", Offset = "0x15B733C", Length = "0x8")]
		[Token(Token = "0x60014C3")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7344", Offset = "0x15B7344", Length = "0x98")]
		[Token(Token = "0x60014C4")]
		 set { } //Length: 152
	}

	[Token(Token = "0x170005A1")]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	[XmlElement("all", typeof(XmlSchemaAll))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	public XmlSchemaParticle Particle
	{
		[Address(RVA = "0x15B73DC", Offset = "0x15B73DC", Length = "0x8")]
		[Token(Token = "0x60014C5")]
		 get { } //Length: 8
		[Address(RVA = "0x15B73E4", Offset = "0x15B73E4", Length = "0x8")]
		[Token(Token = "0x60014C6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B740C", Offset = "0x15B740C", Length = "0x9C")]
	[Token(Token = "0x60014CB")]
	public XmlSchemaComplexContentExtension() { }

	[Address(RVA = "0x15B73F4", Offset = "0x15B73F4", Length = "0x8")]
	[Token(Token = "0x60014C8")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15B73EC", Offset = "0x15B73EC", Length = "0x8")]
	[Token(Token = "0x60014C7")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15B733C", Offset = "0x15B733C", Length = "0x8")]
	[Token(Token = "0x60014C3")]
	public XmlQualifiedName get_BaseTypeName() { }

	[Address(RVA = "0x15B73DC", Offset = "0x15B73DC", Length = "0x8")]
	[Token(Token = "0x60014C5")]
	public XmlSchemaParticle get_Particle() { }

	[Address(RVA = "0x15B73FC", Offset = "0x15B73FC", Length = "0x8")]
	[Token(Token = "0x60014C9")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B7344", Offset = "0x15B7344", Length = "0x98")]
	[Token(Token = "0x60014C4")]
	public void set_BaseTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B73E4", Offset = "0x15B73E4", Length = "0x8")]
	[Token(Token = "0x60014C6")]
	public void set_Particle(XmlSchemaParticle value) { }

	[Address(RVA = "0x15B7404", Offset = "0x15B7404", Length = "0x8")]
	[Token(Token = "0x60014CA")]
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

}

