namespace System.Xml.Schema;

[Token(Token = "0x2000208")]
public class XmlSchemaComplexContentRestriction : XmlSchemaContent
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B1F")]
	private XmlSchemaParticle particle; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B20")]
	private XmlSchemaObjectCollection attributes; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B21")]
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B22")]
	private XmlQualifiedName baseTypeName; //Field offset: 0x68

	[Token(Token = "0x170005A7")]
	[XmlElement("anyAttribute")]
	public XmlSchemaAnyAttribute AnyAttribute
	{
		[Address(RVA = "0x15B7568", Offset = "0x15B7568", Length = "0x8")]
		[Token(Token = "0x60014D1")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7570", Offset = "0x15B7570", Length = "0x8")]
		[Token(Token = "0x60014D2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170005A6")]
	[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
	[XmlElement("attribute", typeof(XmlSchemaAttribute))]
	public XmlSchemaObjectCollection Attributes
	{
		[Address(RVA = "0x15B7560", Offset = "0x15B7560", Length = "0x8")]
		[Token(Token = "0x60014D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005A4")]
	[XmlAttribute("base")]
	public XmlQualifiedName BaseTypeName
	{
		[Address(RVA = "0x15B74B0", Offset = "0x15B74B0", Length = "0x8")]
		[Token(Token = "0x60014CC")]
		 get { } //Length: 8
		[Address(RVA = "0x15B74B8", Offset = "0x15B74B8", Length = "0x98")]
		[Token(Token = "0x60014CD")]
		 set { } //Length: 152
	}

	[Token(Token = "0x170005A5")]
	[XmlElement("group", typeof(XmlSchemaGroupRef))]
	[XmlElement("choice", typeof(XmlSchemaChoice))]
	[XmlElement("all", typeof(XmlSchemaAll))]
	[XmlElement("sequence", typeof(XmlSchemaSequence))]
	public XmlSchemaParticle Particle
	{
		[Address(RVA = "0x15B7550", Offset = "0x15B7550", Length = "0x8")]
		[Token(Token = "0x60014CE")]
		 get { } //Length: 8
		[Address(RVA = "0x15B7558", Offset = "0x15B7558", Length = "0x8")]
		[Token(Token = "0x60014CF")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x15B7580", Offset = "0x15B7580", Length = "0x9C")]
	[Token(Token = "0x60014D4")]
	public XmlSchemaComplexContentRestriction() { }

	[Address(RVA = "0x15B7568", Offset = "0x15B7568", Length = "0x8")]
	[Token(Token = "0x60014D1")]
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	[Address(RVA = "0x15B7560", Offset = "0x15B7560", Length = "0x8")]
	[Token(Token = "0x60014D0")]
	public XmlSchemaObjectCollection get_Attributes() { }

	[Address(RVA = "0x15B74B0", Offset = "0x15B74B0", Length = "0x8")]
	[Token(Token = "0x60014CC")]
	public XmlQualifiedName get_BaseTypeName() { }

	[Address(RVA = "0x15B7550", Offset = "0x15B7550", Length = "0x8")]
	[Token(Token = "0x60014CE")]
	public XmlSchemaParticle get_Particle() { }

	[Address(RVA = "0x15B7570", Offset = "0x15B7570", Length = "0x8")]
	[Token(Token = "0x60014D2")]
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	[Address(RVA = "0x15B74B8", Offset = "0x15B74B8", Length = "0x98")]
	[Token(Token = "0x60014CD")]
	public void set_BaseTypeName(XmlQualifiedName value) { }

	[Address(RVA = "0x15B7558", Offset = "0x15B7558", Length = "0x8")]
	[Token(Token = "0x60014CF")]
	public void set_Particle(XmlSchemaParticle value) { }

	[Address(RVA = "0x15B7578", Offset = "0x15B7578", Length = "0x8")]
	[Token(Token = "0x60014D3")]
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

}

